using UnityEngine;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ConstructorMenuPrincipalEditor : EditorWindow
{
    [MenuItem("NeoTenochtitlan/Construir Menú Principal")]
    public static void ConstruirMenuPrincipal()
    {
        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5.5f;
        cam.backgroundColor = new Color(0.03f, 0.04f, 0.1f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        camObj.AddComponent<AudioListener>();
        camObj.transform.position = new Vector3(0f, 0f, -10f);

        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        System.Type inputSys = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (inputSys != null) es.AddComponent(inputSys);
        else es.AddComponent<StandaloneInputModule>();

        new GameObject("AudioManager").AddComponent<AudioSintetizador>();

        // Fondo panorámico cyber-azteca
        Sprite spFondo = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/FondoNeoTenochtitlan.png");
        if (spFondo != null)
        {
            GameObject bg = new GameObject("FondoMenu");
            bg.transform.position = new Vector3(0f, 0f, 5f);
            bg.transform.localScale = new Vector3(1.35f, 1.5f, 1f);
            SpriteRenderer sr = bg.AddComponent<SpriteRenderer>();
            sr.sprite = spFondo;
            sr.color = new Color(0.75f, 0.85f, 1f);
            sr.sortingOrder = -5;
        }

        // Ciber-Jaguar decorativo en portada
        Sprite spJaguar = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/CiberJaguar.png");
        if (spJaguar != null)
        {
            GameObject jag = new GameObject("CiberJaguar_Portada");
            jag.transform.position = new Vector3(-5.2f, -1.6f, 0f);
            jag.transform.localScale = new Vector3(2.8f, 2.8f, 1f);
            SpriteRenderer srJ = jag.AddComponent<SpriteRenderer>();
            srJ.sprite = spJaguar;
            srJ.sortingOrder = 2;
        }

        MenuPrincipalManager mgr = new GameObject("MenuManager").AddComponent<MenuPrincipalManager>();

        GameObject canvasObj = new GameObject("Canvas_Menu");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        // 1. Panel Principal
        GameObject pMain = CrearPanel(canvasObj.transform, "PanelPrincipal", new Color(0.02f, 0.03f, 0.08f, 0.55f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pMain.transform, "Subtitulo", "VALLE DE ANÁHUAC  •  AÑO 2099", 26, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(140, 355), new Vector2(1100, 50), new Color(0f, 0.95f, 0.9f));
        CrearTMP(pMain.transform, "Titulo", "NEO-TENOCHTITLÁN 2099", 72, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(140, 280), new Vector2(1300, 105), new Color(1f, 0.84f, 0.15f));
        mgr.textoEstadoProgreso = CrearTMP(pMain.transform, "TxtProgreso", "PROGRESO GUARDADO: SECTOR 1 DESBLOQUEADO  |  RÉCORD: 0 PTS", 22, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(140, 205), new Vector2(1200, 45), new Color(0.3f, 1f, 0.65f));

        Button bJugar = CrearBoton(pMain.transform, "BtnJugar", "JUGAR", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(140, 110), new Vector2(440, 72), new Color(0f, 0.65f, 0.5f));
        UnityEventTools.AddPersistentListener(bJugar.onClick, mgr.JugarDesdeInicio);

        Button bCont = CrearBoton(pMain.transform, "BtnContinuar", "CONTINUAR", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(140, 20), new Vector2(440, 72), new Color(0.12f, 0.45f, 0.7f));
        UnityEventTools.AddPersistentListener(bCont.onClick, mgr.ContinuarPartida);

        Button bNiveles = CrearBoton(pMain.transform, "BtnNiveles", "SELECCIONAR SECTOR", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(140, -70), new Vector2(440, 72), new Color(0.15f, 0.3f, 0.55f));
        UnityEventTools.AddPersistentListener(bNiveles.onClick, mgr.AbrirNiveles);

        Button bOpciones = CrearBoton(pMain.transform, "BtnOpciones", "OPCIONES Y CONTROLES", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(140, -160), new Vector2(440, 72), new Color(0.2f, 0.25f, 0.45f));
        UnityEventTools.AddPersistentListener(bOpciones.onClick, mgr.AbrirOpciones);

        Button bCreditos = CrearBoton(pMain.transform, "BtnCreditos", "CRÉDITOS", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(140, -250), new Vector2(440, 72), new Color(0.2f, 0.25f, 0.45f));
        UnityEventTools.AddPersistentListener(bCreditos.onClick, mgr.AbrirCreditos);

        Button bSalir = CrearBoton(pMain.transform, "BtnSalir", "SALIR", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(140, -340), new Vector2(440, 68), new Color(0.55f, 0.15f, 0.15f));
        UnityEventTools.AddPersistentListener(bSalir.onClick, mgr.SalirJuego);

        // 2. Panel Selección de Nivel
        GameObject pNiv = CrearPanel(canvasObj.transform, "PanelNiveles", new Color(0.03f, 0.04f, 0.1f, 0.96f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pNiv.transform, "TitNiv", "SELECCIÓN DE SECTOR", 54, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 260), new Vector2(900, 80), new Color(1f, 0.84f, 0.15f));
        Button bN1 = CrearBoton(pNiv.transform, "BtnN1", "NIVEL 1: CANALES DE NEÓN (EXPLORACIÓN)", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 125), new Vector2(760, 80), new Color(0f, 0.6f, 0.55f));
        UnityEventTools.AddPersistentListener(bN1.onClick, mgr.CargarNivel1);
        Button bN2 = CrearBoton(pNiv.transform, "BtnN2", "NIVEL 2: ZONA DE FUEGO (COMBATE Y JEFE)", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 15), new Vector2(760, 80), new Color(0.8f, 0.3f, 0.1f));
        UnityEventTools.AddPersistentListener(bN2.onClick, mgr.CargarNivel2);
        Button bN3 = CrearBoton(pNiv.transform, "BtnN3", "NIVEL 3: NÚCLEO CELESTIAL (PUZZLE LÓGICO)", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -95), new Vector2(760, 80), new Color(0.15f, 0.5f, 0.85f));
        UnityEventTools.AddPersistentListener(bN3.onClick, mgr.CargarNivel3);
        Button bVolverNiv = CrearBoton(pNiv.transform, "BtnVolverNiv", "VOLVER AL MENÚ", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -235), new Vector2(380, 70), new Color(0.25f, 0.28f, 0.4f));
        UnityEventTools.AddPersistentListener(bVolverNiv.onClick, mgr.MostrarPanelPrincipal);
        pNiv.SetActive(false);

        // 3. Panel Opciones (Volumen Música, Volumen Efectos y Controles)
        GameObject pOpc = CrearPanel(canvasObj.transform, "PanelOpciones", new Color(0.03f, 0.04f, 0.1f, 0.96f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pOpc.transform, "TitOpc", "OPCIONES DE AUDIO Y CONTROLES", 48, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 310), new Vector2(1100, 80), new Color(0f, 0.95f, 0.9f));

        CrearTMP(pOpc.transform, "LblMus", "VOLUMEN DE MÚSICA AMBIENTAL:", 28, TextAlignmentOptions.Right, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-240, 190), new Vector2(540, 50), Color.white);
        Slider sMus = CrearSlider(pOpc.transform, "SliderMusica", new Vector2(240, 190), new Vector2(380, 32));
        UnityEventTools.AddPersistentListener(sMus.onValueChanged, mgr.CambiarMusica);
        mgr.sliderMusica = sMus;

        CrearTMP(pOpc.transform, "LblSfx", "VOLUMEN DE EFECTOS (SFX):", 28, TextAlignmentOptions.Right, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-240, 120), new Vector2(540, 50), Color.white);
        Slider sSfx = CrearSlider(pOpc.transform, "SliderEfectos", new Vector2(240, 120), new Vector2(380, 32));
        UnityEventTools.AddPersistentListener(sSfx.onValueChanged, mgr.CambiarEfectos);
        mgr.sliderEfectos = sSfx;

        CrearTMP(pOpc.transform, "TxtCtrlBody",
            "CONTROLES DEL CIBER-JAGUAR Y PUZZLE:\n" +
            "• Moverse: A / D o Flechas   |   Salto y Doble Salto: Espacio / W\n" +
            "• Disparo Solar (Nivel 2): F o Clic Izquierdo   |   Puzzle (Nivel 3): Clic / Intercambio   |   Pausa: ESC",
            24, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(1400, 170), new Color(0.85f, 0.92f, 1f));

        Button bVolverOpc = CrearBoton(pOpc.transform, "BtnVolverOpc", "GUARDAR Y VOLVER", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -210), new Vector2(400, 72), new Color(0f, 0.6f, 0.5f));
        UnityEventTools.AddPersistentListener(bVolverOpc.onClick, mgr.MostrarPanelPrincipal);
        pOpc.SetActive(false);

        // 4. Panel Créditos
        GameObject pCred = CrearPanel(canvasObj.transform, "PanelCreditos", new Color(0.03f, 0.04f, 0.1f, 0.96f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pCred.transform, "TitCred", "CRÉDITOS Y LICENCIAS DE RECURSOS", 48, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 290), new Vector2(1100, 80), new Color(1f, 0.84f, 0.15f));
        CrearTMP(pCred.transform, "TxtCredBody",
            "NEO-TENOCHTITLÁN 2099\n" +
            "Autora: Laura Berenice Tapia Cid  •  Ingeniería en Desarrollo y Gestión de Software (UTNG, 2026)\n\n" +
            "HERRAMIENTAS Y MOTOR:\n" +
            "• Motor Gráfico: Unity 6.6 (6000.6.0f1) Universal Render Pipeline 2D  |  Lenguaje: C#\n\n" +
            "LICENCIAS DE ARTE Y AUDIO:\n" +
            "• Sprites Pixel-Art y Escenarios: Generación procedural original en C# (Licencia MIT / Obra Propia).\n" +
            "• Música Pentatónica y Efectos de Sonido (SFX): Síntesis de audio PCM procedural en tiempo real (Dominio Público / CC0).",
            24, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(1420, 380), Color.white);
        Button bVolverCred = CrearBoton(pCred.transform, "BtnVolverCred", "VOLVER AL MENÚ", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -240), new Vector2(380, 70), new Color(0.25f, 0.28f, 0.4f));
        UnityEventTools.AddPersistentListener(bVolverCred.onClick, mgr.MostrarPanelPrincipal);
        pCred.SetActive(false);

        // 5. Pantalla Splash Inicial
        GameObject pSplash = CrearPanel(canvasObj.transform, "PanelSplash", new Color(0.01f, 0.02f, 0.06f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pSplash.transform, "LogoEstudio", "UTNG INTERACTIVE  •  PRESENTA", 28, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 90), new Vector2(900, 60), new Color(0f, 0.95f, 0.9f));
        CrearTMP(pSplash.transform, "TituloSplash", "NEO-TENOCHTITLÁN 2099", 78, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(1400, 120), new Color(1f, 0.84f, 0.15f));
        CrearTMP(pSplash.transform, "CargandoSplash", "INICIALIZANDO NÚCLEO DEL QUINTO SOL...", 22, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -95), new Vector2(900, 50), new Color(0.6f, 0.8f, 1f));

        mgr.panelSplash = pSplash;
        mgr.panelPrincipal = pMain;
        mgr.panelNiveles = pNiv;
        mgr.panelOpciones = pOpc;
        mgr.panelCreditos = pCred;

        EditorSceneManager.SaveScene(escena, "Assets/Scenes/MenuPrincipal.unity");
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MenuPrincipal.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Nivel1_Exploracion.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Nivel2_ZonaFuego.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Nivel3_PuzzleLogico.unity", true)
        };
        AssetDatabase.SaveAssets();
        Debug.Log("¡Menú Principal construido con las 4 escenas registradas en Build Settings y Nivel 3 enlazado!");
    }

    static Slider CrearSlider(Transform p, string n, Vector2 pos, Vector2 size)
    {
        GameObject root = new GameObject(n);
        root.transform.SetParent(p, false);
        RectTransform rt = root.AddComponent<RectTransform>();
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        Slider sl = root.AddComponent<Slider>();
        sl.minValue = 0f; sl.maxValue = 1f; sl.value = 0.5f;

        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(root.transform, false);
        bg.AddComponent<Image>().color = new Color(0.15f, 0.2f, 0.35f);
        RectTransform rtBg = bg.GetComponent<RectTransform>();
        rtBg.anchorMin = Vector2.zero; rtBg.anchorMax = Vector2.one; rtBg.sizeDelta = Vector2.zero;

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(root.transform, false);
        RectTransform rtFA = fillArea.AddComponent<RectTransform>();
        rtFA.anchorMin = Vector2.zero; rtFA.anchorMax = Vector2.one; rtFA.sizeDelta = Vector2.zero;

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        fill.AddComponent<Image>().color = new Color(0f, 0.9f, 0.85f);
        RectTransform rtF = fill.GetComponent<RectTransform>();
        rtF.sizeDelta = Vector2.zero;
        sl.fillRect = rtF;

        return sl;
    }

    static GameObject CrearPanel(Transform p, string n, Color c, Vector2 min, Vector2 max, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(n);
        go.transform.SetParent(p, false);
        go.AddComponent<Image>().color = c;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = min; rt.anchorMax = max; rt.anchoredPosition = pos; rt.sizeDelta = size;
        return go;
    }

    static TextMeshProUGUI CrearTMP(Transform p, string n, string txt, float sz, TextAlignmentOptions al, Vector2 min, Vector2 max, Vector2 pos, Vector2 size, Color c)
    {
        GameObject go = new GameObject(n);
        go.transform.SetParent(p, false);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = txt; t.fontSize = sz; t.alignment = al; t.color = c; t.fontStyle = FontStyles.Bold;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = min; rt.anchorMax = max; rt.anchoredPosition = pos; rt.sizeDelta = size;
        return t;
    }

    static Button CrearBoton(Transform p, string n, string lbl, Vector2 min, Vector2 max, Vector2 pos, Vector2 size, Color bg)
    {
        GameObject go = new GameObject(n);
        go.transform.SetParent(p, false);
        go.AddComponent<Image>().color = bg;
        Button b = go.AddComponent<Button>();
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = min; rt.anchorMax = max; rt.anchoredPosition = pos; rt.sizeDelta = size;
        CrearTMP(go.transform, "Texto", lbl, 25, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Color.white);
        return b;
    }
}