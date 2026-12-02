using UnityEngine;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ConstructorNivel1Editor : EditorWindow
{
    [MenuItem("NeoTenochtitlan/Construir Solo Nivel 1 (Avance 1)")]
    public static void ConstruirNivel1Avance1()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        ObjetoInteractivoN1.tieneCheckpoint = false;
        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        int layerSuelo = CrearLayerSiNoExiste("Suelo");
        LayerMask maskSuelo = 1 << layerSuelo;

        // 1. Cámara Principal
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5.8f;
        cam.backgroundColor = new Color(0.03f, 0.04f, 0.09f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        camObj.AddComponent<AudioListener>();
        camObj.transform.position = new Vector3(-2.5f, 1.2f, -10f);

        // 2. EventSystem
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        System.Type inputSys = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (inputSys != null) es.AddComponent(inputSys);
        else es.AddComponent<StandaloneInputModule>();

        // 3. AudioManager
        GameObject audioObj = new GameObject("AudioManager");
        audioObj.AddComponent<AudioSintetizador>();

        // 4. Fondo extendido (240 unidades de longitud sin cortes) + Partículas ambientales
        GameObject fondoPadre = new GameObject("Fondo_NeoTenochtitlan");
        Sprite spriteBg = CargarSprite("FondoNeoTenochtitlan.png", 64f);
        for (int i = -1; i <= 16; i++)
        {
            GameObject bg = new GameObject($"Fondo_{i}");
            bg.transform.SetParent(fondoPadre.transform);
            bg.transform.position = new Vector3(i * 15f, 1.5f, 5f);
            bg.transform.localScale = new Vector3(1.02f, 1.55f, 1f);
            SpriteRenderer sr = bg.AddComponent<SpriteRenderer>();
            sr.sprite = spriteBg;
            sr.sortingOrder = -10;
        }
        CrearParticulasAmbientales();

        // 5. Mundo de Obsidiana (4 Sectores amplios y bien separados)
        GameObject mundoPadre = new GameObject("Plataformas_Obsidiana");
        Sprite spriteObs = CargarSprite("PlataformaObsidiana.png", 64f);
        Sprite spHolo = CargarSprite("TerminalHolograma.png", 64f);

        // --- SECTOR 1: CANALES DE NEÓN (Tutorial + Primer Puente Láser) ---
        CrearPlataforma(mundoPadre.transform, "S1_Piso_Inicio", spriteObs, new Vector2(-2f, -2f), new Vector2(12f, 1.2f), layerSuelo);
        CrearPlataforma(mundoPadre.transform, "S1_Escalon_1", spriteObs, new Vector2(7f, -0.6f), new Vector2(5.5f, 0.8f), layerSuelo);
        CrearPlataforma(mundoPadre.transform, "S1_Terminal_1", spriteObs, new Vector2(15f, 0.6f), new Vector2(8f, 1f), layerSuelo);

        // Interruptor + Puente Láser 1
        CrearPlataforma(mundoPadre.transform, "S1_Plataforma_Interruptor1", spriteObs, new Vector2(24f, 1.8f), new Vector2(5.5f, 0.8f), layerSuelo);
        GameObject puente1 = CrearPlataforma(mundoPadre.transform, "Puente_Holografico_1", spriteObs, new Vector2(33f, 1.8f), new Vector2(8.5f, 0.7f), layerSuelo);
        puente1.GetComponent<SpriteRenderer>().color = new Color(0f, 1f, 0.9f, 0.85f);
        puente1.SetActive(false);

        GameObject int1 = CrearTrigger("Interruptor_Puente_1", spHolo, new Vector3(24f, 3.1f, 0f), new Vector3(1.1f, 1.5f, 1f),
            ObjetoInteractivoN1.TipoObjeto.InterruptorPuente, 150);
        int1.GetComponent<ObjetoInteractivoN1>().objetoVinculado = puente1;

        // --- SECTOR 2: JARDINES FLOTANTES Y GEISERES DE JADE ---
        CrearPlataforma(mundoPadre.transform, "S2_Checkpoint1_Base", spriteObs, new Vector2(43f, 1.2f), new Vector2(8f, 1f), layerSuelo);
        CrearTrigger("Checkpoint_1", spHolo, new Vector3(41.5f, 2.5f, 0f), new Vector3(1.0f, 1.4f, 1f),
            ObjetoInteractivoN1.TipoObjeto.CheckpointTotem, 0);

        // Impulsor de viento que lanza hacia terraza superior
        CrearTrigger("Geiser_Jade_1", spriteObs, new Vector3(45.5f, 2.2f, 0f), new Vector3(2.2f, 1.2f, 1f),
            ObjetoInteractivoN1.TipoObjeto.ImpulsorViento, 0);
        CrearPlataforma(mundoPadre.transform, "S2_Terraza_Alta", spriteObs, new Vector2(53f, 4.2f), new Vector2(7.5f, 0.9f), layerSuelo);

        // Serie de plataformas móviles dinámicas
        GameObject mov1 = CrearPlataforma(mundoPadre.transform, "S2_Movil_Vertical1", spriteObs, new Vector2(62.5f, 2.2f), new Vector2(5f, 0.8f), layerSuelo);
        var pm1 = mov1.AddComponent<PlataformaMovilN1>(); pm1.desplazamiento = new Vector2(0f, 2.0f); pm1.velocidad = 2.0f;

        GameObject mov2 = CrearPlataforma(mundoPadre.transform, "S2_Movil_Horizontal1", spriteObs, new Vector2(72.5f, 1.5f), new Vector2(5.5f, 0.8f), layerSuelo);
        var pm2 = mov2.AddComponent<PlataformaMovilN1>(); pm2.desplazamiento = new Vector2(3.2f, 0f); pm2.velocidad = 1.7f;

        CrearPlataforma(mundoPadre.transform, "S2_Terminal_2", spriteObs, new Vector2(83.5f, 1.5f), new Vector2(8.5f, 1f), layerSuelo);

        // --- SECTOR 3: LABERINTO DE OBSIDIANA ---
        CrearPlataforma(mundoPadre.transform, "S3_Checkpoint2_Base", spriteObs, new Vector2(94f, 0.5f), new Vector2(7.5f, 1f), layerSuelo);
        CrearTrigger("Checkpoint_2", spHolo, new Vector3(92.5f, 1.8f, 0f), new Vector3(1.0f, 1.4f, 1f),
            ObjetoInteractivoN1.TipoObjeto.CheckpointTotem, 0);

        // Ruta baja con puente activable + ruta alta con impulsor
        CrearPlataforma(mundoPadre.transform, "S3_Isla_Interruptor2", spriteObs, new Vector2(103.5f, -0.8f), new Vector2(6f, 0.9f), layerSuelo);
        GameObject puente2 = CrearPlataforma(mundoPadre.transform, "Puente_Holografico_2", spriteObs, new Vector2(113f, -0.8f), new Vector2(9f, 0.7f), layerSuelo);
        puente2.GetComponent<SpriteRenderer>().color = new Color(0f, 1f, 0.9f, 0.85f);
        puente2.SetActive(false);

        GameObject int2 = CrearTrigger("Interruptor_Puente_2", spHolo, new Vector3(103.5f, 0.5f, 0f), new Vector3(1.1f, 1.5f, 1f),
            ObjetoInteractivoN1.TipoObjeto.InterruptorPuente, 150);
        int2.GetComponent<ObjetoInteractivoN1>().objetoVinculado = puente2;

        // Segundo impulsor hacia el cielo
        CrearTrigger("Geiser_Jade_2", spriteObs, new Vector3(121f, -0.2f, 0f), new Vector3(2.2f, 1.2f, 1f),
            ObjetoInteractivoN1.TipoObjeto.ImpulsorViento, 0);
        CrearPlataforma(mundoPadre.transform, "S3_Mirador_Celeste", spriteObs, new Vector2(129f, 3.6f), new Vector2(8f, 0.9f), layerSuelo);

        GameObject mov3 = CrearPlataforma(mundoPadre.transform, "S3_Movil_Diagonal", spriteObs, new Vector2(139.5f, 2.2f), new Vector2(5.5f, 0.8f), layerSuelo);
        var pm3 = mov3.AddComponent<PlataformaMovilN1>(); pm3.desplazamiento = new Vector2(2.2f, 1.5f); pm3.velocidad = 1.9f;

        CrearPlataforma(mundoPadre.transform, "S3_Terminal_3", spriteObs, new Vector2(150.5f, 2.0f), new Vector2(8.5f, 1f), layerSuelo);

        // --- SECTOR 4: GRAN TEMPLO DE QUETZALCÓATL ---
        CrearPlataforma(mundoPadre.transform, "S4_Checkpoint3_Base", spriteObs, new Vector2(161f, 1.0f), new Vector2(7.5f, 1f), layerSuelo);
        CrearTrigger("Checkpoint_3", spHolo, new Vector3(159.5f, 2.3f, 0f), new Vector3(1.0f, 1.4f, 1f),
            ObjetoInteractivoN1.TipoObjeto.CheckpointTotem, 0);

        GameObject mov4 = CrearPlataforma(mundoPadre.transform, "S4_Movil_Horizontal2", spriteObs, new Vector2(171.5f, 1.0f), new Vector2(5.5f, 0.8f), layerSuelo);
        var pm4 = mov4.AddComponent<PlataformaMovilN1>(); pm4.desplazamiento = new Vector2(3.5f, 0f); pm4.velocidad = 2.1f;

        GameObject mov5 = CrearPlataforma(mundoPadre.transform, "S4_Movil_Vertical2", spriteObs, new Vector2(182.5f, 1.8f), new Vector2(5.5f, 0.8f), layerSuelo);
        var pm5 = mov5.AddComponent<PlataformaMovilN1>(); pm5.desplazamiento = new Vector2(0f, 2.2f); pm5.velocidad = 2.3f;

        CrearPlataforma(mundoPadre.transform, "S4_Terminal_Final", spriteObs, new Vector2(193f, 2.5f), new Vector2(8f, 1f), layerSuelo);
        CrearPlataforma(mundoPadre.transform, "S4_Altar_Portal", spriteObs, new Vector2(205f, 3.0f), new Vector2(11f, 1.2f), layerSuelo);

        // 6. Zona de Caída Segura (regresa al último Checkpoint sin penalizaciones)
        GameObject respawn = new GameObject("PuntoRespawnSeguro");
        respawn.transform.position = new Vector3(-4f, 0f, 0f);

        GameObject zonaCaida = new GameObject("ZonaCaidaSegura");
        zonaCaida.transform.position = new Vector3(105f, -7.5f, 0f);
        BoxCollider2D colCaida = zonaCaida.AddComponent<BoxCollider2D>();
        colCaida.isTrigger = true;
        colCaida.size = new Vector2(360f, 2f);
        ObjetoInteractivoN1 sCaida = zonaCaida.AddComponent<ObjetoInteractivoN1>();
        sCaida.tipo = ObjetoInteractivoN1.TipoObjeto.ZonaCaidaSegura;
        sCaida.puntoRespawnSeguro = respawn.transform;

        // Barreras invisibles al inicio y al final del escenario
        CrearLimiteInvisible("Limite_Inicio", new Vector2(-8.2f, 5f), new Vector2(1f, 25f), layerSuelo);
        CrearLimiteInvisible("Limite_Final", new Vector2(211.2f, 5f), new Vector2(1f, 25f), layerSuelo);

        // 7. Jugador Ciber-Jaguar
        GameObject jugador = new GameObject("CiberJaguar");
        jugador.tag = "Player";
        jugador.transform.position = new Vector3(-4f, 0f, 0f);
        SpriteRenderer srJug = jugador.AddComponent<SpriteRenderer>();
        srJug.sprite = CargarSprite("CiberJaguar.png", 64f);
        srJug.sortingOrder = 5;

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

        // 8. Terminales Holográficas + 20 Núcleos de Jade bien distribuidos + Portal Dorado
        CrearTrigger("Terminal_Quetzalcoatl_1", spHolo, new Vector3(15f, 2.0f, 0f), new Vector3(1.3f, 1.8f, 1f),
            ObjetoInteractivoN1.TipoObjeto.TerminalHolograma, 100);
        CrearTrigger("Terminal_Quetzalcoatl_2", spHolo, new Vector3(83.5f, 2.9f, 0f), new Vector3(1.3f, 1.8f, 1f),
            ObjetoInteractivoN1.TipoObjeto.TerminalHolograma, 100);
        CrearTrigger("Terminal_Quetzalcoatl_3", spHolo, new Vector3(150.5f, 3.4f, 0f), new Vector3(1.3f, 1.8f, 1f),
            ObjetoInteractivoN1.TipoObjeto.TerminalHolograma, 100);
        CrearTrigger("Terminal_Quetzalcoatl_4", spHolo, new Vector3(193f, 3.9f, 0f), new Vector3(1.3f, 1.8f, 1f),
            ObjetoInteractivoN1.TipoObjeto.TerminalHolograma, 100);

        Sprite spJade = CargarSprite("NucleoJade.png", 64f);
        Vector3[] posJade = {
            new Vector3(18.0f, 1.8f, 0f), new Vector3(31.5f, 3.0f, 0f), new Vector3(34.5f, 3.0f, 0f),
            new Vector3(51.5f, 5.4f, 0f), new Vector3(54.5f, 5.4f, 0f), new Vector3(62.5f, 4.8f, 0f),
            new Vector3(72.5f, 2.9f, 0f), new Vector3(80.5f, 2.7f, 0f), new Vector3(96.0f, 1.7f, 0f),
            new Vector3(111.5f, 0.4f, 0f), new Vector3(114.5f, 0.4f, 0f), new Vector3(127.5f, 4.8f, 0f),
            new Vector3(130.5f, 4.8f, 0f), new Vector3(139.5f, 4.2f, 0f), new Vector3(147.5f, 3.2f, 0f),
            new Vector3(163.0f, 2.2f, 0f), new Vector3(171.5f, 2.4f, 0f), new Vector3(182.5f, 4.6f, 0f),
            new Vector3(201.5f, 4.2f, 0f), new Vector3(204.0f, 4.2f, 0f)
        };
        for (int i = 0; i < posJade.Length; i++)
            CrearTrigger($"NucleoJade_{i + 1}", spJade, posJade[i], new Vector3(0.95f, 0.95f, 1f),
                ObjetoInteractivoN1.TipoObjeto.NucleoJade, 100);

        CrearTrigger("Portal_Obsidiana_Meta", CargarSprite("PortalDorado.png", 64f), new Vector3(208.5f, 4.9f, 0f),
            new Vector3(1.6f, 2.6f, 1f), ObjetoInteractivoN1.TipoObjeto.PortalMeta, 300);

        // 9. Managers + Canvas UI
        GameObject managers = new GameObject("GameManagers");
        Nivel1Manager nivelMgr = managers.AddComponent<Nivel1Manager>();
        TutorialMisionesN1 tutMgr = managers.AddComponent<TutorialMisionesN1>();
        tutMgr.nucleosRequeridos = posJade.Length;

        GameObject canvasObj = new GameObject("Canvas_UI");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        TextMeshProUGUI txtPuntaje = CrearTMP(canvasObj.transform, "TextoPuntaje", $"JADE: 0/{posJade.Length}  |  PTS: 0", 30,
            TextAlignmentOptions.Left, new Vector2(0, 1), new Vector2(0, 1), new Vector2(380, -55), new Vector2(700, 60), new Color(0f, 0.96f, 0.83f));

        GameObject barra = CrearPanel(canvasObj.transform, "BarraMision", new Color(0.04f, 0.07f, 0.14f, 0.9f),
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 70), new Vector2(1480, 85));
        TextMeshProUGUI txtMision = CrearTMP(barra.transform, "TextoMision",
            "MISIÓN 1/4: Usa [A / D] o [Flechas] para explorar los Canales de Neón (Doble salto con [ESPACIO x2]).", 27, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1420, 75), new Color(1f, 0.88f, 0.35f));

        Button btnPausa = CrearBoton(canvasObj.transform, "BtnPausa", "PAUSA [ESC]",
            new Vector2(1, 1), new Vector2(1, 1), new Vector2(-145, -55), new Vector2(220, 62), new Color(0.12f, 0.18f, 0.30f));
        UnityEventTools.AddPersistentListener(btnPausa.onClick, nivelMgr.Pausar);

        // Panel Pausa (Reanudar, Reiniciar, Opciones Volumen, Menú Principal)
        GameObject pPausa = CrearPanel(canvasObj.transform, "PanelPausa", new Color(0.02f, 0.04f, 0.09f, 0.94f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pPausa.transform, "TitP", "SISTEMA EN PAUSA", 54, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 210), new Vector2(800, 85), new Color(0f, 0.96f, 0.83f));
        Button bRean = CrearBoton(pPausa.transform, "BtnReanudar", "REANUDAR", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 85), new Vector2(360, 68), new Color(0f, 0.65f, 0.58f));
        UnityEventTools.AddPersistentListener(bRean.onClick, nivelMgr.Reanudar);
        Button bRein = CrearBoton(pPausa.transform, "BtnReiniciar", "REINICIAR NIVEL", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 5), new Vector2(360, 68), new Color(0.18f, 0.25f, 0.38f));
        UnityEventTools.AddPersistentListener(bRein.onClick, nivelMgr.ReiniciarNivel);
        Button bOpcP = CrearBoton(pPausa.transform, "BtnOpcionesPausa", "OPCIONES (VOLUMEN)", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -75), new Vector2(360, 68), new Color(0.12f, 0.45f, 0.7f));
        UnityEventTools.AddPersistentListener(bOpcP.onClick, nivelMgr.AbrirOpcionesPausa);
        Button bMenuP = CrearBoton(pPausa.transform, "BtnMenuPausa", "MENÚ PRINCIPAL", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -155), new Vector2(360, 68), new Color(0.45f, 0.15f, 0.2f));
        UnityEventTools.AddPersistentListener(bMenuP.onClick, nivelMgr.VolverAlMenu);
        pPausa.SetActive(false);

        // Subpanel Opciones en Pausa
        GameObject pOpcPausa = CrearPanel(canvasObj.transform, "PanelOpcionesPausa", new Color(0.02f, 0.04f, 0.09f, 0.96f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pOpcPausa.transform, "TitOpcP", "OPCIONES DE VOLUMEN", 48, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 220), new Vector2(900, 80), new Color(0f, 0.96f, 0.83f));
        CrearTMP(pOpcPausa.transform, "LblMusP", "MÚSICA:", 28, TextAlignmentOptions.Right, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-240, 80), new Vector2(360, 50), Color.white);
        Slider sMusP = CrearSlider(pOpcPausa.transform, "SliderMusicaPausa", new Vector2(180, 80), new Vector2(380, 32));
        UnityEventTools.AddPersistentListener(sMusP.onValueChanged, nivelMgr.CambiarVolumenMusica);
        CrearTMP(pOpcPausa.transform, "LblSfxP", "EFECTOS (SFX):", 28, TextAlignmentOptions.Right, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-240, 10), new Vector2(360, 50), Color.white);
        Slider sSfxP = CrearSlider(pOpcPausa.transform, "SliderEfectosPausa", new Vector2(180, 10), new Vector2(380, 32));
        UnityEventTools.AddPersistentListener(sSfxP.onValueChanged, nivelMgr.CambiarVolumenEfectos);
        Button bVolverOpcP = CrearBoton(pOpcPausa.transform, "BtnVolverOpcPausa", "VOLVER A PAUSA", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -130), new Vector2(380, 70), new Color(0f, 0.65f, 0.58f));
        UnityEventTools.AddPersistentListener(bVolverOpcP.onClick, nivelMgr.CerrarOpcionesPausa);
        pOpcPausa.SetActive(false);

        // Panel Fin Nivel
        GameObject pFin = CrearPanel(canvasObj.transform, "PanelFinNivel", new Color(0.02f, 0.06f, 0.10f, 0.95f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pFin.transform, "TitF", "NIVEL 1 COMPLETADO", 56, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 200), new Vector2(900, 85), new Color(1f, 0.84f, 0.15f));
        TextMeshProUGUI txtRes = CrearTMP(pFin.transform, "TextoResumenFin", "Puntaje: 2500", 34, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 50), new Vector2(1000, 160), Color.white);
        Button bSig = CrearBoton(pFin.transform, "BtnSiguienteNivel", "CONTINUAR AL NIVEL 2", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -90), new Vector2(420, 72), new Color(0f, 0.65f, 0.55f));
        UnityEventTools.AddPersistentListener(bSig.onClick, nivelMgr.IrANivel2);
        Button bMenuFin = CrearBoton(pFin.transform, "BtnMenuFin", "VOLVER AL MENÚ", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -180), new Vector2(380, 72), new Color(0.25f, 0.28f, 0.45f));
        UnityEventTools.AddPersistentListener(bMenuFin.onClick, nivelMgr.VolverAlMenu);
        pFin.SetActive(false);

        // Panel Game Over
        GameObject pGO = CrearPanel(canvasObj.transform, "PanelGameOver", new Color(0.10f, 0.02f, 0.04f, 0.95f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pGO.transform, "TitGO", "GAME OVER", 54, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 140), new Vector2(800, 85), new Color(1f, 0.3f, 0.35f));
        Button bReintGO = CrearBoton(pGO.transform, "BtnReintentar", "REINTENTAR", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(360, 72), new Color(0f, 0.65f, 0.58f));
        UnityEventTools.AddPersistentListener(bReintGO.onClick, nivelMgr.ReiniciarNivel);
        Button bMenuGO = CrearBoton(pGO.transform, "BtnMenuGO", "MENÚ PRINCIPAL", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -80), new Vector2(360, 72), new Color(0.25f, 0.28f, 0.45f));
        UnityEventTools.AddPersistentListener(bMenuGO.onClick, nivelMgr.VolverAlMenu);
        pGO.SetActive(false);

        tutMgr.textoMision = txtMision;
        tutMgr.textoPuntaje = txtPuntaje;
        nivelMgr.panelPausa = pPausa;
        nivelMgr.panelOpcionesPausa = pOpcPausa;
        nivelMgr.sliderMusicaPausa = sMusP;
        nivelMgr.sliderEfectosPausa = sSfxP;
        nivelMgr.panelFinNivel = pFin;
        nivelMgr.panelGameOver = pGO;
        nivelMgr.textoResumenFin = txtRes;

        EditorSceneManager.SaveScene(escena, "Assets/Scenes/Nivel1_Exploracion.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("¡Nivel 1 construido con Pausa + Opciones de Volumen + Menú Principal!");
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

    static void CrearParticulasAmbientales()
    {
        GameObject ambObj = new GameObject("Luciernagas_DatosNeon");
        ambObj.transform.position = new Vector3(105f, 2f, 2f);
        ParticleSystem ps = ambObj.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0f, 1f, 0.9f, 0.55f), new Color(1f, 0.85f, 0.2f, 0.55f));
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.24f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.9f);
        main.startLifetime = new ParticleSystem.MinMaxCurve(4f, 8f);
        main.maxParticles = 450;
        main.prewarm = true;

        var emission = ps.emission;
        emission.rateOverTime = 60f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(230f, 14f, 1f);

        ParticleSystemRenderer psr = ambObj.GetComponent<ParticleSystemRenderer>();
        psr.material = new Material(Shader.Find("Sprites/Default"));
        psr.sortingOrder = -2;
    }

    static Sprite CargarSprite(string nombre, float ppu)
    {
        string path = $"Assets/Sprites/{nombre}";
        TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null && (imp.textureType != TextureImporterType.Sprite || Mathf.Abs(imp.spritePixelsPerUnit - ppu) > 0.1f))
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spritePixelsPerUnit = ppu;
            imp.filterMode = FilterMode.Point;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static GameObject CrearPlataforma(Transform p, string n, Sprite sp, Vector2 pos, Vector2 esc, int layer)
    {
        GameObject go = new GameObject(n);
        go.transform.SetParent(p);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(esc.x, esc.y, 1f);
        go.layer = layer;
        go.AddComponent<SpriteRenderer>().sprite = sp;
        go.AddComponent<BoxCollider2D>();
        return go;
    }

    static GameObject CrearTrigger(string n, Sprite sp, Vector3 pos, Vector3 esc, ObjetoInteractivoN1.TipoObjeto tipo, int pts)
    {
        GameObject go = new GameObject(n);
        go.transform.position = pos;
        go.transform.localScale = esc;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sp;
        sr.sortingOrder = 2;
        go.AddComponent<BoxCollider2D>().isTrigger = true;
        ObjetoInteractivoN1 s = go.AddComponent<ObjetoInteractivoN1>();
        s.tipo = tipo;
        s.puntos = pts;
        return go;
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

    static int CrearLayerSiNoExiste(string nombre)
    {
        SerializedObject tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tm.FindProperty("layers");
        for (int i = 8; i < layers.arraySize; i++)
            if (layers.GetArrayElementAtIndex(i).stringValue == nombre) return i;
        for (int i = 8; i < layers.arraySize; i++)
            if (string.IsNullOrEmpty(layers.GetArrayElementAtIndex(i).stringValue))
            {
                layers.GetArrayElementAtIndex(i).stringValue = nombre;
                tm.ApplyModifiedProperties();
                return i;
            }
        return 0;
    }

    static void CrearLimiteInvisible(string nombre, Vector2 pos, Vector2 tam, int layer)
    {
        GameObject lim = new GameObject(nombre);
        lim.transform.position = pos;
        lim.layer = layer;
        BoxCollider2D col = lim.AddComponent<BoxCollider2D>();
        col.size = tam;
    }
}