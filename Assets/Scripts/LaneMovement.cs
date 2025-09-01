using UnityEngine;

public class LaneMovement : MonoBehaviour
{
    [SerializeField] Transform carPlayerTransform;
    [SerializeField] float offset = 20f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 lanePos = transform.position;
        lanePos.z = carPlayerTransform.position.z + offset;
        transform.position = lanePos;
    }
}
