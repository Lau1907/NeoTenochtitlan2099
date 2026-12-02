using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class Nivel3PuzzleManager : MonoBehaviour
{
    public static Nivel3PuzzleManager Instancia;

    public enum EstadoPuzzle { Jugando, Pausado, FinNivel }
    public EstadoPuzzle estadoActual = EstadoPuzzle.Jugando;

    [System.Serializable]
    public class PiezaCircuitoUI
    {
        public string idLogico;
        public string concepto;
        public string relacionCausaEfecto;
        public int slotIndex;
        public int rotacionActual;    // 0, 90, 180, 270
        public int rotacionRequerida; // 0, 90, 180, 270
        public bool energizada;
        public bool falloConexion;
        public Button boton;
        public Image panelFondo;
        public Image barraFlujo;
        public Image conectorEntrada;
        public Image conectorSalida;
        public Image puenteHaciaSiguiente;
        public TextMeshProUGUI textoConcepto;
        public TextMeshProUGUI textoAngulo;
        public RectTransform rotorVisual;
    }

    private struct NodoDefinicion
    {
        public string id;
        public string concepto;
        public string causaEfecto;
        public int rotInicial;
        public int rotRequerida;

        public NodoDefinicion(string id, string concepto, string causaEfecto, int rotInicial, int rotRequerida)
        {
            this.id = id;
            this.concepto = concepto;
            this.causaEfecto = causaEfecto;
            this.rotInicial = rotInicial;
            this.rotRequerida = rotRequerida;
        }
    }

    [Header("Escenario y HUD Puzzle")]
    public Transform tableroContenedor;
    public Image lineaFlujoGlobal;
    public TextMeshProUGUI textoEtapa;
    public TextMeshProUGUI textoRetoLogico;
    public TextMeshProUGUI textoDiagnosticoFlujo;
    public TextMeshProUGUI textoPistaActiva;
    public TextMeshProUGUI textoResumenFin;
    public Button botonModo;
    public TextMeshProUGUI textoModo;

    [Header("Paneles")]
    public GameObject panelPausa;
    public GameObject panelOpcionesPausa;
    public GameObject panelFinNivel;
    public Slider sliderMusicaPausa;
    public Slider sliderEfectosPausa;

    private int etapaActual = 0; // 0, 1, 2
    private int movimientos = 0;
    private int pistasUsadas = 0;
    private int puntaje = 0;
    private float tiempoInformativo = 0f;
    private bool modoIntercambio = false;
    private int indiceSeleccionado = -1;
    private int ultimoTramoEnergizado = -1;
    private bool transicionandoEtapa = false;

    private List<PiezaCircuitoUI> piezas = new List<PiezaCircuitoUI>();

    private readonly string[] titulosEtapa =
    {
        "CIRCUITO 1/3: FLUJO DE CAPTACIÓN SOLAR (PUNTO A → PUNTO B)",
        "CIRCUITO 2/3: CADENA DE CAUSA Y EFECTO TÉRMICO (PUNTO A → PUNTO B)",
        "CIRCUITO 3/3: SINCRONIZACIÓN DEL NÚCLEO DEL QUINTO SOL (PUNTO A → PUNTO B)"
    };

    private readonly string[] retosEtapa =
    {
        "Conecta el proceso de A a B: Captación Solar → Filtro de Jade → Regulador Obsidiana → Núcleo Salida B, alineando cada rotor a su ángulo objetivo.",
        "Enlaza causa y efecto de A a B: Sensor de Pico (causa) → Disipador Térmico (efecto) → Equilibrio de Fase → Compuerta a Núcleo B.",
        "Completa la matriz de 6 nodos (A → B) ordenando la secuencia lógica y girando cada rotor hasta encender todo el circuito."
    };

    private readonly string[][] pistasEtapa =
    {
        new string[]
        {
            "Pista 1: El primer eslabón desde Punto A es 'CAPTACIÓN SOLAR'; colócalo al inicio y gíralo hasta su ángulo objetivo.",
            "Pista 2: 'FILTRO DE JADE' precede a 'REGULADOR OBSIDIANA' antes de entregar energía en 'NÚCLEO SALIDA B'.",
            "Pista 3: El nodo en rojo marca el punto exacto donde se rompe el flujo; revisa su posición o ángulo."
        },
        new string[]
        {
            "Pista 1: Primero va la causa ('SENSOR DE PICO') y luego cómo responde el sistema ('DISIPADOR TÉRMICO').",
            "Pista 2: Usa [MODO: INTERCAMBIAR NODOS] con dos clics para cambiar fichas de lugar y [ROTAR CONECTOR] para girar su ángulo.",
            "Pista 3: 'EQUILIBRIO DE FASE' prepara la señal antes de 'COMPUERTA A NÚCLEO B'."
        },
        new string[]
        {
            "Pista 1: Empieza asegurando 'PUERTO FUENTE A' y 'VALIDADOR CAUSA-EFECTO' en los primeros puestos.",
            "Pista 2: 'NODO CÓDICE', 'MODULADOR QUINTO SOL' y 'AMPLIFICADOR SOLAR' enlazan hacia 'RECEPTOR PUNTO B'.",
            "Pista 3: No hay límite de tiempo; analiza cada conexión con calma."
        }
    };

    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        estadoActual = EstadoPuzzle.Jugando;
        if (panelPausa) panelPausa.SetActive(false);
        if (panelOpcionesPausa) panelOpcionesPausa.SetActive(false);
        if (panelFinNivel) panelFinNivel.SetActive(false);

        CargarEtapa(0);
    }

    void Update()
    {
        if (estadoActual == EstadoPuzzle.Jugando && !transicionandoEtapa)
            tiempoInformativo += Time.deltaTime;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (estadoActual == EstadoPuzzle.Jugando) Pausar();
            else if (estadoActual == EstadoPuzzle.Pausado) Reanudar();
        }

        AnimarRotoresYFlujo();
    }

    void AnimarRotoresYFlujo()
    {
        if (piezas.Count == 0) return;

        float pulso = 0.78f + 0.22f * Mathf.Sin(Time.unscaledTime * 5.5f);

        for (int i = 0; i < piezas.Count; i++)
        {
            PiezaCircuitoUI p = piezas[i];

            if (p.rotorVisual != null)
            {
                float anguloActualZ = p.rotorVisual.localEulerAngles.z;
                float objetivoZ = -p.rotacionActual;
                float nuevoZ = Mathf.MoveTowardsAngle(anguloActualZ, objetivoZ, Time.unscaledDeltaTime * 540f);
                p.rotorVisual.localRotation = Quaternion.Euler(0f, 0f, nuevoZ);
            }

            if (p.energizada)
            {
                if (p.barraFlujo != null)
                    p.barraFlujo.color = new Color(0.08f * pulso, 0.98f * pulso, 0.86f * pulso, 1f);
                if (p.puenteHaciaSiguiente != null)
                    p.puenteHaciaSiguiente.color = new Color(0.12f * pulso, 1f * pulso, 0.88f * pulso, 0.95f);
            }
            else if (p.puenteHaciaSiguiente != null)
            {
                p.puenteHaciaSiguiente.color = p.falloConexion
                    ? new Color(0.95f, 0.25f, 0.3f, 0.55f)
                    : new Color(0.22f, 0.32f, 0.48f, 0.45f);
            }
        }

        if (lineaFlujoGlobal != null)
        {
            float proporcion = ultimoTramoEnergizado >= 0
                ? (float)(ultimoTramoEnergizado + 1) / piezas.Count
                : 0.04f;
            bool completo = (ultimoTramoEnergizado + 1) == piezas.Count;
            lineaFlujoGlobal.color = completo
                ? new Color(1f, 0.85f, 0.2f * pulso, 0.98f)
                : new Color(0.1f, 0.92f * pulso, 0.86f, 0.9f);
            lineaFlujoGlobal.fillAmount = Mathf.Lerp(lineaFlujoGlobal.fillAmount, proporcion, Time.unscaledDeltaTime * 9f);
        }
    }

    public void CargarEtapa(int indiceEtapa)
    {
        etapaActual = Mathf.Clamp(indiceEtapa, 0, 2);
        indiceSeleccionado = -1;
        modoIntercambio = false;
        transicionandoEtapa = false;
        ActualizarTextoModo();

        if (textoEtapa != null) textoEtapa.text = titulosEtapa[etapaActual];
        if (textoRetoLogico != null) textoRetoLogico.text = retosEtapa[etapaActual];
        if (textoPistaActiva != null)
            textoPistaActiva.text = "Guía: Clic rota conector | Modo Intercambio mueve nodos | [PEDIR PISTA] orienta sin penalizar.";

        ConstruirNodosEtapa(etapaActual);
        EvaluarCircuito(false);
    }

    void ConstruirNodosEtapa(int etapa)
    {
        if (tableroContenedor == null) return;

        for (int i = tableroContenedor.childCount - 1; i >= 0; i--)
            Destroy(tableroContenedor.GetChild(i).gameObject);

        piezas.Clear();
        indiceSeleccionado = -1;
        ultimoTramoEnergizado = -1;

        NodoDefinicion[] nodos;
        if (etapa == 0)
        {
            nodos = new NodoDefinicion[]
            {
                new NodoDefinicion("N2", "FILTRO DE JADE", "Purifica flujo solar", 0, 90),
                new NodoDefinicion("N4", "NÚCLEO SALIDA B", "Entrega energía estable", 90, 180),
                new NodoDefinicion("N1", "CAPTACIÓN SOLAR", "Recibe haz desde A", 270, 90),
                new NodoDefinicion("N3", "REGULADOR OBSIDIANA", "Estabiliza tensión", 180, 270)
            };
        }
        else if (etapa == 1)
        {
            nodos = new NodoDefinicion[]
            {
                new NodoDefinicion("N3", "EQUILIBRIO DE FASE", "Alinea onda del circuito", 0, 90),
                new NodoDefinicion("N1", "SENSOR DE PICO", "Causa: detecta subida", 180, 0),
                new NodoDefinicion("N4", "COMPUERTA A NÚCLEO B", "Efecto: alimenta destino", 270, 180),
                new NodoDefinicion("N2", "DISIPADOR TÉRMICO", "Efecto: absorbe exceso", 90, 270)
            };
        }
        else
        {
            nodos = new NodoDefinicion[]
            {
                new NodoDefinicion("N4", "MODULADOR QUINTO SOL", "Ajusta frecuencia central", 90, 180),
                new NodoDefinicion("N1", "PUERTO FUENTE A", "Inicia flujo de red", 270, 90),
                new NodoDefinicion("N3", "NODO CÓDICE", "Traduce señal lógica", 0, 270),
                new NodoDefinicion("N2", "VALIDADOR CAUSA-EFECTO", "Confirma secuencia", 180, 0),
                new NodoDefinicion("N5", "AMPLIFICADOR SOLAR", "Refuerza señal", 0, 90),
                new NodoDefinicion("N6", "RECEPTOR PUNTO B", "Cierra circuito completo", 90, 270)
            };
        }

        int cols = nodos.Length <= 4 ? 2 : 3;
        int filas = Mathf.CeilToInt((float)nodos.Length / cols);
        float cellW = cols == 2 ? 360f : 315f;
        float cellH = 165f;
        float gapX = 36f;
        float gapY = 30f;

        for (int i = 0; i < nodos.Length; i++)
        {
            int r = i / cols;
            int c = i % cols;
            float posX = (c - (cols - 1) / 2f) * (cellW + gapX);
            float posY = ((filas - 1) / 2f - r) * (cellH + gapY);

            // Puente visual hacia el siguiente nodo en el grid
            Image puente = null;
            if (i < nodos.Length - 1)
            {
                int nextR = (i + 1) / cols;
                int nextC = (i + 1) % cols;
                float nextX = (nextC - (cols - 1) / 2f) * (cellW + gapX);
                float nextY = ((filas - 1) / 2f - nextR) * (cellH + gapY);
                float midX = (posX + nextX) * 0.5f;
                float midY = (posY + nextY) * 0.5f;
                bool horizontal = Mathf.Abs(nextY - posY) < 1f;
                Vector2 tamPuente = horizontal ? new Vector2(gapX + 8f, 8f) : new Vector2(8f, gapY + 8f);
                puente = CrearBarra(tableroContenedor, $"Puente_{i}_{i + 1}", new Vector2(midX, midY), tamPuente, new Color(0.22f, 0.32f, 0.48f, 0.45f));
            }

            GameObject tarjeta = new GameObject($"Nodo_{nodos[i].id}");
            tarjeta.transform.SetParent(tableroContenedor, false);

            Image fondo = tarjeta.AddComponent<Image>();
            fondo.color = new Color(0.08f, 0.14f, 0.26f, 0.92f);

            Button btn = tarjeta.AddComponent<Button>();

            RectTransform rt = tarjeta.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(posX, posY);
            rt.sizeDelta = new Vector2(cellW, cellH);

            Image connIn = CrearBarra(tarjeta.transform, "ConectorEntrada", new Vector2(-cellW * 0.5f + 8f, 0f), new Vector2(14f, 42f), new Color(0.35f, 0.45f, 0.6f));
            Image connOut = CrearBarra(tarjeta.transform, "ConectorSalida", new Vector2(cellW * 0.5f - 8f, 0f), new Vector2(14f, 42f), new Color(0.35f, 0.45f, 0.6f));
            Image barra = CrearBarra(tarjeta.transform, "BarraFlujo", new Vector2(0f, -cellH * 0.5f + 10f), new Vector2(cellW - 36f, 11f), new Color(0.18f, 0.24f, 0.36f));

            GameObject rotorObj = new GameObject("RotorConector");
            rotorObj.transform.SetParent(tarjeta.transform, false);
            RectTransform rtRotor = rotorObj.AddComponent<RectTransform>();
            rtRotor.anchoredPosition = new Vector2(0f, -24f);
            rtRotor.sizeDelta = new Vector2(145f, 16f);
            rtRotor.localRotation = Quaternion.Euler(0f, 0f, -nodos[i].rotInicial);
            Image imgRotor = rotorObj.AddComponent<Image>();
            imgRotor.color = new Color(0.2f, 0.88f, 0.96f, 0.9f);

            TextMeshProUGUI txtConcepto = CrearTexto(tarjeta.transform, "Concepto", nodos[i].concepto, 21, new Vector2(0f, 35f), new Vector2(cellW - 44f, 40f), Color.white);
            TextMeshProUGUI txtCausa = CrearTexto(tarjeta.transform, "CausaEfecto", nodos[i].causaEfecto, 16, new Vector2(0f, 5f), new Vector2(cellW - 44f, 30f), new Color(0.75f, 0.86f, 0.98f));
            TextMeshProUGUI txtAng = CrearTexto(tarjeta.transform, "Angulo", $"ROTOR: {nodos[i].rotInicial}° → META {nodos[i].rotRequerida}°", 15, new Vector2(0f, -52f), new Vector2(cellW - 40f, 26f), new Color(0.6f, 0.95f, 0.9f));

            PiezaCircuitoUI pieza = new PiezaCircuitoUI
            {
                idLogico = nodos[i].id,
                concepto = nodos[i].concepto,
                relacionCausaEfecto = nodos[i].causaEfecto,
                slotIndex = i,
                rotacionActual = nodos[i].rotInicial,
                rotacionRequerida = nodos[i].rotRequerida,
                boton = btn,
                panelFondo = fondo,
                barraFlujo = barra,
                conectorEntrada = connIn,
                conectorSalida = connOut,
                puenteHaciaSiguiente = puente,
                textoConcepto = txtConcepto,
                textoAngulo = txtAng,
                rotorVisual = rtRotor
            };

            int idxCapturado = i;
            btn.onClick.AddListener(() => AlClicNodo(idxCapturado));
            piezas.Add(pieza);
        }
    }

    Image CrearBarra(Transform parent, string nombre, Vector2 pos, Vector2 size, Color color)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = color;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return img;
    }

    TextMeshProUGUI CrearTexto(Transform parent, string nombre, string contenido, float tamano, Vector2 pos, Vector2 size, Color color)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = contenido;
        tmp.fontSize = tamano;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = color;
        tmp.fontStyle = FontStyles.Bold;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return tmp;
    }

    public void AlternarModo()
    {
        if (transicionandoEtapa) return;
        modoIntercambio = !modoIntercambio;
        indiceSeleccionado = -1;
        ActualizarTextoModo();
        if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlaySalto();
    }

    void ActualizarTextoModo()
    {
        if (textoModo != null)
            textoModo.text = modoIntercambio ? "MODO: INTERCAMBIAR NODOS" : "MODO: ROTAR CONECTOR (+90°)";
    }

    public void AlClicNodo(int index)
    {
        if (estadoActual != EstadoPuzzle.Jugando || transicionandoEtapa || index < 0 || index >= piezas.Count) return;

        if (modoIntercambio)
        {
            if (indiceSeleccionado == -1)
            {
                indiceSeleccionado = index;
                if (piezas[index].panelFondo != null)
                    piezas[index].panelFondo.color = new Color(0.15f, 0.45f, 0.82f, 0.96f);
                if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlaySalto();
            }
            else if (indiceSeleccionado == index)
            {
                indiceSeleccionado = -1;
                EvaluarCircuito(false);
            }
            else
            {
                IntercambiarNodos(indiceSeleccionado, index);
                indiceSeleccionado = -1;
                movimientos++;
                EvaluarCircuito(true);
            }
        }
        else
        {
            PiezaCircuitoUI p = piezas[index];
            p.rotacionActual = (p.rotacionActual + 90) % 360;
            if (p.textoAngulo != null)
                p.textoAngulo.text = $"ROTOR: {p.rotacionActual}° → META {p.rotacionRequerida}°";

            movimientos++;
            EvaluarCircuito(true);
        }
    }

    void IntercambiarNodos(int a, int b)
    {
        PiezaCircuitoUI pa = piezas[a];
        PiezaCircuitoUI pb = piezas[b];

        string tmpId = pa.idLogico;
        string tmpConc = pa.concepto;
        string tmpCausa = pa.relacionCausaEfecto;
        int tmpRot = pa.rotacionActual;
        int tmpReq = pa.rotacionRequerida;

        pa.idLogico = pb.idLogico;
        pa.concepto = pb.concepto;
        pa.relacionCausaEfecto = pb.relacionCausaEfecto;
        pa.rotacionActual = pb.rotacionActual;
        pa.rotacionRequerida = pb.rotacionRequerida;

        pb.idLogico = tmpId;
        pb.concepto = tmpConc;
        pb.relacionCausaEfecto = tmpCausa;
        pb.rotacionActual = tmpRot;
        pb.rotacionRequerida = tmpReq;

        SincronizarVisualPieza(pa);
        SincronizarVisualPieza(pb);
    }

    void SincronizarVisualPieza(PiezaCircuitoUI p)
    {
        if (p.textoConcepto != null) p.textoConcepto.text = p.concepto;
        if (p.rotorVisual != null) p.rotorVisual.localRotation = Quaternion.Euler(0f, 0f, -p.rotacionActual);
        if (p.textoAngulo != null) p.textoAngulo.text = $"ROTOR: {p.rotacionActual}° → META {p.rotacionRequerida}°";
    }

    public void PedirPista()
    {
        if (estadoActual != EstadoPuzzle.Jugando || transicionandoEtapa) return;
        string[] banco = pistasEtapa[etapaActual];
        string pista = banco[pistasUsadas % banco.Length];
        pistasUsadas++;
        if (textoPistaActiva != null)
            textoPistaActiva.text = $"PISTA {pistasUsadas}: {pista}";
        if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlaySalto();
    }

    public void EvaluarCircuito(bool reproducirSonido)
    {
        if (piezas.Count == 0) return;

        int nodosEnergizados = 0;
        bool flujoIntacto = true;
        int indiceCorte = -1;

        for (int i = 0; i < piezas.Count; i++)
        {
            PiezaCircuitoUI p = piezas[i];
            string esperadoId = $"N{i + 1}";
            bool eslabonValido = p.idLogico == esperadoId && p.rotacionActual == p.rotacionRequerida;

            if (flujoIntacto && eslabonValido)
            {
                nodosEnergizados++;
                p.energizada = true;
                p.falloConexion = false;
                if (p.panelFondo != null) p.panelFondo.color = new Color(0.04f, 0.36f, 0.40f, 0.95f);
                if (p.barraFlujo != null) p.barraFlujo.color = new Color(0.08f, 0.98f, 0.86f, 1f);
                if (p.conectorEntrada != null) p.conectorEntrada.color = new Color(0.1f, 1f, 0.85f);
                if (p.conectorSalida != null) p.conectorSalida.color = new Color(1f, 0.85f, 0.2f);
                if (p.textoConcepto != null) p.textoConcepto.color = new Color(1f, 0.92f, 0.35f);
                if (p.textoAngulo != null) p.textoAngulo.color = new Color(0.55f, 1f, 0.82f);
            }
            else
            {
                if (flujoIntacto)
                {
                    flujoIntacto = false;
                    indiceCorte = i;
                }
                p.energizada = false;
                p.falloConexion = (i == indiceCorte);
                if (p.panelFondo != null)
                    p.panelFondo.color = p.falloConexion
                        ? new Color(0.48f, 0.12f, 0.16f, 0.95f)
                        : new Color(0.08f, 0.14f, 0.26f, 0.90f);
                if (p.barraFlujo != null)
                    p.barraFlujo.color = p.falloConexion
                        ? new Color(0.95f, 0.25f, 0.3f, 0.95f)
                        : new Color(0.18f, 0.24f, 0.36f, 0.75f);
                if (p.conectorEntrada != null) p.conectorEntrada.color = new Color(0.35f, 0.45f, 0.6f);
                if (p.conectorSalida != null) p.conectorSalida.color = new Color(0.35f, 0.45f, 0.6f);
                if (p.textoConcepto != null) p.textoConcepto.color = p.falloConexion ? new Color(1f, 0.75f, 0.75f) : Color.white;
                if (p.textoAngulo != null) p.textoAngulo.color = p.falloConexion ? new Color(1f, 0.68f, 0.68f) : new Color(0.65f, 0.85f, 0.95f);
            }
        }

        ultimoTramoEnergizado = nodosEnergizados - 1;

        if (textoDiagnosticoFlujo != null)
        {
            if (nodosEnergizados == piezas.Count)
            {
                textoDiagnosticoFlujo.text = $"FLUJO COMPLETO (A → B): {nodosEnergizados}/{piezas.Count} NODOS ENERGIZADOS  |  MOVIMIENTOS: {movimientos}";
            }
            else if (indiceCorte >= 0)
            {
                textoDiagnosticoFlujo.text = $"CORTE DE ENERGÍA EN [{piezas[indiceCorte].concepto}] ({nodosEnergizados}/{piezas.Count} A → B)  |  MOVIMIENTOS: {movimientos}";
            }
        }

        if (nodosEnergizados == piezas.Count && !transicionandoEtapa)
        {
            puntaje += 500;
            if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlayPunto();

            if (etapaActual < 2)
            {
                transicionandoEtapa = true;
                StartCoroutine(AvanzarSiguienteCircuito());
            }
            else
            {
                FinalizarPuzzle();
            }
        }
        else if (reproducirSonido && nodosEnergizados == 0 && AudioSintetizador.Instancia != null)
        {
            AudioSintetizador.Instancia.PlayError();
        }
    }

    IEnumerator AvanzarSiguienteCircuito()
    {
        if (textoDiagnosticoFlujo != null)
            textoDiagnosticoFlujo.text = $"¡CIRCUITO {etapaActual + 1} ENERGIZADO DE A A B! Cargando siguiente secuencia...";
        yield return new WaitForSecondsRealtime(1.1f);
        CargarEtapa(etapaActual + 1);
    }

    void FinalizarPuzzle()
    {
        estadoActual = EstadoPuzzle.FinNivel;
        Time.timeScale = 0f;

        int bonificacion = Mathf.Max(200, 1500 - (movimientos * 15) - (pistasUsadas * 100));
        puntaje += bonificacion;

        PlayerPrefs.SetInt("Nivel3_Completado", 1);
        PlayerPrefs.SetInt("NivelDesbloqueado", 3);
        if (puntaje > PlayerPrefs.GetInt("PuntajeMaximo", 0))
            PlayerPrefs.SetInt("PuntajeMaximo", puntaje);
        PlayerPrefs.Save();

        if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlayVictoria();

        if (textoResumenFin != null)
        {
            textoResumenFin.text =
                $"¡CIRCUITO DEL QUINTO SOL COMPLETADO (A → B)!\n\n" +
                $"Secuencias Resueltas: 3 / 3\n" +
                $"Movimientos: {movimientos}  |  Pistas usadas: {pistasUsadas}\n" +
                $"Puntaje Total: {puntaje} pts\n" +
                $"Tiempo (dato informativo): {tiempoInformativo:F1} s";
        }
        if (panelFinNivel) panelFinNivel.SetActive(true);
    }

    public void Pausar()
    {
        estadoActual = EstadoPuzzle.Pausado;
        Time.timeScale = 0f;
        if (panelPausa) panelPausa.SetActive(true);
    }

    public void Reanudar()
    {
        estadoActual = EstadoPuzzle.Jugando;
        Time.timeScale = 1f;
        if (panelPausa) panelPausa.SetActive(false);
        if (panelOpcionesPausa) panelOpcionesPausa.SetActive(false);
    }

    public void AbrirOpcionesPausa()
    {
        if (panelPausa) panelPausa.SetActive(false);
        if (panelOpcionesPausa)
        {
            panelOpcionesPausa.SetActive(true);
            if (sliderMusicaPausa) sliderMusicaPausa.value = PlayerPrefs.GetFloat("VolumenMusica", 0.35f);
            if (sliderEfectosPausa) sliderEfectosPausa.value = PlayerPrefs.GetFloat("VolumenEfectos", 0.75f);
        }
    }

    public void CerrarOpcionesPausa()
    {
        if (panelOpcionesPausa) panelOpcionesPausa.SetActive(false);
        if (panelPausa) panelPausa.SetActive(true);
    }

    public void CambiarVolumenMusica(float v)
    {
        if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.SetVolumenMusica(v);
    }

    public void CambiarVolumenEfectos(float v)
    {
        if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.SetVolumenEfectos(v);
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
    }
}