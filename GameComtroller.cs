using System.Security.Cryptography.X509Certificates;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameComtroller : MonoBehaviour
{

    [SerializeField] private GameObject painelPause;
    [SerializeField] GameObject painelMorte;


    //pontuação

    private int pontos;
    public TMP_Text txtPontos;



    public void CarregarCenaPorNome(string nomeCena)
    {
        SceneManager.LoadScene(nomeCena);

        painelPause.SetActive(false);
    }

    public void Pontuacao(int qtdPontos)
    {
        pontos += qtdPontos;
        txtPontos.text = pontos.ToString();
    }
    private bool pausado = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            PausarOuDespausar();
        }
    }

    public void PausarOuDespausar()
    {
        pausado = !pausado;

        if (pausado)
        {
            Time.timeScale = 0f; //pausa
            painelPause.SetActive(true);
        }
        else
        {
            Time.timeScale = 1f; //volta ao normal
            painelPause.SetActive(false);
        }
    }

    public void AbrirpainelMorte()
    {
        painelMorte.SetActive(true);
    }

    public void FecharpainelMorte()

    {
        painelMorte.SetActive(false);
    }
}