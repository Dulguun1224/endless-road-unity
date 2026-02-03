using UnityEngine;

public class Coin : MonoBehaviour
{
    public float coinRotationSpeed = 50f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(coinRotationSpeed * Time.deltaTime, 0, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            //tofix sound delay
            Object.FindFirstObjectByType<AudioManager>().PlaySound("PickUpCoin");
            PlayerManager.numberOfCoins++;
            Destroy(gameObject);
        }
    }
}
