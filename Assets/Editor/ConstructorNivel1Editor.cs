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

        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        int layerSuelo = CrearLayerSiNoExiste("Suelo");
        LayerMask maskSuelo = 1 << layerSuelo;

        // Cámara
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5.6f;
        cam.backgroundColor = new Color(0.03f, 0.04f, 0.09f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        camObj.AddComponent<AudioListener>();

        // EventSystem
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        System.Type inputSys = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (inputSys != null) es.AddComponent(inputSys);
        else es.AddComponent<StandaloneInputModule>();

        // Fondo
        GameObject fondoPadre = new GameObject("Fondo_NeoTenochtitlan");
        Sprite spriteBg = CargarSprite("FondoNeoTenochtitlan.png");
        for (int i = -1; i <= 3; i++)
        {
            GameObject bg = new GameObject($"Fondo_{i}");
            bg.transform.SetParent(fondoPadre.transform);
            bg.transform.position = new Vector3(i * 15f, 1.2f, 5f);
            bg.transform.localScale = new Vector3(1.0f, 1.35f, 1f);
            SpriteRenderer sr = bg.AddComponent<SpriteRenderer>();
            sr.sprite = spriteBg;
            sr.sortingOrder = -10;
        }

        // Plataformas de Obsidiana
        GameObject mundoPadre = new GameObject("Plataformas_Obsidiana");
        Sprite spriteObs = CargarSprite("PlataformaObsidiana.png");
        CrearPlataforma(mundoPadre.transform, "Piso_Inicio", spriteObs, new Vector2(-2f, -2f), new Vector2(12f, 1.2f), layerSuelo);
        CrearPlataforma(mundoPadre.transform, "Escalon_1", spriteObs, new Vector2(6.5f, -0.5f), new Vector2(4.5f, 0.8f), layerSuelo);
        CrearPlataforma(mundoPadre.transform, "Plataforma_Terminal", spriteObs, new Vector2(13.5f, 0.8f), new Vector2(7f, 1f), layerSuelo);
        CrearPlataforma(mundoPadre.transform, "Escalon_Alto", spriteObs, new Vector2(21f, 2.3f), new Vector2(4.5f, 0.8f), layerSuelo);
        CrearPlataforma(mundoPadre.transform, "Puente_Jade", spriteObs, new Vector2(28.5f, 1.2f), new Vector2(7f, 0.9f), layerSuelo);
        CrearPlataforma(mundoPadre.transform, "Plataforma_Portal", spriteObs, new Vector2(37.5f, 2.0f), new Vector2(8f, 1.2f), layerSuelo);

        // Respawn sin penalización
        GameObject respawn = new GameObject("PuntoRespawnSeguro");
        respawn.transform.position = new Vector3(-4f, 0f, 0f);

        GameObject zonaCaida = new GameObject("ZonaCaidaSegura");
        zonaCaida.transform.position = new Vector3(18f, -7f, 0f);
        BoxCollider2D colCaida = zonaCaida.AddComponent<BoxCollider2D>();
        colCaida.isTrigger = true;
        colCaida.size = new Vector2(90f, 2f);
        ObjetoInteractivoN1 sCaida = zonaCaida.AddComponent<ObjetoInteractivoN1>();
        sCaida.tipo = ObjetoInteractivoN1.TipoObjeto.ZonaCaidaSegura;
        sCaida.puntoRespawnSeguro = respawn.transform;

        // Jugador Ciber-Jaguar
        GameObject jugador = new GameObject("CiberJaguar");
        jugador.tag = "Player";
        jugador.transform.position = new Vector3(-4f, 0f, 0f);
        SpriteRenderer srJug = jugador.AddComponent<SpriteRenderer>();
        srJug.sprite = CargarSprite("CiberJaguar.png");
        srJug.sortingOrder = 5;
        jugador.transform.localScale = new Vector3(1.1f, 1.25f, 1f);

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

        camObj.transform.SetParent(jugador.transform);
        camObj.transform.localPosition = new Vector3(2.5f, 1.2f, -10f);

        // Terminal Holográfica + 5 Núcleos de Jade + Portal
        CrearTrigger("Terminal_Quetzalcoatl", CargarSprite("TerminalHolograma.png"), new Vector3(13.5f, 2.3f, 0f),
            new Vector3(1.3f, 1.8f, 1f), ObjetoInteractivoN1.TipoObjeto.TerminalHolograma, 100);

        Sprite spJade = CargarSprite("NucleoJade.png");
        Vector3[] posJade = {
            new Vector3(2.5f, -0.6f, 0f), new Vector3(6.5f, 0.8f, 0f),
            new Vector3(21.0f, 3.6f, 0f), new Vector3(27.0f, 2.5f, 0f), new Vector3(30.5f, 2.5f, 0f)
        };
        for (int i = 0; i < posJade.Length; i++)
            CrearTrigger($"NucleoJade_{i + 1}", spJade, posJade[i], new Vector3(0.85f, 0.85f, 1f),
                ObjetoInteractivoN1.TipoObjeto.NucleoJade, 100);

        CrearTrigger("Portal_Obsidiana_Meta", CargarSprite("PortalDorado.png"), new Vector3(39.5f, 3.9f, 0f),
            new Vector3(1.6f, 2.6f, 1f), ObjetoInteractivoN1.TipoObjeto.PortalMeta, 200);

        // Managers + Canvas UI
        GameObject managers = new GameObject("GameManagers");
        Nivel1Manager nivelMgr = managers.AddComponent<Nivel1Manager>();
        TutorialMisionesN1 tutMgr = managers.AddComponent<TutorialMisionesN1>();
        tutMgr.nucleosRequeridos = 5;

        GameObject canvasObj = new GameObject("Canvas_UI");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        TextMeshProUGUI txtPuntaje = CrearTMP(canvasObj.transform, "TextoPuntaje", "NIVEL 1  |  JADE: 0/5  |  PTS: 0", 30,
            TextAlignmentOptions.Left, new Vector2(0, 1), new Vector2(0, 1), new Vector2(380, -55), new Vector2(700, 60), new Color(0f, 0.96f, 0.83f));

        GameObject barra = CrearPanel(canvasObj.transform, "BarraMision", new Color(0.04f, 0.07f, 0.14f, 0.9f),
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 70), new Vector2(1420, 85));
        TextMeshProUGUI txtMision = CrearTMP(barra.transform, "TextoMision",
            "MISIÓN 1/4: Usa [A / D] o [Flechas] para explorar los Canales de Neón.", 28, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1360, 75), new Color(1f, 0.88f, 0.35f));

        Button btnPausa = CrearBoton(canvasObj.transform, "BtnPausa", "PAUSA [ESC]",
            new Vector2(1, 1), new Vector2(1, 1), new Vector2(-145, -55), new Vector2(220, 62), new Color(0.12f, 0.18f, 0.30f));
        UnityEventTools.AddPersistentListener(btnPausa.onClick, nivelMgr.Pausar);

        // Panel Pausa
        GameObject pPausa = CrearPanel(canvasObj.transform, "PanelPausa", new Color(0.02f, 0.04f, 0.09f, 0.94f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pPausa.transform, "TitP", "SISTEMA EN PAUSA", 54, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 180), new Vector2(800, 85), new Color(0f, 0.96f, 0.83f));
        Button bRean = CrearBoton(pPausa.transform, "BtnReanudar", "REANUDAR", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 40), new Vector2(360, 70), new Color(0f, 0.65f, 0.58f));
        UnityEventTools.AddPersistentListener(bRean.onClick, nivelMgr.Reanudar);
        Button bRein = CrearBoton(pPausa.transform, "BtnReiniciar", "REINICIAR NIVEL", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -50), new Vector2(360, 70), new Color(0.18f, 0.25f, 0.38f));
        UnityEventTools.AddPersistentListener(bRein.onClick, nivelMgr.ReiniciarNivel);
        pPausa.SetActive(false);

        // Panel Fin Nivel
        GameObject pFin = CrearPanel(canvasObj.transform, "PanelFinNivel", new Color(0.02f, 0.06f, 0.10f, 0.95f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pFin.transform, "TitF", "NIVEL 1 COMPLETADO", 56, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 200), new Vector2(900, 85), new Color(1f, 0.84f, 0.15f));
        TextMeshProUGUI txtRes = CrearTMP(pFin.transform, "TextoResumenFin", "Puntaje: 600", 34, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 50), new Vector2(1000, 160), Color.white);
        Button bRep = CrearBoton(pFin.transform, "BtnRepetir", "JUGAR DE NUEVO", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -100), new Vector2(380, 72), new Color(0f, 0.68f, 0.55f));
        UnityEventTools.AddPersistentListener(bRep.onClick, nivelMgr.ReiniciarNivel);
        pFin.SetActive(false);

        // Panel Game Over
        GameObject pGO = CrearPanel(canvasObj.transform, "PanelGameOver", new Color(0.10f, 0.02f, 0.04f, 0.95f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        CrearTMP(pGO.transform, "TitGO", "GAME OVER", 54, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 140), new Vector2(800, 85), new Color(1f, 0.3f, 0.35f));
        Button bReintGO = CrearBoton(pGO.transform, "BtnReintentar", "REINTENTAR", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(360, 72), new Color(0f, 0.65f, 0.58f));
        UnityEventTools.AddPersistentListener(bReintGO.onClick, nivelMgr.ReiniciarNivel);
        pGO.SetActive(false);

        tutMgr.textoMision = txtMision;
        tutMgr.textoPuntaje = txtPuntaje;
        nivelMgr.panelPausa = pPausa;
        nivelMgr.panelFinNivel = pFin;
        nivelMgr.panelGameOver = pGO;
        nivelMgr.textoResumenFin = txtRes;

        EditorSceneManager.SaveScene(escena, "Assets/Scenes/Nivel1_Exploracion.unity");
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[] { new EditorBuildSettingsScene("Assets/Scenes/Nivel1_Exploracion.unity", true) };
        AssetDatabase.SaveAssets();
        Debug.Log("¡Escena Nivel 1 lista para el Avance 1!");
    }

    static Sprite CargarSprite(string nombre)
    {
        string path = $"Assets/Sprites/{nombre}";
        TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null && imp.textureType != TextureImporterType.Sprite)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spritePixelsPerUnit = 64f;
            imp.filterMode = FilterMode.Point;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void CrearPlataforma(Transform p, string n, Sprite sp, Vector2 pos, Vector2 esc, int layer)
    {
        GameObject go = new GameObject(n);
        go.transform.SetParent(p);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(esc.x, esc.y, 1f);
        go.layer = layer;
        go.AddComponent<SpriteRenderer>().sprite = sp;
        go.AddComponent<BoxCollider2D>();
    }

    static void CrearTrigger(string n, Sprite sp, Vector3 pos, Vector3 esc, ObjetoInteractivoN1.TipoObjeto tipo, int pts)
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
}