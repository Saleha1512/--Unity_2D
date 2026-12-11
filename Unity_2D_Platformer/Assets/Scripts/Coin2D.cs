using UnityEngine;

public class Coin2D : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager2D.Instance != null)
            GameManager2D.Instance.AddCoin();

        Destroy(gameObject);
    }
}
