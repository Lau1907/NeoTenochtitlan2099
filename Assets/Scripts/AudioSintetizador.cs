using UnityEngine;

public class AudioSintetizador : MonoBehaviour
{
    public static AudioSintetizador Instancia;

    private AudioSource fuenteMusica;
    private AudioSource fuenteSFX;

    private AudioClip clipMusica;
    private AudioClip clipSalto;
    private AudioClip clipPunto;
    private AudioClip clipDisparo;
    private AudioClip clipError;
    private AudioClip clipVictoria;
    private AudioClip clipClick;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
        DontDestroyOnLoad(gameObject);

        fuenteMusica = gameObject.AddComponent<AudioSource>();
        fuenteMusica.loop = true;
        fuenteMusica.playOnAwake = false;

        fuenteSFX = gameObject.AddComponent<AudioSource>();
        fuenteSFX.playOnAwake = false;

        GenerarClips();
        AplicarVolumenGuardado();
        IniciarMusica();
    }

    public void AplicarVolumenGuardado()
    {
        float volMus = PlayerPrefs.GetFloat("VolumenMusica", 0.45f);
        float volSfx = PlayerPrefs.GetFloat("VolumenSFX", 0.75f);
        if (fuenteMusica != null) fuenteMusica.volume = volMus;
        if (fuenteSFX != null) fuenteSFX.volume = volSfx;
    }

    public void IniciarMusica()
    {
        if (fuenteMusica != null && clipMusica != null && !fuenteMusica.isPlaying)
        {
            fuenteMusica.clip = clipMusica;
            fuenteMusica.Play();
        }
    }

    public void PlaySalto() => Reproducir(clipSalto, 0.8f);
    public void PlayPunto() => Reproducir(clipPunto, 0.9f);
    public void PlayDisparo() => Reproducir(clipDisparo, 0.75f);
    public void PlayError() => Reproducir(clipError, 0.9f);
    public void PlayVictoria() => Reproducir(clipVictoria, 1.0f);
    public void PlayClick() => Reproducir(clipClick, 0.7f);

    void Reproducir(AudioClip clip, float escala)
    {
        if (fuenteSFX != null && clip != null)
            fuenteSFX.PlayOneShot(clip, escala);
    }

    void GenerarClips()
    {
        int sr = 22050;
        clipSalto = CrearBarrido(sr, 0.16f, 220f, 560f, 0.35f);
        clipPunto = CrearAcorde(sr, 0.22f, new float[] { 587.33f, 880f }, 0.35f);
        clipDisparo = CrearBarrido(sr, 0.14f, 780f, 190f, 0.35f);
        clipError = CrearBarrido(sr, 0.32f, 210f, 110f, 0.45f);
        clipVictoria = CrearMelodia(sr, new float[] { 440f, 554.37f, 659.25f, 880f }, 0.13f, 0.4f);
        clipClick = CrearBarrido(sr, 0.06f, 600f, 720f, 0.25f);
        clipMusica = CrearLoopAmbiental(sr);
    }

    AudioClip CrearBarrido(int sr, float dur, float fInicio, float fFin, float amp)
    {
        int muestras = Mathf.CeilToInt(sr * dur);
        float[] datos = new float[muestras];
        float fase = 0f;
        for (int i = 0; i < muestras; i++)
        {
            float t = (float)i / muestras;
            float freq = Mathf.Lerp(fInicio, fFin, t);
            fase += 2f * Mathf.PI * freq / sr;
            float env = 1f - t;
            datos[i] = Mathf.Sin(fase) * amp * env;
        }
        AudioClip clip = AudioClip.Create("SFX_Sweep", muestras, 1, sr, false);
        clip.SetData(datos, 0);
        return clip;
    }

    AudioClip CrearAcorde(int sr, float dur, float[] freqs, float amp)
    {
        int muestras = Mathf.CeilToInt(sr * dur);
        float[] datos = new float[muestras];
        for (int i = 0; i < muestras; i++)
        {
            float t = (float)i / muestras;
            float env = Mathf.Sin(Mathf.PI * Mathf.Min(1f, t * 4f)) * (1f - t);
            float suma = 0f;
            for (int f = 0; f < freqs.Length; f++)
                suma += Mathf.Sin(2f * Mathf.PI * freqs[f] * i / sr);
            datos[i] = (suma / freqs.Length) * amp * env;
        }
        AudioClip clip = AudioClip.Create("SFX_Chord", muestras, 1, sr, false);
        clip.SetData(datos, 0);
        return clip;
    }

    AudioClip CrearMelodia(int sr, float[] notas, float durNota, float amp)
    {
        int muestrasNota = Mathf.CeilToInt(sr * durNota);
        int total = muestrasNota * notas.Length;
        float[] datos = new float[total];
        for (int n = 0; n < notas.Length; n++)
        {
            for (int i = 0; i < muestrasNota; i++)
            {
                float t = (float)i / muestrasNota;
                float env = 1f - (t * 0.7f);
                datos[n * muestrasNota + i] = Mathf.Sin(2f * Mathf.PI * notas[n] * i / sr) * amp * env;
            }
        }
        AudioClip clip = AudioClip.Create("SFX_Victory", total, 1, sr, false);
        clip.SetData(datos, 0);
        return clip;
    }

    AudioClip CrearLoopAmbiental(int sr)
    {
        // Secuencia pentatónica prehispánica/cyberpunk de 4 segundos en loop
        float[] escala = { 220f, 261.63f, 293.66f, 329.63f, 392f, 440f, 329.63f, 293.66f };
        float durNota = 0.5f;
        int muestrasNota = Mathf.CeilToInt(sr * durNota);
        int total = muestrasNota * escala.Length;
        float[] datos = new float[total];

        for (int n = 0; n < escala.Length; n++)
        {
            float baseFreq = escala[n];
            for (int i = 0; i < muestrasNota; i++)
            {
                float t = (float)i / muestrasNota;
                float env = Mathf.Sin(Mathf.PI * t);
                float pad = Mathf.Sin(2f * Mathf.PI * (baseFreq * 0.5f) * i / sr) * 0.18f;
                float pulso = Mathf.Sin(2f * Mathf.PI * baseFreq * i / sr) * 0.14f * env;
                datos[n * muestrasNota + i] = pad + pulso;
            }
        }
        AudioClip clip = AudioClip.Create("BGM_NeoTenochtitlan", total, 1, sr, false);
        clip.SetData(datos, 0);
        return clip;
    }
}
