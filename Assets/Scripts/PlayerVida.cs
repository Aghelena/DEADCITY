using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerVida : MonoBehaviour
{
    [Header("Vida")]
    public float vidaMaxima = 100f;
    public float vidaAtual;

    void Start()
    {
        vidaAtual = vidaMaxima;
    }

    public void TomarDano(float dano)
    {
        vidaAtual -= dano;
        vidaAtual = Mathf.Clamp(vidaAtual, 0, vidaMaxima);

        // Toca som de dano
        if (AudioManager.Instance != null)
            AudioManager.Instance.TocarDano();

        Debug.Log("Vida do player: " + vidaAtual);
        if (vidaAtual <= 0) Morrer();
    }

    void Morrer()
    {
        Debug.Log("Player morreu!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
