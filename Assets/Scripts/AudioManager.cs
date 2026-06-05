using UnityEngine;

/// <summary>
/// Gerencia todos os efeitos sonoros do jogo.
/// Attach num GameObject vazio chamado "AudioManager".
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sons")]
    public AudioClip somTiro;
    public AudioClip somZumbi;
    public AudioClip somDano;
    public AudioClip somPassos;
    public AudioClip musicaFundo;

    [Header("Volumes")]
    [Range(0, 1)] public float volumeEfeitos = 0.8f;
    [Range(0, 1)] public float volumeMusica = 0.3f;

    private AudioSource sourceEfeitos;
    private AudioSource sourceMusica;
    private AudioSource sourcePassos;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        // Cria 3 AudioSources separados
        sourceEfeitos = gameObject.AddComponent<AudioSource>();
        sourceMusica  = gameObject.AddComponent<AudioSource>();
        sourcePassos  = gameObject.AddComponent<AudioSource>();

        sourceMusica.loop   = true;
        sourceMusica.volume = volumeMusica;
        sourcePassos.loop   = true;
        sourcePassos.volume = volumeEfeitos * 0.5f;
    }

    void Start()
    {
        if (musicaFundo != null)
        {
            sourceMusica.clip = musicaFundo;
            sourceMusica.Play();
        }
    }

    public void TocarTiro()
    {
        if (somTiro != null)
            sourceEfeitos.PlayOneShot(somTiro, volumeEfeitos);
    }

    public void TocarZumbi()
    {
        if (somZumbi != null)
            sourceEfeitos.PlayOneShot(somZumbi, volumeEfeitos * 0.6f);
    }

    public void TocarDano()
    {
        if (somDano != null)
            sourceEfeitos.PlayOneShot(somDano, volumeEfeitos);
    }

    public void IniciarPassos()
    {
        if (somPassos != null && !sourcePassos.isPlaying)
        {
            sourcePassos.clip = somPassos;
            sourcePassos.Play();
        }
    }

    public void PararPassos()
    {
        if (sourcePassos.isPlaying)
            sourcePassos.Stop();
    }
}
