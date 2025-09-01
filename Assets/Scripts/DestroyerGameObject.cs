using UnityEngine;

public class DestroyerGameObject : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other){
        Destroy(other.transform.gameObject);
    }
}
