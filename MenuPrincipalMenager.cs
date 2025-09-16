using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuPrincipalMenager : MonoBehaviour
{
    [SerializeField] GameObject painelMenuInicial;
    [SerializeField] GameObject painelOpcoes;
    [SerializeField] GameObject painelPause;
    [SerializeField] GameObject painelCreditos;

    public void CarregarCenaPorNome(string nomeCena)
    {
        SceneManager.LoadScene(nomeCena);

        painelPause.SetActive(false);
    }

    public void AbrirOpcoes()
    {
        painelMenuInicial.SetActive(false);
        painelOpcoes.SetActive(true);
    }

    public void FecharOpcoes()
    {
        painelMenuInicial.SetActive(true);
        painelOpcoes.SetActive(false);
    }
    public void AbrirCreditos()
    {
        painelMenuInicial.SetActive(false);
        painelCreditos.SetActive(true);
    }

    public void FecharCreditos()
    {
        painelMenuInicial.SetActive(true);
        painelCreditos.SetActive(false);
    }
}
