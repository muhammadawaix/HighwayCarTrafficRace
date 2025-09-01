using System.Collections;
using UnityEngine;

public class TrafficManager : MonoBehaviour
{
    [SerializeField] CarController carController;
    [SerializeField] Transform[] lane;
    [SerializeField] GameObject[] trafficVehicle;
    [SerializeField] float MinSpawnTime = 20f;
    [SerializeField] float MaxSpawnTime = 40f;
    [SerializeField] float dynamicTimer = 2f;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(TrafficSpawner());
    }

    // Update is called once per frame
    IEnumerator TrafficSpawner(){
        yield return new WaitForSeconds(2f);
        while(true){
            if(carController.CarSpeed() > 15f){
                dynamicTimer = Random.Range(MinSpawnTime,MaxSpawnTime)/carController.CarSpeed();
                TrafficVehicle();
            }
            yield return new WaitForSeconds(dynamicTimer);
        }
    }
    void TrafficVehicle(){
        int radomLaneIndex = Random.Range(0,lane.Length);
        int trafficVehicleIndex = Random.Range(0,trafficVehicle.Length);
        Instantiate(trafficVehicle[trafficVehicleIndex], lane[radomLaneIndex].position, Quaternion.identity);
    }
}
