using UnityEngine;

/// <summary>
/// Zona de morte — reinicia a posição do player ao cair do mapa.
/// Attach num GameObject com Collider (IsTrigger = true) abaixo do nível do jogo.
/// </summary>
public class ZonaMorte : MonoBehaviour
{
    public Transform spawnInicial; // arraste o ponto de respawn aqui no Inspector

    void OnTriggerEnter(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            // Reposiciona o player no spawn
            CharacterController cc = outro.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            outro.transform.position = spawnInicial.position;

            if (cc != null) cc.enabled = true;

            Debug.Log("Player caiu! Respawnando...");
        }
    }
}
