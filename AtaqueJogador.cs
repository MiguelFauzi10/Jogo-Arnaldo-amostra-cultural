using UnityEngine;

public class AtaqueJogador : MonoBehaviour
{
    [Header("Pontos de ataque")]
    [SerializeField] Transform pontoAtaqueDireita;
    [SerializeField] Transform pontoAtaqueEsquerda;

    [Header("Configuração do ataque")]
    [SerializeField] float raioAtaque = 0.6f;
    [SerializeField] LayerMask layersAtaque;       // marque a Layer do inimigo aqui
    [SerializeField] player_comtroller jogador;

    [Header("Debug")]
    [SerializeField] bool logar = true;

    public void Atacar2()
    {
        if (jogador == null) { if (logar) Debug.LogWarning("AtaqueJogador: jogador nulo"); return; }

        Transform ponto = (jogador.direcaoMovimento == DirecaoMovimento.Direita) ? pontoAtaqueDireita : pontoAtaqueEsquerda;
        if (ponto == null) { if (logar) Debug.LogWarning("AtaqueJogador: ponto de ataque não atribuído"); return; }

        Collider2D[] hits = Physics2D.OverlapCircleAll(ponto.position, raioAtaque, layersAtaque);
        if (logar) Debug.Log($"Ataque(Z): {hits.Length} alvos");

        foreach (var h in hits)
        {
            Inimigo inimigo = h.GetComponent<Inimigo>();
            if (inimigo != null)
            {
                if (logar) Debug.Log("Acertou inimigo: " + h.name);
                inimigo.ReceberDano(); // decrementa 'vidas' no inimigo e destrói ao chegar a 0
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        if (pontoAtaqueDireita != null) Gizmos.DrawWireSphere(pontoAtaqueDireita.position, raioAtaque);
        if (pontoAtaqueEsquerda != null) Gizmos.DrawWireSphere(pontoAtaqueEsquerda.position, raioAtaque);
    }
}
