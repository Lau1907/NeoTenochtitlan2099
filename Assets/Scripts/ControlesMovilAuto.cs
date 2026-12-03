using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ControlesMovilAuto : MonoBehaviour
{
    public static float MovimientoHorizontal { get; private set; }
    public static bool SaltoSolicitado { get; private set; }
    public static bool AccionSolicitada { get; private set; }
    public static event Action OnAccionPulsada;

    // Cambia a true si quieres ver los botones táctiles también en el Editor de Unity
    private const bool FORZAR_EN_EDITOR = false;

    private static ControlesMovilAuto instancia;
    private GameObject canvasRaiz;
    private Text textoBotonAccion;
    private bool izqPresionado;
    private bool derPresionado;
    private float timerAccion = 0f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void InicializarAutomaticamente()
    {
        if (!Application.isMobilePlatform && !FORZAR_EN_EDITOR) return;
        if (instancia != null) return;

        GameObject go = new GameObject("SistemaControlesMovilAuto");
        DontDestroyOnLoad(go);
        instancia = go.AddComponent<ControlesMovilAuto>();
    }

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        instancia = this;

        CrearInterfazTactil();
        ActualizarEstadoPorEscena(SceneManager.GetActiveScene().name);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene escena, LoadSceneMode modo)
    {
        izqPresionado = false;
        derPresionado = false;
        MovimientoHorizontal = 0f;
        SaltoSolicitado = false;
        AccionSolicitada = false;
        timerAccion = 0f;
        ActualizarEstadoPorEscena(escena.name);
    }

    void ActualizarEstadoPorEscena(string nombreEscena)
    {
        if (canvasRaiz == null) return;

        bool mostrarControles = nombreEscena == "Nivel1_Exploracion" || nombreEscena == "Nivel2_ZonaFuego";
        canvasRaiz.SetActive(mostrarControles);

        if (textoBotonAccion != null)
        {
            textoBotonAccion.text = nombreEscena == "Nivel1_Exploracion" ? "E" : "F";
        }
    }

    void Update()
    {
        float dir = 0f;
        if (izqPresionado) dir -= 1f;
        if (derPresionado) dir += 1f;
        MovimientoHorizontal = Mathf.Clamp(dir, -1f, 1f);

        if (timerAccion > 0f)
        {
            timerAccion -= Time.unscaledDeltaTime;
            if (timerAccion <= 0f)
                AccionSolicitada = false;
        }
    }

    void DispararAccion()
    {
        AccionSolicitada = true;
        timerAccion = 0.25f;
        OnAccionPulsada?.Invoke();
    }

    public static void ConsumirSalto() => SaltoSolicitado = false;

    public static void ConsumirAccion()
    {
        AccionSolicitada = false;
        if (instancia != null) instancia.timerAccion = 0f;
    }

    void CrearInterfazTactil()
    {
        canvasRaiz = new GameObject("Canvas_ControlesMovilAuto");
        canvasRaiz.transform.SetParent(transform, false);

        Canvas canvas = canvasRaiz.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasRaiz.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasRaiz.AddComponent<GraphicRaycaster>();

        CrearBotonSostenido(
            "Btn_Izquierda", "<",
            new Vector2(0f, 0f), new Vector2(0f, 0f),
            new Vector2(140f, 140f), new Vector2(150f, 150f),
            () => izqPresionado = true,
            () => izqPresionado = false
        );

        CrearBotonSostenido(
            "Btn_Derecha", ">",
            new Vector2(0f, 0f), new Vector2(0f, 0f),
            new Vector2(320f, 140f), new Vector2(150f, 150f),
            () => derPresionado = true,
            () => derPresionado = false
        );

        GameObject btnAccion = CrearBotonPulsacion(
            "Btn_Accion", "E",
            new Vector2(1f, 0f), new Vector2(1f, 0f),
            new Vector2(-330f, 140f), new Vector2(140f, 140f),
            DispararAccion
        );
        textoBotonAccion = btnAccion.GetComponentInChildren<Text>();

        CrearBotonPulsacion(
            "Btn_Salto", "SALTAR",
            new Vector2(1f, 0f), new Vector2(1f, 0f),
            new Vector2(-145f, 140f), new Vector2(170f, 150f),
            () => SaltoSolicitado = true
        );
    }

    GameObject CrearBaseBoton(string nombre, string etiqueta, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        GameObject btnObj = new GameObject(nombre);
        btnObj.transform.SetParent(canvasRaiz.transform, false);

        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0.05f, 0.85f, 0.75f, 0.38f);
        img.raycastTarget = true;

        GameObject txtObj = new GameObject("Texto");
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform txtRt = txtObj.AddComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero;
        txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = Vector2.zero;
        txtRt.offsetMax = Vector2.zero;

        Text txt = txtObj.AddComponent<Text>();
        txt.text = etiqueta;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = etiqueta.Length > 2 ? 28 : 48;
        txt.fontStyle = FontStyle.Bold;
        txt.color = Color.white;
        txt.raycastTarget = false;

        return btnObj;
    }

    void CrearBotonSostenido(string nombre, string etiqueta, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Action alPresionar, Action alSoltar)
    {
        GameObject btnObj = CrearBaseBoton(nombre, etiqueta, anchorMin, anchorMax, pos, size);
        EventTrigger trigger = btnObj.AddComponent<EventTrigger>();

        var downEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
        downEntry.callback.AddListener(_ => alPresionar?.Invoke());
        trigger.triggers.Add(downEntry);

        var upEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
        upEntry.callback.AddListener(_ => alSoltar?.Invoke());
        trigger.triggers.Add(upEntry);

        var exitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exitEntry.callback.AddListener(_ => alSoltar?.Invoke());
        trigger.triggers.Add(exitEntry);
    }

    GameObject CrearBotonPulsacion(string nombre, string etiqueta, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Action alPresionar)
    {
        GameObject btnObj = CrearBaseBoton(nombre, etiqueta, anchorMin, anchorMax, pos, size);

        Button btn = btnObj.AddComponent<Button>();
        btn.transition = Selectable.Transition.ColorTint;
        btn.onClick.AddListener(() => alPresionar?.Invoke());

        return btnObj;
    }
}