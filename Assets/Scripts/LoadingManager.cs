using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class LoadingManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject painelLoading;
    public Image barraCarregamento;
    public TextMeshProUGUI textoCarregamento;

    public void CarregarCena(string nomeCena)
    {
        painelLoading.SetActive(true);
        StartCoroutine(CarregarAsync(nomeCena));
    }

    IEnumerator CarregarAsync(string nomeCena)
    {
        AsyncOperation operacao = SceneManager.LoadSceneAsync(nomeCena);
        operacao.allowSceneActivation = false;

        float progresso = 0f;

        while (!operacao.isDone)
        {
            // Progresso vai de 0 a 0.9 durante o carregamento
            float alvo = Mathf.Clamp01(operacao.progress / 0.9f);
            progresso = Mathf.MoveTowards(progresso, alvo, Time.deltaTime * 0.5f);

            barraCarregamento.fillAmount = progresso;

            if (textoCarregamento != null)
                textoCarregamento.text = "Carregando... " + Mathf.RoundToInt(progresso * 100) + "%";

            // Quando chegar a 100% ativa a cena
            if (progresso >= 0.99f)
            {
                operacao.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
