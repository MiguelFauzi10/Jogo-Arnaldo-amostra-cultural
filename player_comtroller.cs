using UnityEngine;

public class player_comtroller : MonoBehaviour
{
    private Animator playerAnimator;
    private Rigidbody2D playerRB;
    private SpriteRenderer playerSprites;
    private GameComtroller gameController;

    public Transform groundchek;
    public bool isGround = false;
    public float speed;
    public float run = 0.0f;
    public bool jump = false;
    public float jumpForce;
    public int numberJumps = 0;
    public int MaxJump = 2;

    public bool attack = false;
    public BarraDeVida barra;
    [SerializeField] public int vida = 100;
    [SerializeField] public DirecaoMovimento direcaoMovimento;
    public int dano_void;

    // Referência ao script de ataque
    public AtaqueJogador ataqueJogador;

    void Start()
    {
        this.direcaoMovimento = DirecaoMovimento.Direita;

        playerAnimator = GetComponent<Animator>();
        playerRB = GetComponent<Rigidbody2D>();
        playerSprites = GetComponent<SpriteRenderer>();
        gameController = FindAnyObjectByType(typeof(GameComtroller)) as GameComtroller;

        if (barra != null) barra.BarraDeVidaMaxima(100);
    }

    void Update()
    {
        isGround = Physics2D.Linecast(transform.position, groundchek.position, 1 << LayerMask.NameToLayer("chao"));
        playerAnimator.SetBool("isGrounded", isGround);

        run = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jump = true;
            playerAnimator.SetBool("jump", jump);
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            attack = true;
            playerAnimator.SetTrigger("atacar");

            // Ataque imediato no pressionar Z (simples)
            if (ataqueJogador != null) ataqueJogador.Atacar2();
            else Debug.LogWarning("ataqueJogador não atribuído no Inspector.");
        }

        TrocaAnim();

        // Teste de dano na barra
        if (Input.GetKeyDown(KeyCode.K) && barra != null)
        {
            barra.ReceberDano(10);
        }

        // Atualiza direção
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector2 direcao = new Vector2(horizontal, vertical).normalized;
        if (direcao.x > 0) this.direcaoMovimento = DirecaoMovimento.Direita;
        else if (direcao.x < 0) this.direcaoMovimento = DirecaoMovimento.Esquerda;
    }

    private void FixedUpdate()
    {
        MovePlayer(run);
        if (jump) PlayerJump();

        if (attack) attack = false;
    }

    void MovePlayer(float movimentoH)
    {
        // CORREÇÃO: usar velocity
        playerRB.linearVelocity = new Vector2(movimentoH * speed, playerRB.linearVelocity.y);

        // Flip
        playerSprites.flipX = run < 0;
    }

    void PlayerJump()
    {
        if (isGround)
        {
            playerRB.AddForce(new Vector2(0f, jumpForce));
            isGround = false;
        }
        jump = false;
    }

    void TrocaAnim()
    {
        // CORREÇÃO: usar velocity
        playerAnimator.SetBool("walk", playerRB.linearVelocity.x != 0);
        playerAnimator.SetBool("jump", !isGround);
        playerAnimator.SetBool("atacar", attack);
    }

    // Opcional: para usar Animation Event no frame do impacto
    public void OnAttackImpact()
    {
        if (ataqueJogador != null) ataqueJogador.Atacar2();
    }

    public int dano = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("void"))
        {
            BarraDeVida.vidaAtual -= dano_void;
            if (barra != null) barra.Morrer();
        }
    }
}
