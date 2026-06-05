using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private int pontos = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AdicionarPontos(int valor)
    {
        pontos += valor;
        Debug.Log("Moedas coletadas: " + pontos);
    }
}
