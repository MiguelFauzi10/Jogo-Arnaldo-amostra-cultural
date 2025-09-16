using UnityEngine;

public class Inimigo : MonoBehaviour
{
    [SerializeField]
    private int vidas;
    public void ReceberDano()
    {
        this.vidas--;
        if (this.vidas == 0)
        {
            GameObject.Destroy(this.gameObject);
        }
    }

    public int dano = 10; // você pode tornar o dano configurável no Inspector

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            BarraDeVida vida = other.gameObject.GetComponent<BarraDeVida>();
            if (vida != null)
            {
                vida.ReceberDano(dano);
            }
        }
    }
}