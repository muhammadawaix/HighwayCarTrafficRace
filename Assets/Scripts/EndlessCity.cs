using UnityEngine;

public class EndlessCity : MonoBehaviour
{
    [SerializeField] Transform carPlayerTransform;
    [SerializeField] Transform otherCityTransform;
    [SerializeField] float halfLength = 25f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(carPlayerTransform.position.z > transform.position.z + halfLength + 10f){
            transform.position = new Vector3(0f, 0f, otherCityTransform.position.z + halfLength * 2);
        }
    }
}
