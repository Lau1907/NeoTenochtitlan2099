using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ObjetoInteractivoN1 : MonoBehaviour
{
    public enum TipoObjeto
    {
        NucleoJade,
        TerminalHolograma,
        PortalMeta,
        ZonaCaidaSegura,
        InterruptorPuente,
        ImpulsorViento,
        CheckpointTotem
    }
    public TipoObjeto tipo;

    [Header("Configuración")]
    public int puntos = 100;
    public Transform puntoRespawnSeguro;
    public GameObject objetoVinculado;
    public float fuerzaImpulso = 21f;

    public static Vector3 ultimoCheckpointPos;
    public static bool tieneCheckpoint = false;

    private bool jugadorCerca = false;
    private bool activado = false;
    private Vector3 posInicial;
    private SpriteRenderer sr;
    private GameObject indicadorTexto;
    private Transform anilloPortal;
    private float cooldownAvisoPortal = 0f;

    void OnEnable()
    {
        ControlesMovilAuto.OnAccionPulsada += ManejarAccionMovil;
    }

    void OnDisable()
    {
        ControlesMovilAuto.OnAccionPulsada -= ManejarAccionMovil;
    }

    void ManejarAccionMovil()
    {
        if (activado || !jugadorCerca) return;
        if (tipo != TipoObjeto.TerminalHolograma && tipo != TipoObjeto.InterruptorPuente) return;

        ControlesMovilAuto.ConsumirAccion();
        EjecutarInteraccion();
    }

    void EjecutarInteraccion()
    {
        activado = true;
        jugadorCerca = false;
        if (indicadorTexto != null) indicadorTexto.SetActive(false);
        if (sr != null) sr.color = new Color(0.2f, 1f, 0.5f, 1f);

        GenerarExplosionParticulas(transform.position, new Color(0f, 1f, 0.9f), 25);
        if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlayPunto();

        if (tipo == TipoObjeto.TerminalHolograma && TutorialMisionesN1.Instancia != null)
            TutorialMisionesN1.Instancia.RegistrarInteraccionTerminal();

        if (tipo == TipoObjeto.InterruptorPuente && objetoVinculado != null)
        {
            objetoVinculado.SetActive(true);
            GenerarExplosionParticulas(objetoVinculado.transform.position, new Color(0f, 1f, 0.9f), 30);
            if (TutorialMisionesN1.Instancia != null)
                TutorialMisionesN1.Instancia.SumarPuntaje(150);
        }
    }

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        if (tipo == TipoObjeto.NucleoJade)
        {
            transform.localScale = new Vector3(1.0f, 1.0f, 1f);
            if (sr != null) sr.sortingOrder = 6;
        }
        else if (tipo == TipoObjeto.TerminalHolograma || tipo == TipoObjeto.InterruptorPuente)
        {
            if (sr != null) sr.sortingOrder = 4;
            if (tipo == TipoObjeto.InterruptorPuente && sr != null)
                sr.color = new Color(1f, 0.45f, 0.1f, 1f);
            CrearIndicadorInteraccion(tipo == TipoObjeto.InterruptorPuente ? "[ E ] ACTIVAR PUENTE" : "[ E ] SINCRONIZAR");
        }
        else if (tipo == TipoObjeto.PortalMeta)
        {
            if (sr != null) sr.sortingOrder = 4;
            CrearEfectoPortal();
        }
        else if (tipo == TipoObjeto.ImpulsorViento)
        {
            if (sr != null)
            {
                sr.color = new Color(0f, 1f, 0.85f, 0.45f);
                sr.sortingOrder = 3;
            }
            CrearParticulasImpulsor();
        }
        else if (tipo == TipoObjeto.CheckpointTotem)
        {
            if (sr != null)
            {
                sr.color = new Color(0.4f, 0.6f, 0.8f, 0.7f);
                sr.sortingOrder = 3;
            }
        }

        posInicial = transform.position;
    }

    void CrearIndicadorInteraccion(string texto)
    {
        indicadorTexto = new GameObject("Indicador_E");
        indicadorTexto.transform.SetParent(transform);
        indicadorTexto.transform.localPosition = new Vector3(0f, 1.35f, 0f);

        TextMeshPro tmp = indicadorTexto.AddComponent<TextMeshPro>();
        tmp.text = texto;
        tmp.fontSize = 3.6f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(0f, 1f, 0.9f);
        tmp.fontStyle = FontStyles.Bold;
        tmp.sortingOrder = 12;

        indicadorTexto.SetActive(false);
    }

    void CrearEfectoPortal()
    {
        GameObject aro = new GameObject("AroEnergiaPortal");
        aro.transform.SetParent(transform);
        aro.transform.localPosition = Vector3.zero;
        aro.transform.localScale = new Vector3(1.1f, 0.7f, 1f);
        anilloPortal = aro.transform;

        SpriteRenderer srAro = aro.AddComponent<SpriteRenderer>();
        if (sr != null) srAro.sprite = sr.sprite;
        srAro.color = new Color(0f, 1f, 0.9f, 0.45f);
        srAro.sortingOrder = 5;
    }

    void CrearParticulasImpulsor()
    {
        GameObject psObj = new GameObject("CorrienteAire");
        psObj.transform.SetParent(transform);
        psObj.transform.localPosition = new Vector3(0f, -0.5f, 0f);
        ParticleSystem ps = psObj.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.startColor = new Color(0f, 1f, 0.85f, 0.7f);
        main.startSize = 0.14f;
        main.startSpeed = 4.5f;
        main.startLifetime = 0.85f;

        var emission = ps.emission;
        emission.rateOverTime = 24f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(1.4f, 0.2f, 1f);
        shape.rotation = new Vector3(-90f, 0f, 0f);

        ParticleSystemRenderer psr = psObj.GetComponent<ParticleSystemRenderer>();
        psr.material = new Material(Shader.Find("Sprites/Default"));
        psr.sortingOrder = 6;
    }

    void Update()
    {
        if (cooldownAvisoPortal > 0f)
            cooldownAvisoPortal -= Time.deltaTime;

        if (tipo == TipoObjeto.NucleoJade && !activado)
        {
            transform.position = posInicial + new Vector3(0f, Mathf.Sin(Time.time * 4f) * 0.15f, 0f);
            transform.Rotate(0f, 0f, 95f * Time.deltaTime);

            if (sr != null)
            {
                float pulso = 0.85f + Mathf.PingPong(Time.time * 1.2f, 0.35f);
                sr.color = new Color(0.4f * pulso, 1f, 0.7f * pulso, 1f);
            }
        }
        else if ((tipo == TipoObjeto.TerminalHolograma || tipo == TipoObjeto.InterruptorPuente) && !activado)
        {
            if (indicadorTexto != null && indicadorTexto.activeSelf)
                indicadorTexto.transform.localPosition = new Vector3(0f, 1.35f + Mathf.Sin(Time.time * 5f) * 0.1f, 0f);

            if (jugadorCerca && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                EjecutarInteraccion();
            }
        }
        else if (tipo == TipoObjeto.PortalMeta)
        {
            if (anilloPortal != null)
            {
                anilloPortal.Rotate(0f, 0f, -120f * Time.deltaTime);
                float escala = 0.95f + Mathf.Sin(Time.time * 4f) * 0.12f;
                anilloPortal.localScale = new Vector3(escala, escala * 0.65f, 1f);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (tipo == TipoObjeto.NucleoJade && !activado)
        {
            activado = true;
            GenerarExplosionParticulas(transform.position, new Color(0.2f, 1f, 0.55f), 18);
            if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlayPunto();
            if (TutorialMisionesN1.Instancia != null)
                TutorialMisionesN1.Instancia.RecolectarNucleo(puntos);
            Destroy(gameObject);
        }
        else if ((tipo == TipoObjeto.TerminalHolograma || tipo == TipoObjeto.InterruptorPuente) && !activado)
        {
            jugadorCerca = true;
            if (indicadorTexto != null) indicadorTexto.SetActive(true);
        }
        else if (tipo == TipoObjeto.ImpulsorViento)
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaImpulso);
                GenerarExplosionParticulas(transform.position, new Color(0f, 1f, 0.9f), 20);
                if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlaySalto();
            }
        }
        else if (tipo == TipoObjeto.CheckpointTotem && !activado)
        {
            activado = true;
            tieneCheckpoint = true;
            ultimoCheckpointPos = transform.position + new Vector3(0f, 0.5f, 0f);
            if (sr != null) sr.color = new Color(1f, 0.85f, 0.15f, 1f);
            GenerarExplosionParticulas(transform.position, new Color(1f, 0.85f, 0.15f), 22);
            if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlayPunto();
        }
        else if (tipo == TipoObjeto.PortalMeta)
        {
            if (TutorialMisionesN1.Instancia != null)
            {
                if (TutorialMisionesN1.Instancia.PuedeCompletarNivel())
                {
                    GenerarExplosionParticulas(transform.position, new Color(1f, 0.85f, 0.1f), 40);
                    if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlayVictoria();
                    Nivel1Manager.Instancia.CompletarNivel();
                }
                else if (cooldownAvisoPortal <= 0f)
                {
                    cooldownAvisoPortal = 2.5f;
                    int faltan = TutorialMisionesN1.Instancia.ObtenerFaltantes();
                    bool faltaHolo = !TutorialMisionesN1.Instancia.TerminalSincronizada();

                    string aviso = faltaHolo
                        ? $"¡PORTAL BLOQUEADO! Sincroniza un Holograma con [E] y reúne los {faltan} Núcleos de Jade restantes."
                        : $"¡ENERGÍA INSUFICIENTE! Te faltan {faltan} Núcleo(s) de Jade para abrir el portal.";

                    TutorialMisionesN1.Instancia.MostrarAvisoTemporal(aviso, 3.5f);
                    GenerarExplosionParticulas(transform.position, new Color(1f, 0.3f, 0.3f), 20);
                }
            }
        }
        else if (tipo == TipoObjeto.ZonaCaidaSegura)
        {
            Vector3 destino = tieneCheckpoint ? ultimoCheckpointPos :
                (puntoRespawnSeguro != null ? puntoRespawnSeguro.position : new Vector3(-4f, 0f, 0f));

            GenerarExplosionParticulas(other.transform.position, new Color(1f, 0.3f, 0.3f), 15);
            other.transform.position = destino;
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
            GenerarExplosionParticulas(destino, new Color(0f, 1f, 0.9f), 18);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && (tipo == TipoObjeto.TerminalHolograma || tipo == TipoObjeto.InterruptorPuente))
        {
            jugadorCerca = false;
            if (indicadorTexto != null) indicadorTexto.SetActive(false);
        }
    }

    void GenerarExplosionParticulas(Vector3 posicion, Color color, int cantidad)
    {
        GameObject psObj = new GameObject("EfectoParticulas");
        psObj.transform.position = posicion;
        ParticleSystem ps = psObj.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.startColor = color;
        main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.28f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 6.5f);
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.6f);
        main.gravityModifier = 0.5f;
        main.loop = false;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, (short)cantidad) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.25f;

        ParticleSystemRenderer psr = psObj.GetComponent<ParticleSystemRenderer>();
        psr.material = new Material(Shader.Find("Sprites/Default"));
        psr.sortingOrder = 15;

        ps.Play();
        Destroy(psObj, 1f);
    }
}