using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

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
}