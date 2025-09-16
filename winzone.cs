using UnityEngine;

public class winzone : MonoBehaviour
{
    public GameObject painelVitoria; // arraste: winpanel

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (painelVitoria) painelVitoria.SetActive(true); // só mostra o painel
    }
}
