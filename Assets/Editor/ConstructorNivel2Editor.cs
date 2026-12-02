using UnityEngine;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ConstructorNivel2Editor : EditorWindow
{
    [MenuItem("NeoTenochtitlan/Construir Nivel 2 (Zona de Fuego)")]
    public static void ConstruirNivel2()
    {
        ObjetoInteractivoN2.tieneCheckpointN2 = false;
        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        int layerSuelo = LayerMask.NameToLayer("Suelo");
        if (layerSuelo < 0) layerSuelo = 0;
        LayerMask maskSuelo = 1 << layerSuelo;

        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5.8f;
        cam.backgroundColor = new Color(0.11f, 0.03f, 0.02f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        camObj.AddComponent<AudioListener>();
        camObj.transform.position = new Vector3(-2.5f, 1.2f, -10f);

        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        System.Type inputSys = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (inputSys != null) es.AddComponent(inputSys);
        else es.AddComponent<StandaloneInputModule>();

        new GameObject("AudioManager").AddComponent<AudioSintetizador>();

        // Fondo volcánico exclusivo del Nivel 2
        GameObject fondoPadre = new GameObject("Fondo_ZonaFuego");
        Sprite spriteBg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/FondoZonaFuego.png");
        for (int i = -1; i <= 18; i++)
        {
            GameObject bg = new GameObject($"FondoFuego_{i}");
            bg.transform.SetParent(fondoPadre.transform);
            bg.transform.position = new Vector3(i * 15.8f, 1.5f, 5f);
            bg.transform.localScale = new Vector3(1.02f, 1.55f, 1f);
            SpriteRenderer sr = bg.AddComponent<SpriteRenderer>();
            sr.sprite = spriteBg;
            sr.color = Color.white;
            sr.sortingOrder = -10;
        }
        CrearParticulasBrasas();

        // Mundo y Obstáculos Dinámicos
        GameObject mundo = new GameObject("Plataformas_ZonaFuego");
        Sprite spObs = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/PlataformaObsidiana.png");
        Sprite spHolo = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/TerminalHolograma.png");
        Sprite spJade = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/NucleoJade.png");

        CrearPlataforma(mundo.transform, "F1_Inicio", spObs, new Vector2(-2f, -2f), new Vector2(12f, 1.2f), layerSuelo);
        CrearPlataforma(mundo.transform, "F1_PuentePatrulla1", spObs, new Vector2(12.5f, -1.2f), new Vector2(13f, 1f), layerSuelo);
        CrearObjN2("Geiser_Lava_1", spObs, new Vector3(12.5f, 0.8f, 0f), new Vector3(1.6f, 3.2f, 1f), ObjetoInteractivoN2.TipoObjetoN2.GeiserLavaIntermitente, 0);
        CrearPlataforma(mundo.transform, "F1_Alta1", spObs, new Vector2(24f, 0.8f), new Vector2(8f, 0.9f), layerSuelo);

        CrearPlataformaFragil(mundo.transform, "F2_Fragil_1", spObs, new Vector2(32f, 0.8f), new Vector2(4.2f, 0.75f), layerSuelo);
        CrearPlataformaFragil(mundo.transform, "F2_Fragil_2", spObs, new Vector2(38.5f, 1.2f), new Vector2(4.2f, 0.75f), layerSuelo);

        CrearPlataforma(mundo.transform, "F2_Fortaleza", spObs, new Vector2(49f, 0.5f), new Vector2(15f, 1f), layerSuelo);
        CrearPlataforma(mundo.transform, "F2_TorretaBase", spObs, new Vector2(54f, 3.5f), new Vector2(4.5f, 0.8f), layerSuelo);

        CrearPlataforma(mundo.transform, "F3_CheckpointBase", spObs, new Vector2(64.5f, 1.2f), new Vector2(8f, 1f), layerSuelo);
        CrearObjN2("Checkpoint_Fuego_1", spHolo, new Vector3(63.5f, 2.5f, 0f), new Vector3(1f, 1.4f, 1f), ObjetoInteractivoN2.TipoObjetoN2.CheckpointFuego, 0);

        GameObject mov2 = CrearPlataforma(mundo.transform, "F3_MovilVertical", spObs, new Vector2(74.5f, 1.0f), new Vector2(5f, 0.8f), layerSuelo);
        var pm2 = mov2.AddComponent<PlataformaMovilN1>(); pm2.desplazamiento = new Vector2(0f, 2.6f); pm2.velocidad = 2.6f;

        CrearPlataforma(mundo.transform, "F3_ArenaCombate", spObs, new Vector2(88f, 2.5f), new Vector2(16f, 1f), layerSuelo);
        CrearObjN2("Geiser_Lava_2", spObs, new Vector3(88f, 4.5f, 0f), new Vector3(1.6f, 3.2f, 1f), ObjetoInteractivoN2.TipoObjetoN2.GeiserLavaIntermitente, 0);
        CrearPlataforma(mundo.transform, "F3_TorretaBase2", spObs, new Vector2(93f, 5.4f), new Vector2(4.5f, 0.8f), layerSuelo);

        CrearPlataformaFragil(mundo.transform, "F4_Fragil_3", spObs, new Vector2(101f, 2.5f), new Vector2(4.5f, 0.75f), layerSuelo);
        GameObject mov3 = CrearPlataforma(mundo.transform, "F4_MovilFinal", spObs, new Vector2(109f, 2.2f), new Vector2(5.5f, 0.8f), layerSuelo);
        var pm3 = mov3.AddComponent<PlataformaMovilN1>(); pm3.desplazamiento = new Vector2(3.5f, 1.3f); pm3.velocidad = 2.7f;

        CrearPlataforma(mundo.transform, "F4_AltarTezcatlipoca", spObs, new Vector2(126f, 3.0f), new Vector2(18f, 1.2f), layerSuelo);
        CrearObjN2("Checkpoint_Fuego_2", spHolo, new Vector3(117.5f, 4.3f, 0f), new Vector3(1f, 1.4f, 1f), ObjetoInteractivoN2.TipoObjetoN2.CheckpointFuego, 0);

        CrearLimite("Limite_Inicio", new Vector2(-8.2f, 5f), new Vector2(1f, 25f), layerSuelo);
        CrearLimite("Limite_Final", new Vector2(135.2f, 5f), new Vector2(1f, 25f), layerSuelo);

        CrearObjN2("Pozo_Magma_Inferior", spObs, new Vector3(65f, -5.5f, 0f), new Vector3(220f, 1.5f, 1f), ObjetoInteractivoN2.TipoObjetoN2.PozoMagma, 0);

        // Jugador
        GameObject jugador = new GameObject("CiberJaguar");
        jugador.tag = "Player";
        jugador.transform.position = new Vector3(-4f, 0f, 0f);
        jugador.AddComponent<SpriteRenderer>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/CiberJaguar.png");
        Rigidbody2D rb = jugador.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 3f;
        jugador.AddComponent<BoxCollider2D>();

        GameObject detSuelo = new GameObject("DetectorSuelo");
        detSuelo.transform.SetParent(jugador.transform);
        detSuelo.transform.localPosition = new Vector3(0f, -0.55f, 0f);

        CiberJaguarController ctrl = jugador.AddComponent<CiberJaguarController>();
        ctrl.detectorSuelo = detSuelo.transform;
        ctrl.capaSuelo = maskSuelo;
        jugador.AddComponent<CiberJaguarCombateN2>();

        // Enemigos variados + Coloso Jefe
        CrearEnemigo("Centinela_1", spHolo, new Vector3(15f, 0.1f, 0f), new Vector3(1.25f, 1.25f, 1f), EnemigoFuegoN2.TipoEnemigo.CentinelaObsidiana);
        CrearEnemigo("Dron_Fuego_1", spHolo, new Vector3(35f, 3.0f, 0f), new Vector3(1.2f, 0.9f, 1f), EnemigoFuegoN2.TipoEnemigo.DronVoladorFuego);
        CrearEnemigo("Centinela_2", spHolo, new Vector3(47f, 1.8f, 0f), new Vector3(1.25f, 1.25f, 1f), EnemigoFuegoN2.TipoEnemigo.CentinelaObsidiana);
        CrearEnemigo("Torreta_Magma_1", spHolo, new Vector3(54f, 4.6f, 0f), new Vector3(1.2f, 1.2f, 1f), EnemigoFuegoN2.TipoEnemigo.TorretaMagma);
        CrearEnemigo("Centinela_3", spHolo, new Vector3(84f, 3.8f, 0f), new Vector3(1.25f, 1.25f, 1f), EnemigoFuegoN2.TipoEnemigo.CentinelaObsidiana);
        CrearEnemigo("Dron_Fuego_2", spHolo, new Vector3(90f, 5.2f, 0f), new Vector3(1.2f, 0.9f, 1f), EnemigoFuegoN2.TipoEnemigo.DronVoladorFuego);
        CrearEnemigo("Torreta_Magma_2", spHolo, new Vector3(93f, 6.5f, 0f), new Vector3(1.2f, 1.2f, 1f), EnemigoFuegoN2.TipoEnemigo.TorretaMagma);
        CrearEnemigo("Coloso_Tezcatlipoca_Jefe", spHolo, new Vector3(125f, 4.7f, 0f), new Vector3(2.1f, 2.1f, 1f), EnemigoFuegoN2.TipoEnemigo.ColosoTezcatlipoca);

        // Celdas Solares y Reparación
        CrearObjN2("CeldaSolar_1", spJade, new Vector3(22f, 2.0f, 0f), new Vector3(0.85f, 0.85f, 1f), ObjetoInteractivoN2.TipoObjetoN2.CeldaSolar, 0);
        CrearObjN2("CeldaSolar_2", spJade, new Vector3(66.5f, 2.4f, 0f), new Vector3(0.85f, 0.85f, 1f), ObjetoInteractivoN2.TipoObjetoN2.CeldaSolar, 0);
        CrearObjN2("Reparacion_Vida_1", spJade, new Vector3(81f, 3.8f, 0f), new Vector3(0.95f, 0.95f, 1f), ObjetoInteractivoN2.TipoObjetoN2.ReparacionVida, 0);
        CrearObjN2("CeldaSolar_3", spJade, new Vector3(119.5f, 4.3f, 0f), new Vector3(0.85f, 0.85f, 1f), ObjetoInteractivoN2.TipoObjetoN2.CeldaSolar, 0);

        // 15 Núcleos de Fuego + Portal
        Vector3[] posFuego = {
            new Vector3(9f, 0.2f, 0f), new Vector3(16f, 0.2f, 0f), new Vector3(25f, 2.0f, 0f),
            new Vector3(32f, 2.1f, 0f), new Vector3(38.5f, 2.5f, 0f), new Vector3(45f, 1.8f, 0f),
            new Vector3(54f, 5.0f, 0f), new Vector3(74.5f, 4.7f, 0f), new Vector3(83f, 3.8f, 0f),
            new Vector3(91f, 3.8f, 0f), new Vector3(93f, 6.8f, 0f), new Vector3(109f, 4.5f, 0f),
            new Vector3(122f, 4.4f, 0f), new Vector3(126f, 4.4f, 0f), new Vector3(129f, 4.4f, 0f)
        };
        for (int i = 0; i < posFuego.Length; i++)
            CrearObjN2($"NucleoFuego_{i + 1}", spJade, posFuego[i], new Vector3(0.95f, 0.95f, 1f), ObjetoInteractivoN2.TipoObjetoN2.NucleoFuego, 150);

        CrearObjN2("Portal_Obsidiana_Ardiente", AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/PortalDorado.png"),
            new Vector3(132.5f, 4.9f, 0f), new Vector3(1.6f, 2.6f, 1f), ObjetoInteractivoN2.TipoObjetoN2.PortalMetaN2, 500);

        // UI HUD
        Nivel2Manager mgr = new GameObject("GameManagers").AddComponent<Nivel2Manager>();
        mgr.nucleosRequeridos = posFuego.Length;

        GameObject canvasObj = new GameObject("Canvas_UI");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        mgr.textoVidas = CrearTMP(canvasObj.transform, "TxtVidas", "INTEGRIDAD: ♥ ♥ ♥", 28, TextAlignmentOptions.Left,
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(280, -45), new Vector2(500, 50), new Color(1f, 0.45f, 0.35f));
        mgr.textoMunicion = CrearTMP(canvasObj.transform, "TxtMunicion", "SOLAR [F]: 8/12", 28, TextAlignmentOptions.Left,
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(280, -88), new Vector2(500, 50), new Color(1f, 0.88f, 0.2f));
        mgr.textoNucleos = CrearTMP(canvasObj.transform, "TxtNucleos", "FUEGO: 0/15  |  PTS: 0", 28, TextAlignmentOptions.Center,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -55), new Vector2(650, 55), new Color(1f, 0.55f, 0.2f));

        GameObject barra = CrearPanel(canvasObj.transform, "BarraMision", new Color(0.12f, 0.04f, 0.03f, 0.9f),
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 65), new Vector2(1480, 80));
        mgr.textoMision = CrearTMP(barra.transform, "TxtMision",
            "ZONA DE FUEGO: Dispara con [F] a los Centinelas, esquiva el magma y reúne 15 Núcleos.", 26, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1420, 70), new Color(1f, 0.85f, 0.3f));

        Button btnPausa = CrearBoton(canvasObj.transform, "BtnPausa", "PAUSA [ESC]", new Vector2(1, 1), new Vector2(1, 1), new Vector2(-145, -55), new Vector2(220, 62), new Color(0.25f, 0.1f, 0.08f));
        UnityEventTools.AddPersistentListener(btnPausa.onClick, mgr.Pausar);

        // Panel Pausa (Reanudar, Reiniciar, Opciones Volumen, Menú Principal)
        GameObject pPausa = CrearPanel(canvasObj.transform, "PanelPausa", new Color(0.08f, 0.02f, 0.02f, 0.94f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pPausa.transform, "TitP", "SISTEMA EN PAUSA", 54, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 210), new Vector2(800, 85), new Color(1f, 0.6f, 0.2f));
        Button bRean = CrearBoton(pPausa.transform, "BtnReanudar", "REANUDAR", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 85), new Vector2(360, 68), new Color(0.8f, 0.35f, 0.1f));
        UnityEventTools.AddPersistentListener(bRean.onClick, mgr.Reanudar);
        Button bRein = CrearBoton(pPausa.transform, "BtnReiniciar", "REINICIAR NIVEL", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 5), new Vector2(360, 68), new Color(0.3f, 0.15f, 0.15f));
        UnityEventTools.AddPersistentListener(bRein.onClick, mgr.ReiniciarNivel);
        Button bOpcP = CrearBoton(pPausa.transform, "BtnOpcionesPausa", "OPCIONES (VOLUMEN)", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -75), new Vector2(360, 68), new Color(0.7f, 0.25f, 0.1f));
        UnityEventTools.AddPersistentListener(bOpcP.onClick, mgr.AbrirOpcionesPausa);
        Button bMenuP = CrearBoton(pPausa.transform, "BtnMenuPausa", "MENÚ PRINCIPAL", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -155), new Vector2(360, 68), new Color(0.45f, 0.15f, 0.2f));
        UnityEventTools.AddPersistentListener(bMenuP.onClick, mgr.VolverAlMenu);
        pPausa.SetActive(false);

        // Subpanel Opciones en Pausa
        GameObject pOpcPausa = CrearPanel(canvasObj.transform, "PanelOpcionesPausa", new Color(0.08f, 0.02f, 0.02f, 0.96f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pOpcPausa.transform, "TitOpcP", "OPCIONES DE VOLUMEN", 48, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 220), new Vector2(900, 80), new Color(1f, 0.6f, 0.2f));
        CrearTMP(pOpcPausa.transform, "LblMusP", "MÚSICA:", 28, TextAlignmentOptions.Right, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-240, 80), new Vector2(360, 50), Color.white);
        Slider sMusP = CrearSlider(pOpcPausa.transform, "SliderMusicaPausa", new Vector2(180, 80), new Vector2(380, 32));
        UnityEventTools.AddPersistentListener(sMusP.onValueChanged, mgr.CambiarVolumenMusica);
        CrearTMP(pOpcPausa.transform, "LblSfxP", "EFECTOS (SFX):", 28, TextAlignmentOptions.Right, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-240, 10), new Vector2(360, 50), Color.white);
        Slider sSfxP = CrearSlider(pOpcPausa.transform, "SliderEfectosPausa", new Vector2(180, 10), new Vector2(380, 32));
        UnityEventTools.AddPersistentListener(sSfxP.onValueChanged, mgr.CambiarVolumenEfectos);
        Button bVolverOpcP = CrearBoton(pOpcPausa.transform, "BtnVolverOpcPausa", "VOLVER A PAUSA", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -130), new Vector2(380, 70), new Color(0.8f, 0.35f, 0.1f));
        UnityEventTools.AddPersistentListener(bVolverOpcP.onClick, mgr.CerrarOpcionesPausa);
        pOpcPausa.SetActive(false);

        // Panel Nivel Completado
        GameObject pFin = CrearPanel(canvasObj.transform, "PanelFinNivel", new Color(0.08f, 0.04f, 0.02f, 0.95f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pFin.transform, "TitF", "NIVEL 2 COMPLETADO", 56, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 200), new Vector2(900, 85), new Color(1f, 0.84f, 0.15f));
        mgr.textoResumenFin = CrearTMP(pFin.transform, "TextoResumenFin", "", 34, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 55), new Vector2(1000, 160), Color.white);
        Button bSig = CrearBoton(pFin.transform, "BtnSiguienteNivel", "IR AL NIVEL 3 (PUZZLE)", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -85), new Vector2(420, 72), new Color(0.12f, 0.52f, 0.82f));
        UnityEventTools.AddPersistentListener(bSig.onClick, mgr.IrAlNivel3);
        Button bMenuFin = CrearBoton(pFin.transform, "BtnMenuFin", "VOLVER AL MENÚ", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -175), new Vector2(420, 72), new Color(0.25f, 0.28f, 0.45f));
        UnityEventTools.AddPersistentListener(bMenuFin.onClick, mgr.VolverAlMenu);
        pFin.SetActive(false);

        // Panel Game Over
        GameObject pGO = CrearPanel(canvasObj.transform, "PanelGameOver", new Color(0.14f, 0.01f, 0.02f, 0.96f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pGO.transform, "TitGO", "INTEGRIDAD AGOTADA - GAME OVER", 50, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 140), new Vector2(1100, 85), new Color(1f, 0.25f, 0.25f));
        Button bReintGO = CrearBoton(pGO.transform, "BtnReintentar", "REINTENTAR NIVEL 2", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(380, 72), new Color(0.85f, 0.25f, 0.15f));
        UnityEventTools.AddPersistentListener(bReintGO.onClick, mgr.ReiniciarNivel);
        Button bMenuGO = CrearBoton(pGO.transform, "BtnMenuGO", "MENÚ PRINCIPAL", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -80), new Vector2(380, 72), new Color(0.25f, 0.28f, 0.45f));
        UnityEventTools.AddPersistentListener(bMenuGO.onClick, mgr.VolverAlMenu);
        pGO.SetActive(false);

        mgr.panelPausa = pPausa;
        mgr.panelOpcionesPausa = pOpcPausa;
        mgr.sliderMusicaPausa = sMusP;
        mgr.sliderEfectosPausa = sSfxP;
        mgr.panelFinNivel = pFin;
        mgr.panelGameOver = pGO;

        EditorSceneManager.SaveScene(escena, "Assets/Scenes/Nivel2_ZonaFuego.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("¡Nivel 2 construido con Pausa + Opciones de Volumen + Acceso a Nivel 3 + Menú Principal!");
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
        fill.AddComponent<Image>().color = new Color(1f, 0.55f, 0.15f);
        RectTransform rtF = fill.GetComponent<RectTransform>();
        rtF.sizeDelta = Vector2.zero;
        sl.fillRect = rtF;

        return sl;
    }

    static void CrearParticulasBrasas()
    {
        GameObject obj = new GameObject("Brasas_Volcanicas");
        obj.transform.position = new Vector3(65f, 1f, 2f);
        ParticleSystem ps = obj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.35f, 0.05f, 0.75f), new Color(1f, 0.8f, 0.15f, 0.75f));
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.22f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 1.8f);
        main.startLifetime = new ParticleSystem.MinMaxCurve(3f, 6f);
        main.maxParticles = 400;
        main.prewarm = true;

        var em = ps.emission;
        em.rateOverTime = 65f;

        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = new Vector3(160f, 14f, 1f);

        ParticleSystemRenderer psr = obj.GetComponent<ParticleSystemRenderer>();
        psr.material = new Material(Shader.Find("Sprites/Default"));
        psr.sortingOrder = -2;
    }

    static GameObject CrearPlataforma(Transform p, string n, Sprite sp, Vector2 pos, Vector2 esc, int layer)
    {
        GameObject go = new GameObject(n);
        go.transform.SetParent(p);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(esc.x, esc.y, 1f);
        go.layer = layer;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp;
        sr.color = new Color(1f, 0.55f, 0.4f);
        go.AddComponent<BoxCollider2D>();
        return go;
    }

    static void CrearPlataformaFragil(Transform p, string n, Sprite sp, Vector2 pos, Vector2 esc, int layer)
    {
        GameObject go = CrearPlataforma(p, n, sp, pos, esc, layer);
        go.AddComponent<ObjetoInteractivoN2>().tipo = ObjetoInteractivoN2.TipoObjetoN2.PlataformaFragil;
    }

    static GameObject CrearObjN2(string n, Sprite sp, Vector3 pos, Vector3 esc, ObjetoInteractivoN2.TipoObjetoN2 tipo, int val)
    {
        GameObject go = new GameObject(n);
        go.transform.position = pos;
        go.transform.localScale = esc;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp;
        sr.sortingOrder = 4;
        go.AddComponent<BoxCollider2D>().isTrigger = true;
        ObjetoInteractivoN2 s = go.AddComponent<ObjetoInteractivoN2>();
        s.tipo = tipo;
        s.valor = val;
        return go;
    }

    static void CrearEnemigo(string n, Sprite sp, Vector3 pos, Vector3 esc, EnemigoFuegoN2.TipoEnemigo tipo)
    {
        GameObject go = new GameObject(n);
        go.transform.position = pos;
        go.transform.localScale = esc;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp;
        sr.sortingOrder = 7;
        go.AddComponent<BoxCollider2D>().isTrigger = true;
        EnemigoFuegoN2 e = go.AddComponent<EnemigoFuegoN2>();
        e.tipo = tipo;
    }

    static void CrearLimite(string nombre, Vector2 pos, Vector2 tam, int layer)
    {
        GameObject lim = new GameObject(nombre);
        lim.transform.position = pos;
        lim.layer = layer;
        lim.AddComponent<BoxCollider2D>().size = tam;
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