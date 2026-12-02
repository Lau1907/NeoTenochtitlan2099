using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class Nivel2Manager : MonoBehaviour
{
    public static Nivel2Manager Instancia;

    public enum EstadoJuego { Jugando, Pausado, FinNivel, GameOver }
    public EstadoJuego estadoActual = EstadoJuego.Jugando;

    [Header("UI HUD")]
    public TextMeshProUGUI textoVidas;
    public TextMeshProUGUI textoMunicion;
    public TextMeshProUGUI textoNucleos;
    public TextMeshProUGUI textoMision;
    public TextMeshProUGUI textoResumenFin;

    [Header("Paneles")]
    public GameObject panelPausa;
    public GameObject panelFinNivel;
    public GameObject panelGameOver;

    [Header("Objetivos Nivel 2")]
    public int nucleosRequeridos = 15;
    private int nucleosRecolectados = 0;
    private int puntaje = 0;
    private float tiempoNivel = 0f;
    private Coroutine rutinaAlerta;

    void Awake() => Instancia = this;

    void Start()
    {
        Time.timeScale = 1f;
        estadoActual = EstadoJuego.Jugando;
        if (panelPausa) panelPausa.SetActive(false);
        if (panelFinNivel) panelFinNivel.SetActive(false);
        if (panelGameOver) panelGameOver.SetActive(false);
        ActualizarContadorNucleos();
    }

    void Update()
    {
        if (estadoActual == EstadoJuego.Jugando)
            tiempoNivel += Time.deltaTime;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (estadoActual == EstadoJuego.Jugando) Pausar();
            else if (estadoActual == EstadoJuego.Pausado) Reanudar();
        }
    }

    public bool EstaJugando() => estadoActual == EstadoJuego.Jugando;

    public void ActualizarEstadoJugador(int vidas, int maxVidas, int municion, int maxMunicion)
    {
        if (textoVidas != null)
        {
            string corazones = "";
            for (int i = 0; i < maxVidas; i++)
                corazones += i < vidas ? "♥ " : "♡ ";
            textoVidas.text = $"INTEGRIDAD: {corazones}";
            textoVidas.color = vidas == 1 ? new Color(1f, 0.25f, 0.25f) : new Color(1f, 0.45f, 0.35f);
        }

        if (textoMunicion != null)
            textoMunicion.text = $"SOLAR [F]: {municion}/{maxMunicion}";
    }

    public void RecolectarNucleoFuego(int pts)
    {
        nucleosRecolectados++;
        SumarPuntaje(pts);
        ActualizarContadorNucleos();

        if (nucleosRecolectados >= nucleosRequeridos && textoMision != null)
            textoMision.text = "¡NÚCLEOS DE FUEGO COMPLETOS! Cruza el Portal de Obsidiana Ardiente.";
    }

    public void SumarPuntaje(int pts)
    {
        puntaje += pts;
        ActualizarContadorNucleos();
    }

    void ActualizarContadorNucleos()
    {
        if (textoNucleos != null)
            textoNucleos.text = $"FUEGO: {nucleosRecolectados}/{nucleosRequeridos}  |  PTS: {puntaje}";
    }

    public bool PuedeCompletar() => nucleosRecolectados >= nucleosRequeridos;
    public int Faltantes() => Mathf.Max(0, nucleosRequeridos - nucleosRecolectados);

    public void MostrarAlerta(string msg, float duracion = 3f)
    {
        if (textoMision == null) return;
        if (rutinaAlerta != null) StopCoroutine(rutinaAlerta);
        rutinaAlerta = StartCoroutine(RutinaAlerta(msg, duracion));
    }

    IEnumerator RutinaAlerta(string msg, float duracion)
    {
        string anterior = textoMision.text;
        textoMision.color = new Color(1f, 0.35f, 0.25f);
        textoMision.text = msg;
        yield return new WaitForSeconds(duracion);
        textoMision.color = new Color(1f, 0.85f, 0.3f);
        textoMision.text = nucleosRecolectados >= nucleosRequeridos
            ? "¡NÚCLEOS DE FUEGO COMPLETOS! Cruza el Portal de Obsidiana Ardiente."
            : "ZONA DE FUEGO: Dispara con [F] a los Centinelas, esquiva el magma y reúne 15 Núcleos.";
    }

    public void SacudirCamara(float intensidad = 0.2f)
    {
        if (Camera.main != null)
            StartCoroutine(RutinaSacudir(intensidad));
    }

    IEnumerator RutinaSacudir(float intensidad)
    {
        Transform cam = Camera.main.transform;
        for (int i = 0; i < 6; i++)
        {
            cam.position += (Vector3)Random.insideUnitCircle * intensidad;
            yield return new WaitForSeconds(0.025f);
        }
    }

    public void Pausar()
    {
        estadoActual = EstadoJuego.Pausado;
        Time.timeScale = 0f;
        if (panelPausa) panelPausa.SetActive(true);
    }

    public void Reanudar()
    {
        estadoActual = EstadoJuego.Jugando;
        Time.timeScale = 1f;
        if (panelPausa) panelPausa.SetActive(false);
    }

    public void CompletarNivel()
    {
        estadoActual = EstadoJuego.FinNivel;
        Time.timeScale = 0f;
        PlayerPrefs.SetInt("Nivel2_Completado", 1);
        PlayerPrefs.SetInt("Puntaje_Nivel2", puntaje);
        PlayerPrefs.Save();
        PlayerPrefs.SetInt("Nivel2_Completado", 1);
        PlayerPrefs.SetInt("NivelDesbloqueado", 3);
        if (puntaje > PlayerPrefs.GetInt("PuntajeMaximo", 0))
            PlayerPrefs.SetInt("PuntajeMaximo", puntaje);
        PlayerPrefs.Save();

        if (textoResumenFin != null)
            textoResumenFin.text = $"Núcleos de Fuego: {nucleosRecolectados}/{nucleosRequeridos}\nPuntaje Total: {puntaje} pts\nTiempo: {tiempoNivel:F1} s";
        if (panelFinNivel) panelFinNivel.SetActive(true);
    }

    public void ActivarGameOver()
    {
        estadoActual = EstadoJuego.GameOver;
        Time.timeScale = 0f;
        if (panelGameOver) panelGameOver.SetActive(true);
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void CambiarVolumenMusica(float v)
    {
        if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.SetVolumenMusica(v);
    }

    public void CambiarVolumenEfectos(float v)
    {
        if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.SetVolumenEfectos(v);
    }

    [Header("Opciones en Pausa")]
    public GameObject panelOpcionesPausa;
    public Slider sliderMusicaPausa;
    public Slider sliderEfectosPausa;

    public void AbrirOpcionesPausa()
    {
        if (panelPausa != null) panelPausa.SetActive(false);
        if (panelOpcionesPausa != null)
        {
            panelOpcionesPausa.SetActive(true);
            if (sliderMusicaPausa != null) sliderMusicaPausa.value = PlayerPrefs.GetFloat("VolumenMusica", 0.35f);
            if (sliderEfectosPausa != null) sliderEfectosPausa.value = PlayerPrefs.GetFloat("VolumenEfectos", 0.75f);
        }
    }

    public void CerrarOpcionesPausa()
    {
        if (panelOpcionesPausa != null) panelOpcionesPausa.SetActive(false);
        if (panelPausa != null) panelPausa.SetActive(true);
    }

    public void IrAlNivel3()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nivel3_PuzzleLogico");
    }
}