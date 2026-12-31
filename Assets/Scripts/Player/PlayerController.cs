using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    //vari�veis privadas
    private Rigidbody2D rb;
    private float moveX;
    private Vector3 escalaOriginal;
    private Animator animator;
    private CapsuleCollider2D colliderPlayer;

    //wall slide and wall jump
    private bool isWallSliding;
    private float wallSlidingSpeed = 2f;
    //serialized
    [SerializeField] private Transform wallCheck;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private PlayerAttack playerAttack;


    //vari�veis p�blicas
    public float speed;
    public int addJump;
    public bool isGrounded;
    public float jumpForce;
    public Transform skin;
    public int life;
    public TextMeshProUGUI textLife;
    public string levelName;
    public GameObject gameOver;
    public GameObject gamePause;
    public bool isPaused;
    public bool isDead;



    // Pegando o componente Rigidbody2D do objeto
    // O m�todo Start � carregado apenas uma vez, n�o sendo necess�rio atualizar a cada frame
    // -1, 0, 1 = valores do eixo X do input do jogador
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        skin = transform.Find("Skin");
        //mantendo a escala original do player
        escalaOriginal = skin.localScale;

        //referenciando o animator do player
        animator = skin.GetComponent<Animator>();

        colliderPlayer = GetComponentInChildren<CapsuleCollider2D>();

        Time.timeScale = 1;
    }

    // Atualiza a cada frame
    //lendo o input do teclado e armazenando na vari�vel moveX  
    void Update()
    {
        //tecla que ativa o ataque principal
        if (Input.GetButtonDown("Fire1"))
        {
            playerAttack.ActivateColliderAttack(true);

            Attack();

        }
        else
        {
            playerAttack.ActivateColliderAttack(false);
        }

        moveX = Input.GetAxis("Horizontal");

        // Verifica se o personagem est� no ch�o e se o jogador apertou o bot�o de pulo
        if (isGrounded)
        {
            //pulo duplo
            addJump = 1;
            if (Input.GetButtonDown("Jump"))
            {
                Jump();
            }
        }

        // se estiver no ar e o jogador apertar o bot�o de pulo, vai decrementar, valendo zero
        else if (Input.GetButtonDown("Jump") && addJump > 0)
        {
            Jump();
            addJump--;
        }

        textLife.text = life.ToString();

        //Se a vida do jogador for menor ou igual a zero, destrua o objeto
        if (life <= 0)
        {
            Die();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseScreen();
        }


        WallSlide();
    }

    private bool isWalled()
    {
        //create a small circle at the wallCheck position and check if it overlaps with any colliders on the wallLayer
        return Physics2D.OverlapCircle(wallCheck.position, 0.2f, wallLayer);
    }

    private void WallSlide()
    {
        if (isWalled() && !isGrounded && moveX != 0f)
        {
            isWallSliding = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Clamp(rb.linearVelocity.y, -wallSlidingSpeed, float.MaxValue));
            animator.SetBool("isWallSlide", true);
        }
        else
        {
            isWallSliding = false;
            animator.SetBool("isWallSlide", false);
        }

    }

    // Atualiza a cada frame fixo, �til para f�sica
    void FixedUpdate()
    {
        Move();

    }

    //M�todo para mover o personagem no eixo X, multiplicando a velocidade pelo input do jogador
    //velocity.y � mantida para n�o interferir na gravidade.
    void Move()
    {
        rb.linearVelocity = new Vector2(moveX * speed, rb.linearVelocity.y);

        if (moveX > 0)
        {
            skin.localScale = new Vector3(escalaOriginal.x, escalaOriginal.y, escalaOriginal.z);
            animator.SetBool("isRun", true);
        }
        else if (moveX < 0 )
        {
            skin.localScale = new Vector3(-escalaOriginal.x, escalaOriginal.y, escalaOriginal.z);
            animator.SetBool("isRun", true);
        }
        else if (moveX == 0)
        {
            animator.SetBool("isRun", false);
        }
    }

    //método para matar o player

    void Die()
    {
        isDead = true;
        animator.Play("Die", -1);
        this.enabled = false;
        colliderPlayer.enabled = true;
        isGrounded = true;
        rb.gravityScale = 0;
        gameOver.SetActive(true);
    }

    // método para pular
    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        animator.SetBool("isJump", true);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            animator.SetBool("isJump", false);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            animator.SetBool("isJump", true);
        }
    }

    //animação de ataque
    void Attack()
    {
        animator.Play("Attack", -1);

    }

    void PauseScreen()
    {
        if (isPaused)
        {
            isPaused = false;
            Time.timeScale = 1;
            gamePause.SetActive(false);

        }
        else
        {
            isPaused = true;
            Time.timeScale = 0;
            gamePause.SetActive(true);
        }
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1;
        gamePause.SetActive(false);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
    }

}
