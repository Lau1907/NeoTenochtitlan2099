using UnityEngine;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ConstructorNivel3Editor : EditorWindow
{
    [MenuItem("NeoTenochtitlan/Construir Nivel 3 (Puzzle Lógico)")]
    public static void ConstruirNivel3()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // 1. Cámara y Entorno Visual
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5.8f;
        cam.backgroundColor = new Color(0.03f, 0.06f, 0.14f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        camObj.AddComponent<AudioListener>();
        camObj.transform.position = new Vector3(0f, 0f, -10f);

        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        System.Type inputSys = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (inputSys != null) es.AddComponent(inputSys);
        else es.AddComponent<StandaloneInputModule>();

        new GameObject("AudioManager").AddComponent<AudioSintetizador>();

        Sprite spFondo = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/FondoNeoTenochtitlan.png");
        if (spFondo != null)
        {
            GameObject bg = new GameObject("Fondo_TemploLogico");
            bg.transform.position = new Vector3(0f, 0f, 5f);
            bg.transform.localScale = new Vector3(1.38f, 1.52f, 1f);
            SpriteRenderer sr = bg.AddComponent<SpriteRenderer>();
            sr.sprite = spFondo;
            sr.color = new Color(0.75f, 0.90f, 1f);
            sr.sortingOrder = -10;
        }

        CrearParticulasFlujo();

        // 2. Manager y Canvas Adaptable
        Nivel3PuzzleManager mgr = new GameObject("Nivel3PuzzleManager").AddComponent<Nivel3PuzzleManager>();

        GameObject canvasObj = new GameObject("Canvas_PuzzleN3");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject panelBase = CrearPanel(canvasObj.transform, "PanelPuzzlePrincipal", new Color(0.02f, 0.05f, 0.12f, 0.68f),
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        mgr.textoEtapa = CrearTMP(panelBase.transform, "TxtEtapa", "CIRCUITO 1/3", 34, TextAlignmentOptions.Center,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -60), new Vector2(1650, 60), new Color(1f, 0.85f, 0.2f));

        mgr.textoRetoLogico = CrearTMP(panelBase.transform, "TxtRetoLogico", "", 23, TextAlignmentOptions.Center,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -125), new Vector2(1720, 70), new Color(0.72f, 0.98f, 0.95f));

        Button btnPausa = CrearBoton(panelBase.transform, "BtnPausa", "PAUSA [ESC]",
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-145, -55), new Vector2(220, 58), new Color(0.15f, 0.24f, 0.40f));
        UnityEventTools.AddPersistentListener(btnPausa.onClick, mgr.Pausar);

        // Nodos visibles Punto A y Punto B + conducto de flujo
        CrearTMP(panelBase.transform, "PuntoA_Label", "◆ PUNTO A (ORIGEN)", 24, TextAlignmentOptions.Left,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-780, 205), new Vector2(280, 48), new Color(0.1f, 1f, 0.85f));
        CrearTMP(panelBase.transform, "PuntoB_Label", "PUNTO B (DESTINO) ◆", 24, TextAlignmentOptions.Right,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(780, -205), new Vector2(280, 48), new Color(1f, 0.85f, 0.2f));

        GameObject railBg = new GameObject("ConductoBase_AB");
        railBg.transform.SetParent(panelBase.transform, false);
        Image imgRailBg = railBg.AddComponent<Image>();
        imgRailBg.color = new Color(0.16f, 0.24f, 0.38f, 0.75f);
        RectTransform rtRailBg = railBg.GetComponent<RectTransform>();
        rtRailBg.anchorMin = new Vector2(0.5f, 0.5f);
        rtRailBg.anchorMax = new Vector2(0.5f, 0.5f);
        rtRailBg.anchoredPosition = new Vector2(0f, -210f);
        rtRailBg.sizeDelta = new Vector2(1180f, 14f);

        GameObject railFlow = new GameObject("FlujoEnergia_AB");
        railFlow.transform.SetParent(panelBase.transform, false);
        Image imgRailFlow = railFlow.AddComponent<Image>();
        imgRailFlow.color = new Color(0.1f, 0.95f, 0.85f, 0.95f);
        imgRailFlow.type = Image.Type.Filled;
        imgRailFlow.fillMethod = Image.FillMethod.Horizontal;
        imgRailFlow.fillAmount = 0f;
        RectTransform rtRailFlow = railFlow.GetComponent<RectTransform>();
        rtRailFlow.anchorMin = new Vector2(0.5f, 0.5f);
        rtRailFlow.anchorMax = new Vector2(0.5f, 0.5f);
        rtRailFlow.anchoredPosition = new Vector2(0f, -210f);
        rtRailFlow.sizeDelta = new Vector2(1180f, 14f);
        mgr.lineaFlujoGlobal = imgRailFlow;

        // Contenedor de piezas del circuito
        GameObject boardObj = new GameObject("TableroCircuito");
        boardObj.transform.SetParent(panelBase.transform, false);
        RectTransform rtBoard = boardObj.AddComponent<RectTransform>();
        rtBoard.anchorMin = new Vector2(0.5f, 0.5f);
        rtBoard.anchorMax = new Vector2(0.5f, 0.5f);
        rtBoard.anchoredPosition = new Vector2(0f, 10f);
        rtBoard.sizeDelta = new Vector2(1240f, 430f);
        mgr.tableroContenedor = boardObj.transform;

        mgr.textoDiagnosticoFlujo = CrearTMP(panelBase.transform, "TxtDiagnostico", "", 24, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -252), new Vector2(1600, 48), new Color(0.45f, 1f, 0.78f));

        mgr.textoPistaActiva = CrearTMP(panelBase.transform, "TxtPista", "", 21, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -302), new Vector2(1680, 48), new Color(1f, 0.88f, 0.45f));

        mgr.botonModo = CrearBoton(panelBase.transform, "BtnModo", "MODO: ROTAR CONECTOR (+90°)",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-240, 62), new Vector2(410, 60), new Color(0.12f, 0.45f, 0.72f));
        mgr.textoModo = mgr.botonModo.GetComponentInChildren<TextMeshProUGUI>();
        UnityEventTools.AddPersistentListener(mgr.botonModo.onClick, mgr.AlternarModo);

        Button btnPista = CrearBoton(panelBase.transform, "BtnPista", "PEDIR PISTA",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(240, 62), new Vector2(340, 60), new Color(0.68f, 0.42f, 0.08f));
        UnityEventTools.AddPersistentListener(btnPista.onClick, mgr.PedirPista);

        // Panel Pausa + Subpanel Opciones Volumen
        GameObject pPausa = CrearPanel(canvasObj.transform, "PanelPausa", new Color(0.02f, 0.04f, 0.09f, 0.95f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pPausa.transform, "TitP", "SISTEMA EN PAUSA", 54, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 210), new Vector2(800, 85), new Color(0f, 0.96f, 0.83f));
        Button bRean = CrearBoton(pPausa.transform, "BtnReanudar", "REANUDAR", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 85), new Vector2(360, 68), new Color(0f, 0.65f, 0.58f));
        UnityEventTools.AddPersistentListener(bRean.onClick, mgr.Reanudar);
        Button bRein = CrearBoton(pPausa.transform, "BtnReiniciar", "REINICIAR PUZZLE", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 5), new Vector2(360, 68), new Color(0.18f, 0.25f, 0.38f));
        UnityEventTools.AddPersistentListener(bRein.onClick, mgr.ReiniciarNivel);
        Button bOpcP = CrearBoton(pPausa.transform, "BtnOpcionesPausa", "OPCIONES (VOLUMEN)", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -75), new Vector2(360, 68), new Color(0.12f, 0.45f, 0.7f));
        UnityEventTools.AddPersistentListener(bOpcP.onClick, mgr.AbrirOpcionesPausa);
        Button bMenuP = CrearBoton(pPausa.transform, "BtnMenuPausa", "MENÚ PRINCIPAL", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -155), new Vector2(360, 68), new Color(0.45f, 0.15f, 0.2f));
        UnityEventTools.AddPersistentListener(bMenuP.onClick, mgr.VolverAlMenu);
        pPausa.SetActive(false);

        GameObject pOpcPausa = CrearPanel(canvasObj.transform, "PanelOpcionesPausa", new Color(0.02f, 0.04f, 0.09f, 0.96f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pOpcPausa.transform, "TitOpcP", "OPCIONES DE VOLUMEN", 48, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 220), new Vector2(900, 80), new Color(0f, 0.96f, 0.83f));
        CrearTMP(pOpcPausa.transform, "LblMusP", "MÚSICA:", 28, TextAlignmentOptions.Right, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-240, 80), new Vector2(360, 50), Color.white);
        Slider sMusP = CrearSlider(pOpcPausa.transform, "SliderMusicaPausa", new Vector2(180, 80), new Vector2(380, 32));
        UnityEventTools.AddPersistentListener(sMusP.onValueChanged, mgr.CambiarVolumenMusica);
        CrearTMP(pOpcPausa.transform, "LblSfxP", "EFECTOS (SFX):", 28, TextAlignmentOptions.Right, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-240, 10), new Vector2(360, 50), Color.white);
        Slider sSfxP = CrearSlider(pOpcPausa.transform, "SliderEfectosPausa", new Vector2(180, 10), new Vector2(380, 32));
        UnityEventTools.AddPersistentListener(sSfxP.onValueChanged, mgr.CambiarVolumenEfectos);
        Button bVolverOpcP = CrearBoton(pOpcPausa.transform, "BtnVolverOpcPausa", "VOLVER A PAUSA", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -130), new Vector2(380, 70), new Color(0f, 0.65f, 0.58f));
        UnityEventTools.AddPersistentListener(bVolverOpcP.onClick, mgr.CerrarOpcionesPausa);
        pOpcPausa.SetActive(false);

        // Panel Fin de Nivel (Victoria)
        GameObject pFin = CrearPanel(canvasObj.transform, "PanelFinNivel", new Color(0.02f, 0.06f, 0.12f, 0.96f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pFin.transform, "TitF", "¡NIVEL 3 COMPLETADO — FLUJO RESTAURADO!", 48, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 220), new Vector2(1400, 85), new Color(1f, 0.84f, 0.15f));
        mgr.textoResumenFin = CrearTMP(pFin.transform, "TextoResumenFin", "", 28, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 35), new Vector2(1200, 220), Color.white);
        Button bRep = CrearBoton(pFin.transform, "BtnRepetir", "REINTENTAR NIVEL 3", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -125), new Vector2(400, 70), new Color(0f, 0.65f, 0.58f));
        UnityEventTools.AddPersistentListener(bRep.onClick, mgr.ReiniciarNivel);
        Button bMenuFin = CrearBoton(pFin.transform, "BtnMenuFin", "VOLVER AL MENÚ PRINCIPAL", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -210), new Vector2(400, 70), new Color(0.25f, 0.28f, 0.45f));
        UnityEventTools.AddPersistentListener(bMenuFin.onClick, mgr.VolverAlMenu);
        pFin.SetActive(false);

        mgr.panelPausa = pPausa;
        mgr.panelOpcionesPausa = pOpcPausa;
        mgr.sliderMusicaPausa = sMusP;
        mgr.sliderEfectosPausa = sSfxP;
        mgr.panelFinNivel = pFin;

        EditorSceneManager.SaveScene(escena, "Assets/Scenes/Nivel3_PuzzleLogico.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("¡Nivel 3 (Puzzle A → B con Flujo Energético) construido en Assets/Scenes/Nivel3_PuzzleLogico.unity!");
    }

    static void CrearParticulasFlujo()
    {
        GameObject obj = new GameObject("Particulas_Energia");
        obj.transform.position = new Vector3(0f, 0f, 2f);
        ParticleSystem ps = obj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.1f, 0.95f, 0.88f, 0.65f), new Color(1f, 0.85f, 0.2f, 0.65f));
        main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.24f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.3f, 0.9f);
        main.startLifetime = new ParticleSystem.MinMaxCurve(4f, 7f);
        main.maxParticles = 280;
        main.prewarm = true;

        var em = ps.emission;
        em.rateOverTime = 45f;

        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = new Vector3(24f, 12f, 1f);

        ParticleSystemRenderer psr = obj.GetComponent<ParticleSystemRenderer>();
        psr.material = new Material(Shader.Find("Sprites/Default"));
        psr.sortingOrder = -2;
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
        CrearTMP(go.transform, "Texto", lbl, 23, TextAlignmentOptions.Center, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Color.white);
        return b;
    }
}