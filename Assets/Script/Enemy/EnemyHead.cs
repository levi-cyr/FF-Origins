using UnityEngine;

public class EnemyHead : MonoBehaviour
{
    [Header("Configurações da pisadinha 🔥")]
    [SerializeField] float bounceForce = 3f; //força que vai fazer o jogador quicar depois de acertar a cabeça do inimigo
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Rigidbody2D playerRb = collision.GetComponent<Rigidbody2D>();

            if (playerRb != null && playerRb.linearVelocity.y <= 0.1f)
            {
                playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, bounceForce);

                Destroy(transform.parent.gameObject);
            }
        }
    }
}
