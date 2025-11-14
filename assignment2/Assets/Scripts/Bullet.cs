using UnityEngine;

public class Bullet : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Target"))
        {
            FindObjectOfType<GameManager>().TargetDestroyed();

            Destroy(collision.gameObject); // destroy target
            Destroy(gameObject);           // destroy bullet
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}
