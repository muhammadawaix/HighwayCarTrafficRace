using UnityEngine;

public class CoinsDestroyer : MonoBehaviour
{
    [SerializeField] Transform playerTransform;
    [SerializeField] float offset = -5f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 destroyerPos = transform.position;
        destroyerPos.z = playerTransform.position.z + offset;
        transform.position = destroyerPos;
    }

    void OnTriggerEnter(Collider collider)
    {
        if(collider.gameObject.tag == "Coin")
        {
        Destroy(collider.transform.parent.gameObject);
        }
    }
    void OnColliderEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Car")
        {
            Destroy(collision.transform.gameObject);
        }
    }
}
