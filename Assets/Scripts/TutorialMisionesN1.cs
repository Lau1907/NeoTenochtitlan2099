using UnityEngine;
using TMPro;

public class TutorialMisionesN1 : MonoBehaviour
{
    public static TutorialMisionesN1 Instancia;

    [Header("UI de Misiones")]
    public TextMeshProUGUI textoMision;
    public TextMeshProUGUI textoPuntaje;

    [Header("Objetivos del Nivel 1")]
    public int nucleosRequeridos = 5;
    private int nucleosRecolectados = 0;
    private int puntaje = 0;

    private int pasoActual = 0;
    private float tiempoMoviendo = 0f;
    private bool terminalActivada = false;

    void Awake() => Instancia = this;

    void Start() => ActualizarUI();

    public void RegistrarMovimiento()
    {
        if (pasoActual != 0) return;
        tiempoMoviendo += Time.deltaTime;
        if (tiempoMoviendo >= 0.7f)
        {
            pasoActual = 1;
            ActualizarUI();
        }
    }

    public void RegistrarSalto()
    {
        if (pasoActual != 1) return;
        pasoActual = 2;
        ActualizarUI();
    }

    public void RegistrarInteraccionTerminal()
    {
        if (terminalActivada) return;
        terminalActivada = true;
        SumarPuntaje(100);

        if (pasoActual <= 2)
        {
            pasoActual = nucleosRecolectados >= nucleosRequeridos ? 4 : 3;
            ActualizarUI();
        }
    }

    public void RecolectarNucleo(int puntos)
    {
        nucleosRecolectados++;
        SumarPuntaje(puntos);

        // Solo avanza a Misión 4 si ya completó las misiones 1, 2 y 3
        if (pasoActual == 3 && nucleosRecolectados >= nucleosRequeridos)
            pasoActual = 4;

        ActualizarUI();
    }

    public void SumarPuntaje(int cantidad)
    {
        puntaje += cantidad;
        if (textoPuntaje != null)
            textoPuntaje.text = $"JADE: {nucleosRecolectados}/{nucleosRequeridos}  |  PTS: {puntaje}";
    }

    public bool PuedeCompletarNivel() => terminalActivada && nucleosRecolectados >= nucleosRequeridos;
    public int ObtenerPuntaje() => puntaje;

    void ActualizarUI()
    {
        if (textoPuntaje != null)
            textoPuntaje.text = $"JADE: {nucleosRecolectados}/{nucleosRequeridos}  |  PTS: {puntaje}";

        if (textoMision == null) return;

        switch (pasoActual)
        {
            case 0:
                textoMision.text = "MISIÓN 1/4: Usa [A / D] o [Flechas] para explorar los Canales de Neón.";
                break;
            case 1:
                textoMision.text = "MISIÓN 2/4: Presiona [ESPACIO] o [W] para saltar sobre las plataformas de obsidiana.";
                break;
            case 2:
                textoMision.text = "MISIÓN 3/4: Acércate al Holograma de Quetzalcóatl y presiona [E] para sincronizar.";
                break;
            case 3:
                textoMision.text = $"MISIÓN 4/4: Recolecta los Núcleos de Jade ({nucleosRecolectados}/{nucleosRequeridos}). Sin penalizaciones.";
                break;
            case 4:
                textoMision.text = "¡ENERGÍA LISTA! Cruza el Portal Dorado al final del canal.";
                break;
        }
    }
}