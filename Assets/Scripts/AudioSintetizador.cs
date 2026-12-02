using UnityEngine;

public class AudioSintetizador : MonoBehaviour
{
    public static AudioSintetizador Instancia;

    private AudioSource srcEfectos;
    private AudioSource srcMusica;

    public float volumenMusica = 0.35f;
    public float volumenEfectos = 0.75f;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;

        volumenMusica = PlayerPrefs.GetFloat("VolumenMusica", 0.35f);
        volumenEfectos = PlayerPrefs.GetFloat("VolumenEfectos", 0.75f);

        srcEfectos = gameObject.AddComponent<AudioSource>();
        srcEfectos.volume = volumenEfectos;

        srcMusica = gameObject.AddComponent<AudioSource>();
        srcMusica.loop = true;
        srcMusica.volume = volumenMusica;
        srcMusica.clip = GenerarMusicaFondo();
        srcMusica.Play();
    }

    public void SetVolumenMusica(float v)
    {
        volumenMusica = Mathf.Clamp01(v);
        if (srcMusica != null) srcMusica.volume = volumenMusica;
        PlayerPrefs.SetFloat("VolumenMusica", volumenMusica);
    }

    public void SetVolumenEfectos(float v)
    {
        volumenEfectos = Mathf.Clamp01(v);
        if (srcEfectos != null) srcEfectos.volume = volumenEfectos;
        PlayerPrefs.SetFloat("VolumenEfectos", volumenEfectos);
    }

    public void PlaySalto() => TocarTono(520f, 0.11f, true);
    public void PlayPunto() => TocarTono(880f, 0.14f, true);
    public void PlayError() => TocarTono(190f, 0.22f, false);
    public void PlayVictoria() => TocarTono(1040f, 0.45f, true);

    void TocarTono(float freq, float duracion, bool ascendente)
    {
        if (srcEfectos == null || volumenEfectos <= 0.01f) return;
        int sampleRate = 22050;
        int muestras = Mathf.CeilToInt(sampleRate * duracion);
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
        float duracion = 8.0f; // Bucle de 8 segundos (escala pentatónica prehispánica + bajo synth)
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