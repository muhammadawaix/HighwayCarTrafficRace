using UnityEngine;

public class CarSounds : MonoBehaviour
{
    [SerializeField] CarController carController;
    [SerializeField] GamePlayUI gamePlayUI;
    [SerializeField] AudioSource idleSound;
    [SerializeField] AudioSource lowRevSound;
    [SerializeField] AudioSource highRevSound;

    private Rigidbody carRigidbody;
    private float maxPitch = 2.0f;
    private float minPitch = 0.5f;
    private float maxSpeed = 5.0f;
    
    // // Start is called before the first frame updat
    void Start()
    {
        carRigidbody = GetComponent<Rigidbody>();
        if(PlayerPrefs.GetInt("Sounds", 0) == 1){
            idleSound.Play();
            lowRevSound.Play();
            highRevSound.Play();
        }else{
            idleSound.Stop();
            lowRevSound.Stop();
            highRevSound.Stop();
        }
    }

    void Update()
    {
        if(carController.gameOverCount == 1){
            idleSound.Stop();
            lowRevSound.Stop();
            highRevSound.Stop();
        }
        EngineSound();
    }

    void EngineSound(){
        // Calculate normalized speed (0 to 1)
        float speed = carRigidbody.linearVelocity.magnitude;
        float normalizedSpeed = Mathf.Clamp01(speed / maxSpeed);

        // Blend sounds based on speed
        idleSound.volume = Mathf.Lerp(1.0f, 0.0f, normalizedSpeed); // Fade out idle
        lowRevSound.volume = Mathf.Lerp(0.0f, 1.0f, normalizedSpeed * 1); // Low rev for first half
        highRevSound.volume = Mathf.Lerp(0.0f, 1.0f, normalizedSpeed * 1f); // High rev for second half

        // Adjust pitch for rev sounds
        lowRevSound.pitch = Mathf.Lerp(minPitch, maxPitch, normalizedSpeed * 1f);
        highRevSound.pitch = Mathf.Lerp(minPitch, maxPitch, normalizedSpeed * 1f);
    }

    internal void PauseSound(){
        if(gamePlayUI.hasCarSound == true){
            idleSound.Stop();
            lowRevSound.Stop();
            highRevSound.Stop();
        }
        else{
            idleSound.Play();
            lowRevSound.Play();
            highRevSound.Play();
        }
    }
}

