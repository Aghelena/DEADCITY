using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Barra de vida que flutua acima do personagem.
/// Attach num Canvas World Space filho do personagem.
/// </summary>
public class BarraVidaUI : MonoBehaviour
{
    [Header("Referencias")]
    public PlayerVida playerVida;
    public Image barraPreenchimento; // imagem da barra verde
    public Text textoVida;           // opcional

    [Header("Configuracoes")]
    public Vector3 offset = new Vector3(0, 2.5f, 0);

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        if (playerVida == null)
            playerVida = GetComponentInParent<PlayerVida>();
    }

    void Update()
    {
        // Barra sempre olha para a camera
        if (cam != null)
            transform.LookAt(transform.position + cam.transform.forward);

        // Atualiza preenchimento
        if (playerVida != null && barraPreenchimento != null)
        {
            float porcentagem = playerVida.vidaAtual / playerVida.vidaMaxima;
            barraPreenchimento.fillAmount = porcentagem;

            // Muda cor conforme vida
            if (porcentagem > 0.5f)
                barraPreenchimento.color = Color.green;
            else if (porcentagem > 0.25f)
                barraPreenchimento.color = Color.yellow;
            else
                barraPreenchimento.color = Color.red;
        }

        if (textoVida != null && playerVida != null)
            textoVida.text = (int)playerVida.vidaAtual + " / " + (int)playerVida.vidaMaxima;
    }
}
