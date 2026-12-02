using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class Nivel1Manager : MonoBehaviour
{
    public static Nivel1Manager Instancia;

    public enum EstadoNivel { Jugar, Pausado, FinNivel, GameOver }
    public EstadoNivel estadoActual = EstadoNivel.Jugar;

    [Header("Paneles UI")]
    public GameObject panelPausa;
    public GameObject panelFinNivel;
    public GameObject panelGameOver;

    [Header("Textos Fin de Nivel")]
    public TextMeshProUGUI textoResumenFin;
    public string nombreSiguienteEscena = "Nivel2_ZonaFuego";

    private float tiempoNivel = 0f;

    void Awake()
    {
        Instancia = this;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (estadoActual == EstadoNivel.Jugar)
        {
            tiempoNivel += Time.deltaTime;
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (estadoActual == EstadoNivel.Jugar) Pausar();
            else if (estadoActual == EstadoNivel.Pausado) Reanudar();
        }
    }

    public bool EstaJugando() => estadoActual == EstadoNivel.Jugar;

    public void Pausar()
    {
        estadoActual = EstadoNivel.Pausado;
        Time.timeScale = 0f;
        if (panelPausa != null) panelPausa.SetActive(true);
    }

    public void Reanudar()
    {
        estadoActual = EstadoNivel.Jugar;
        Time.timeScale = 1f;
        if (panelPausa != null) panelPausa.SetActive(false);
    }

    public void CompletarNivel()
    {
        estadoActual = EstadoNivel.FinNivel;
        Time.timeScale = 0f;

        int pts = TutorialMisionesN1.Instancia != null ? TutorialMisionesN1.Instancia.ObtenerPuntaje() : 0;
        PlayerPrefs.SetInt("NivelDesbloqueado", 2);
        PlayerPrefs.SetInt("PuntajeN1", pts);
        PlayerPrefs.Save();
        PlayerPrefs.SetInt("Nivel1_Completado", 1);
        if (PlayerPrefs.GetInt("NivelDesbloqueado", 1) < 2)
            PlayerPrefs.SetInt("NivelDesbloqueado", 2);
        if (pts > PlayerPrefs.GetInt("PuntajeMaximo", 0))
            PlayerPrefs.SetInt("PuntajeMaximo", pts);
        PlayerPrefs.Save();

        if (textoResumenFin != null)
            textoResumenFin.text = $"¡CANALES DE NEÓN SINCRONIZADOS!\nPuntaje: {pts} pts\nTiempo: {tiempoNivel:F1} s";

        if (panelFinNivel != null) panelFinNivel.SetActive(true);
    }

    public void ActivarGameOver()
    {
        estadoActual = EstadoNivel.GameOver;
        Time.timeScale = 0f;
        if (panelGameOver != null) panelGameOver.SetActive(true);
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void SiguienteNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreSiguienteEscena);
    }

    public void SalirAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void IrANivel2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nivel2_ZonaFuego");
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
}