using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Paineis")]
    public GameObject painelMenu;
    public GameObject painelTutorial;

    [Header("Audio")]
    public AudioSource musicaFundo;

    void Start()
    {
        painelMenu.SetActive(true);
        painelTutorial.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (musicaFundo != null)
        {
            musicaFundo.loop = true;
            if (!musicaFundo.isPlaying)
                musicaFundo.Play();
        }
    }

public void Jogar()
{
    if (musicaFundo != null) musicaFundo.Stop();
    GetComponent<LoadingManager>().CarregarCena("Jogo");
}
    public void AbrirTutorial()
    {
        painelMenu.SetActive(false);
        painelTutorial.SetActive(true);
    }

    public void VoltarMenu()
    {
        painelMenu.SetActive(true);
        painelTutorial.SetActive(false);
    }

    public void Sair()
    {
        Application.Quit();
        Debug.Log("Saindo...");
    }
}