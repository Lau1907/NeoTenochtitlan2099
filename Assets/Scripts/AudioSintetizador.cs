using UnityEngine;
using UnityEngine.InputSystem;

public class AudioSintetizador : MonoBehaviour
{
    public static AudioSintetizador Instancia;

    [Header("Clips reales (recomendado para WebGL)")]
    [SerializeField] private AudioClip clipMusicaFondo;
    [SerializeField] private AudioClip clipSalto;
    [SerializeField] private AudioClip clipPunto;
    [SerializeField] private AudioClip clipError;
    [SerializeField] private AudioClip clipVictoria;

    private AudioSource srcEfectos;
    private AudioSource srcMusica;

    public float volumenMusica = 0.35f;
    public float volumenEfectos = 0.75f;

    private bool audioDesbloqueadoEnWeb = false;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
        DontDestroyOnLoad(gameObject);

        AudioListener.volume = 1f;
        volumenMusica = PlayerPrefs.GetFloat("VolumenMusica", 0.35f);
        volumenEfectos = PlayerPrefs.GetFloat("VolumenEfectos", 0.75f);

        srcEfectos = gameObject.AddComponent<AudioSource>();
        srcEfectos.playOnAwake = false;
        srcEfectos.spatialBlend = 0f;
        srcEfectos.volume = volumenEfectos;

        srcMusica = gameObject.AddComponent<AudioSource>();
        srcMusica.playOnAwake = false;
        srcMusica.spatialBlend = 0f;
        srcMusica.loop = true;
        srcMusica.volume = volumenMusica;

        if (clipMusicaFondo == null)
        {
            clipMusicaFondo = GenerarMusicaFondo();
        }
        srcMusica.clip = clipMusicaFondo;
        IntentarReproducirMusica();
    }

    void Start()
    {
        IntentarReproducirMusica();
    }

    void Update()
    {
        bool huboInteraccion =
            (Mouse.current != null && (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame)) ||
            (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame);

        if (!audioDesbloqueadoEnWeb && huboInteraccion)
        {
            audioDesbloqueadoEnWeb = true;
            AudioListener.volume = 1f;
            IntentarReproducirMusica();
        }
        else if (srcMusica != null && srcMusica.clip != null && !srcMusica.isPlaying && volumenMusica > 0.001f)
        {
            srcMusica.Play();
        }
    }

    void IntentarReproducirMusica()
    {
        if (srcMusica == null) return;
        if (srcMusica.clip == null)
        {
            if (clipMusicaFondo == null) clipMusicaFondo = GenerarMusicaFondo();
            srcMusica.clip = clipMusicaFondo;
        }
        srcMusica.volume = volumenMusica;
        if (!srcMusica.isPlaying && volumenMusica > 0.001f)
        {
            srcMusica.Play();
        }
    }

    public void SetVolumenMusica(float v)
    {
        volumenMusica = Mathf.Clamp01(v);
        if (srcMusica != null)
        {
            srcMusica.volume = volumenMusica;
            if (volumenMusica > 0.001f && !srcMusica.isPlaying && srcMusica.clip != null)
                srcMusica.Play();
        }
        PlayerPrefs.SetFloat("VolumenMusica", volumenMusica);
        PlayerPrefs.Save();
    }

    public void SetVolumenEfectos(float v)
    {
        volumenEfectos = Mathf.Clamp01(v);
        if (srcEfectos != null) srcEfectos.volume = volumenEfectos;
        PlayerPrefs.SetFloat("VolumenEfectos", volumenEfectos);
        PlayerPrefs.Save();
    }

    public void PlaySalto()
    {
        if (clipSalto != null) ReproducirClip(clipSalto);
        else TocarTono(520f, 0.11f, true);
    }

    public void PlayPunto()
    {
        if (clipPunto != null) ReproducirClip(clipPunto);
        else TocarTono(880f, 0.14f, true);
    }

    public void PlayError()
    {
        if (clipError != null) ReproducirClip(clipError);
        else TocarTono(190f, 0.22f, false);
    }

    public void PlayVictoria()
    {
        if (clipVictoria != null) ReproducirClip(clipVictoria);
        else TocarTono(1040f, 0.45f, true);
    }

    void ReproducirClip(AudioClip clip)
    {
        if (srcEfectos == null || clip == null || volumenEfectos <= 0.01f) return;
        AudioListener.volume = 1f;
        srcEfectos.PlayOneShot(clip, volumenEfectos);
    }

    void TocarTono(float freq, float duracion, bool ascendente)
    {
        if (srcEfectos == null || volumenEfectos <= 0.01f) return;
        AudioListener.volume = 1f;

        int sampleRate = 22050;
        int muestras = Mathf.Max(1, Mathf.CeilToInt(sampleRate * duracion));
        AudioClip clip = AudioClip.Create("SFX", muestras, 1, sampleRate, false);
        float[] data = new float[muestras];
        for (int i = 0; i < muestras; i++)
        {
            float t = (float)i / sampleRate;
            float f = ascendente ? freq + (t * 400f) : freq - (t * 120f);
            float env = 1f - ((float)i / muestras);
            data[i] = Mathf.Sin(2f * Mathf.PI * f * t) * env * 0.35f;
        }
        clip.SetData(data, 0);
        srcEfectos.PlayOneShot(clip, volumenEfectos);
    }

    AudioClip GenerarMusicaFondo()
    {
        int sampleRate = 22050;
        float duracion = 8.0f;
        int muestras = Mathf.CeilToInt(sampleRate * duracion);
        AudioClip clip = AudioClip.Create("BGM_NeoTenochtitlan", muestras, 1, sampleRate, false);
        float[] data = new float[muestras];
        float[] notas = { 220f, 261.63f, 293.66f, 329.63f, 392.00f, 329.63f, 293.66f, 261.63f };

        for (int i = 0; i < muestras; i++)
        {
            float t = (float)i / sampleRate;
            int idxNota = Mathf.FloorToInt(t) % notas.Length;
            float freqMelodia = notas[idxNota];
            float freqBajo = 110f;

            float pulso = 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 2f * t);
            float ondaMelodia = Mathf.Sin(2f * Mathf.PI * freqMelodia * t) * 0.14f * pulso;
            float ondaBajo = Mathf.Sin(2f * Mathf.PI * freqBajo * t) * 0.16f;
            data[i] = ondaMelodia + ondaBajo;
        }
        clip.SetData(data, 0);
        return clip;
    }
}