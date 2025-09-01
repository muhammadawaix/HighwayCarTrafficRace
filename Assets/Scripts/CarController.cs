using System.Collections;
using UnityEngine;
using SimpleInputNamespace;

public class CarController : MonoBehaviour
{
    [SerializeField] GamePlayUI gamePlayUI;
    [SerializeField] CameraManager cameraManager;
    [SerializeField] Transform frontLeftWheelTransform;
    [SerializeField] Transform frontRightWheelTransform;
    [SerializeField] Transform backLeftWheelTransform;
    [SerializeField] Transform backRightWheelTransform;
    [SerializeField] WheelCollider frontLeftWheelCollider;
    [SerializeField] WheelCollider frontRightWheelCollider;
    [SerializeField] WheelCollider backLeftWheelCollider;
    [SerializeField] WheelCollider backRightWheelCollider;
    [SerializeField] Transform centerOfMassTransform;
    [SerializeField] SteeringWheel carSteering;
    [SerializeField] float steeringForce = 30;
    [SerializeField] float steeringInput;
    [SerializeField] float motorForce = 100;
    [SerializeField] float verticalInput;
    [SerializeField] float brakeForce = 1000;
    [SerializeField] bool brakeRemove;
    internal Rigidbody carRigidbody;
    internal bool hasGameOver;
    internal int gameOverCount;
    // Start is called before the first frame update
    void Start()
    {
        gameOverCount = 0;
        brakeRemove = false;
        hasGameOver = false;
        carRigidbody = GetComponent<Rigidbody>();
        carRigidbody.centerOfMass = centerOfMassTransform.localPosition;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(hasGameOver == false){
        UpdateWheel();
        GetInput();
        MotorForce();
        BrakeForce();
        Steering();
        PowerSteering();
        }
    }
    void UpdateWheel()
    {
        RotateWheel(frontLeftWheelCollider, frontLeftWheelTransform);
        RotateWheel(frontRightWheelCollider, frontRightWheelTransform);
        RotateWheel(backLeftWheelCollider, backLeftWheelTransform);
        RotateWheel(backRightWheelCollider, backRightWheelTransform);
    }
    void RotateWheel(WheelCollider wheelCollider, Transform transform)
    {
        Vector3 pos;
        Quaternion rot;
        wheelCollider.GetWorldPose(out pos, out rot);
        transform.position = pos;
        transform.rotation = rot;
    }
    void GetInput(){
        // verticalInput = Input.GetAxis("Vertical");
        steeringInput = carSteering.axis.value;
    }
    void MotorForce(){
        backLeftWheelCollider.motorTorque = motorForce * verticalInput;
        backRightWheelCollider.motorTorque = motorForce * verticalInput;
    }
    void BrakeForce(){
        if(brakeRemove == true){
        frontLeftWheelCollider.brakeTorque = brakeForce;
        frontRightWheelCollider.brakeTorque = brakeForce;
        backLeftWheelCollider.brakeTorque = brakeForce;
        backRightWheelCollider.brakeTorque = brakeForce;
        carRigidbody.linearDamping = 1f;
        }else{
        frontLeftWheelCollider.brakeTorque = 0f;
        frontRightWheelCollider.brakeTorque = 0f;
        backLeftWheelCollider.brakeTorque = 0f;
        backRightWheelCollider.brakeTorque = 0f;
        carRigidbody.linearDamping = 0f;
        }
    }
    void Steering(){
        frontLeftWheelCollider.steerAngle = steeringForce * steeringInput;
        frontRightWheelCollider.steerAngle = steeringForce * steeringInput;
    }
    void PowerSteering(){
        if(steeringInput == 0){
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0f, 0f, 0f), Time.deltaTime);
        }
    }
    public void Accelerator(float input){
        verticalInput = input;
    }
    public void Brake(bool input){
        brakeRemove = input;
    }
    public float CarSpeed(){
        float speed = carRigidbody.linearVelocity.magnitude * 2.23693629f;
        return speed;
    }
    void OnCollisionEnter(Collision collision){
        if(collision.gameObject.tag == "Car"){
        StartCoroutine(GameOver(collision));
        hasGameOver = true;
        gameOverCount++;
        if(gameOverCount == 1){
        gamePlayUI.CarCrashSound();
        gamePlayUI.GameOverFadeIn();
        cameraManager.CameraAnimation();
        frontLeftWheelCollider.brakeTorque = brakeForce;
        frontRightWheelCollider.brakeTorque = brakeForce;
        backLeftWheelCollider.brakeTorque = brakeForce;
        backRightWheelCollider.brakeTorque = brakeForce;
        carRigidbody.linearDamping = 1f;
        }
        }
    }
    void OnTriggerEnter(Collider collider){
        if(collider.gameObject.tag == "Coin" && hasGameOver == false){
            gamePlayUI.GetCoin();
            Destroy(collider.transform.gameObject);
        }
    }

IEnumerator GameOver(Collision collisions){
    yield return new WaitForSeconds(2f);
            gamePlayUI.gamePlayBtn("GameOver");
}
}

