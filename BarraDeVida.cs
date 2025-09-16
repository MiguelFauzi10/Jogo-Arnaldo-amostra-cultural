using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // adicionar

public class BarraDeVida : MonoBehaviour
{
    public Slider slider;
    public int vidaMaxima;
    public GameObject player;
    public static int vidaAtual;
    private bool morte = false;
    public Animator playerAnimator;
    public float limiteY = -7.07f;

    void Start()
    {
        vidaAtual = Mathf.Max(0, vidaMaxima);
        if (slider) { slider.maxValue = vidaMaxima; slider.value = vidaAtual; }
    }

    void Update()
    {
        // Reinicia ao cair
        if (!morte && transform.position.y < limiteY)
        {
            vidaAtual = 0;   // garante que Morrer siga o mesmo caminho
            Morrer();        // centraliza a lógica de reinício
        }
    }

    public void ReceberDano(int dano)
    {
        if (morte) return;
        int d = Mathf.Max(0, dano);
        vidaAtual = Mathf.Clamp(vidaAtual - d, 0, vidaMaxima);
        if (slider) slider.value = vidaAtual;
        if (vidaAtual <= 0) Morrer(); // reinicia quando zera por dano
    }

    public void AlterarVida(int novaVida)
    {
        if (morte) return;
        vidaAtual = Mathf.Clamp(novaVida, 0, vidaMaxima);
        if (slider) slider.value = vidaAtual;
        if (vidaAtual <= 0) Morrer(); // reinicia quando zera por setagem
    }

    public void BarraDeVidaMaxima(int vida)
    {
        if (morte) return;
        vidaMaxima = Mathf.Max(1, vida);
        vidaAtual = vidaMaxima;
        if (slider) { slider.maxValue = vidaMaxima; slider.value = vidaAtual; }
    }

    public void Morrer()
    {
        if (morte) return;
        if (vidaAtual <= 0)
        {
            morte = true;

            // Opcional: animação
            if (playerAnimator) playerAnimator.SetTrigger("Morte");

            // Desativa interações
            var col2d = GetComponent<Collider2D>(); if (col2d) col2d.enabled = false;
            var rb2d = GetComponent<Rigidbody2D>(); if (rb2d) { rb2d.linearVelocity = Vector2.zero; rb2d.isKinematic = true; }

            ReiniciarCena(); // reinicia a fase em qualquer caso de morte
        }
    }

    void ReiniciarCena()
    {
        Time.timeScale = 1f;
        var idx = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(idx);
    }
}
