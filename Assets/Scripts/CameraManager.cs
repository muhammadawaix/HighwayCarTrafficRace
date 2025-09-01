using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] GameObject cameraAnim;
    private Transform playerCarTransform;
    private Transform CameraPointTransform;
    private Transform CameraAnimTransform;
    private Vector3 velocity = Vector3.zero;
    // Start is called before the first frame update
    void Start()
    {
        playerCarTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        CameraPointTransform = playerCarTransform.Find("CameraPoint").GetComponent<Transform>();
        CameraAnimTransform = playerCarTransform.Find("CameraAnim").GetComponent<Transform>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.LookAt(playerCarTransform);
        transform.position = Vector3.SmoothDamp(transform.position, CameraPointTransform.position, ref velocity ,Time.deltaTime);
        transform.position = Vector3.SmoothDamp(transform.position, CameraAnimTransform.position, ref velocity ,Time.deltaTime);
    }

    internal void CameraAnimation(){
        cameraAnim.GetComponent<Animator>().SetTrigger("Camera-in");
    }
}
