using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class MenuPrincipalManager : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject panelSplash;
    public GameObject panelPrincipal;
    public GameObject panelNiveles;
    public GameObject panelOpciones;
    public GameObject panelCreditos;

    [Header("Progreso y Opciones")]
    public TextMeshProUGUI textoEstadoProgreso;
    public Slider sliderMusica;
    public Slider sliderEfectos;

    void Start()
    {
        Time.timeScale = 1f;

        if (sliderMusica != null) sliderMusica.value = PlayerPrefs.GetFloat("VolumenMusica", 0.35f);
        if (sliderEfectos != null) sliderEfectos.value = PlayerPrefs.GetFloat("VolumenEfectos", 0.75f);

        int nivelDesb = PlayerPrefs.GetInt("NivelDesbloqueado", 1);
        int maxPts = PlayerPrefs.GetInt("PuntajeMaximo", 0);

        if (textoEstadoProgreso != null)
            textoEstadoProgreso.text = $"PROGRESO GUARDADO: SECTOR {nivelDesb} DESBLOQUEADO  |  RÉCORD: {maxPts} PTS";

        if (panelSplash != null)
            StartCoroutine(RutinaSplash());
        else
            MostrarPanelPrincipal();
    }

    IEnumerator RutinaSplash()
    {
        panelSplash.SetActive(true);
        if (panelPrincipal) panelPrincipal.SetActive(false);
        if (panelNiveles) panelNiveles.SetActive(false);
        if (panelOpciones) panelOpciones.SetActive(false);
        if (panelCreditos) panelCreditos.SetActive(false);

        yield return new WaitForSeconds(2.2f);
        panelSplash.SetActive(false);
        MostrarPanelPrincipal();
    }

    public void JugarDesdeInicio()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nivel1_Exploracion");
    }

    public void ContinuarPartida()
    {
        Time.timeScale = 1f;
        int nivel = PlayerPrefs.GetInt("NivelDesbloqueado", 1);
        if (nivel >= 3) SceneManager.LoadScene("Nivel3_PuzzleLogico");
        else if (nivel == 2) SceneManager.LoadScene("Nivel2_ZonaFuego");
        else SceneManager.LoadScene("Nivel1_Exploracion");
    }

    public void CargarNivel1()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nivel1_Exploracion");
    }

    public void CargarNivel2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nivel2_ZonaFuego");
    }

    public void CargarNivel3()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nivel3_PuzzleLogico");
    }

    public void CambiarMusica(float val)
    {
        if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.SetVolumenMusica(val);
    }

    public void CambiarEfectos(float val)
    {
        if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.SetVolumenEfectos(val);
    }

    public void MostrarPanelPrincipal()
    {
        if (panelPrincipal) panelPrincipal.SetActive(true);
        if (panelNiveles) panelNiveles.SetActive(false);
        if (panelOpciones) panelOpciones.SetActive(false);
        if (panelCreditos) panelCreditos.SetActive(false);
    }

    public void AbrirNiveles()
    {
        if (panelPrincipal) panelPrincipal.SetActive(false);
        if (panelNiveles) panelNiveles.SetActive(true);
    }

    public void AbrirOpciones()
    {
        if (panelPrincipal) panelPrincipal.SetActive(false);
        if (panelOpciones) panelOpciones.SetActive(true);
    }

    public void AbrirCreditos()
    {
        if (panelPrincipal) panelPrincipal.SetActive(false);
        if (panelCreditos) panelCreditos.SetActive(true);
    }

    public void SalirJuego()
    {
        Application.Quit();
        Debug.Log("Saliendo de Neo-Tenochtitlán 2099...");
    }
}