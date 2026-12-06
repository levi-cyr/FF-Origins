using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
public class PlayerHealth : MonoBehaviour
{
    PlayerController playerControllerScript;
    int maxHealth = 8;
    public int currentHealth;
    public Transform startPosition;
    public GameObject gameOverScreen;
    [Header("UI")]
    [SerializeField] Image hudImage;

    [Header("Sprite das vidas")]
    [SerializeField] Sprite[] healthSprites;

    void Start()
    {
        playerControllerScript = GetComponent<PlayerController>();
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        currentHealth = currentHealth - damage;
        UpdateHealthUI();
        if (currentHealth <= 0)
        { 
            Die();
        }
    }

    public void UpdateHealthUI()
    {
        if (healthSprites == null || healthSprites.Length == 0 || hudImage == null) return;

        // Garante que o índice nunca saia dos limites do array (0 a 8)
        int index = Mathf.Clamp(currentHealth, 0, healthSprites.Length - 1);
        hudImage.sprite = healthSprites[index];
    }

    public void FallOffTheMap()
    {
        transform.position = startPosition.position; // teletransporta o player para a posição inicial caso caia do mapa
        TakeDamage(1); // leva 1 de dano ai p largar de ser besta
    }

    public void Die()
    {
        gameOverScreen.SetActive(true);
        playerControllerScript.canMove = false;
        playerControllerScript.playerSpeed = 0;
    }

    public void OnRestart(InputValue restartValue) 
    {
        // se eu apertar o R e a gameOverScreen etiver ativa, ele puxa o ResetScene
        if (restartValue.isPressed && gameOverScreen.activeSelf)
        {
            ResetScene();
        }
    }

    void ResetScene()
    {
        SceneManager.LoadScene("Fase 1");
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }

        if (collision.CompareTag("Death Collider"))
        {
            FallOffTheMap();
        }
    }
}
