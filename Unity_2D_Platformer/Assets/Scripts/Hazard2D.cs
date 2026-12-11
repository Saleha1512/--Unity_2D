using UnityEngine;

public class Hazard2D : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") &&
            GameManager2D.Instance != null)
        {
            GameManager2D.Instance.GameOver();
        }
    }
}
