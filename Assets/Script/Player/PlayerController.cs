using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Componentes do Player")]
    public Rigidbody2D playerRb;
    Animator playerAnim;
    Vector2 playerInput;

    [Header("Configurações do Player")]
    public float playerSpeed = 3f;
    [SerializeField] float jumpForce = 3f;
    [SerializeField] float acceleration = 6f;
    [SerializeField] float deceleration = 6f;
    [SerializeField] float velPower = 1.2f;

    [Header("Checagem")]
    [SerializeField] LayerMask groundLayer;
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundCheckRadius = 0.05f;
    bool isGrounded = false;
    public bool canMove = true;

    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>(); // pega o rigidbody
        playerAnim = GetComponent<Animator>(); // pega o animator
    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer); // checa a posição do transform de escolha (pé do player nesse caso), cria uma esfera (tamanho customizado) e checa ela com a layer que ta tocando
        FlipSprite();
    }

    void FixedUpdate()
    {
        if (canMove)
        {
            PlayerMovement();
        }
    }
    public void OnMove(InputValue movementValue) // pega o input do movimento do player
    {
        playerInput = movementValue.Get<Vector2>();
    }

    public void OnJump(InputValue jumpValue)
    {
        //isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);

        if (jumpValue.isPressed && isGrounded && canMove) // enquanto nao estiver pulando ele pula
        {
            Jump();
        }
    }

    void PlayerMovement()
    {
        float targetSpeed = playerInput.x * playerSpeed; // guarda o valor da velocidade que o player quer chegar

        float speedDif = targetSpeed - playerRb.linearVelocity.x; // pega a diferença entre a velocidade que o player quer chegar com a velocidade atual, 
                                                                  // se o player esta com 1 de velocidade, falta 4 para chegar no objetivo

        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration; // se mathf.abs(targetSpeed) for maior que 0.01 o accelRate é acceleration
                                                                                          // se não é deceleration. O mathf.Abs (Mathf.Absolute) apenas "remove"
                                                                                          // o sinal negativo de qualquer número, para evitar que quando você ande
                                                                                          // para a esquerda o jogo entenda que você está desacelerando

        float movement = Mathf.Pow(Mathf.Abs(speedDif) * accelRate, velPower) * Mathf.Sign(speedDif); // acelera até a velocidade que quero chegar, respeitando
                                                                                                      // os valores sempre positivos. O Mathf.Pow é uma potencia
                                                                                                      // e faz o trabalho da suavização. O Mathf.Sign serve para pegar
                                                                                                      // o sinal da diferença para dizer se estamos indo para a esquerda
                                                                                                      // (negativo) ou direita (positivo)

        playerRb.AddForce(movement * Vector3.right); // adiciona força no vetor da direita (se negativa vai para esquerda)

        bool isMoving = Mathf.Abs(playerInput.x) > 0.01f; // se o valor do playerinput no eixo x for maior que 0.01 ele considera que o isMoving é verdadeiro (o mathfAbs transforma o movimento negativo em positivo, logo, o codigo funciona para esquerda ou direita)
        playerAnim.SetBool("isWalking", isMoving);
    }

    void FlipSprite() // muda a direção em que o player esta virado
    {
        if (!canMove) return;
        
        if (playerInput.x < 0) // se esta se movendo para a esquerda ele gira o sprite em 180 
        {
            transform.localRotation = Quaternion.Euler(0, 180, 0);
        }
        else if (playerInput.x > 0) // se nao, se ele esta se movendo para a direita, fica na posição padrão
        {
            transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
    }
    void Jump()
    {
        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, jumpForce);
    }

    #region Debug
    void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            // Fica verde quando detecta o chão (pode pular) e vermelho quando não detecta
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
    #endregion
}
