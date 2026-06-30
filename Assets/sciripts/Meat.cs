using UnityEngine;

public class Meat : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddMeat();

            Destroy(gameObject);
        }
    }
}