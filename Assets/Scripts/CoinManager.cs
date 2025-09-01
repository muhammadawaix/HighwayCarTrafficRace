using System.Collections;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    [SerializeField] CarController carController;
    [SerializeField] Transform[] coin;
    [SerializeField] GameObject[] showCoin;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(ShowCoin());
    }

    // Update is called once per frame
    IEnumerator ShowCoin(){
        yield return new WaitForSeconds(3f);
        while(true){
            if(carController.CarSpeed() > 20f){
            int coinIndex = Random.Range(0,coin.Length);
            int showCoinIndex = Random.Range(0,showCoin.Length);
            Instantiate(showCoin[showCoinIndex],coin[coinIndex].position, Quaternion.identity);
            }
            yield return new WaitForSeconds(3f);
        }
    }
}
