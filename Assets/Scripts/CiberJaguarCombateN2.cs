using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class CiberJaguarCombateN2 : MonoBehaviour
{
    public static CiberJaguarCombateN2 Instancia;

    [Header("Salud y Vidas")]
    public int vidasMaximas = 3;
    public int vidasActuales = 3;
    public float tiempoInvulnerable = 1.4f;
    private bool esInvulnerable = false;

    [Header("Ataque Solar (Munición Limitada)")]
    public int municionMaxima = 12;
    public int municionActual = 10;
    public float velocidadDisparo = 16f;
    public float cadenciaDisparo = 0.22f;
    private float timerDisparo = 0f;
    private bool mirandoDerecha = true;
    private float timerRecargaPasiva = 0f;
    public float intervaloRecargaPasiva = 2.5f;

    private Rigidbody2D rb;
    private SpriteRenderer[] renderers;

    void Awake()
    {
        Instancia = this;
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        vidasActuales = vidasMaximas;
        renderers = GetComponentsInChildren<SpriteRenderer>();
        ActualizarHUD();
    }

    void Update()
    {
        if (Nivel2Manager.Instancia != null && !Nivel2Manager.Instancia.EstaJugando())
            return;

        float dirEntrada = ControlesMovilAuto.MovimientoHorizontal;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) dirEntrada = -1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) dirEntrada = 1f;
        }

        if (dirEntrada < -0.01f) mirandoDerecha = false;
        else if (dirEntrada > 0.01f) mirandoDerecha = true;

        if (timerDisparo > 0f)
            timerDisparo -= Time.deltaTime;

        // Regeneración pasiva lenta de energía solar si no está al máximo
        if (municionActual < municionMaxima)
        {
            timerRecargaPasiva += Time.deltaTime;
            if (timerRecargaPasiva >= intervaloRecargaPasiva)
            {
                timerRecargaPasiva = 0f;
                RecargarMunicion(1);
            }
        }
        else
        {
            timerRecargaPasiva = 0f;
        }

        bool disparoTactil = ControlesMovilAuto.AccionSolicitada;
        if (disparoTactil)
            ControlesMovilAuto.ConsumirAccion();

        bool disparoPresionado = disparoTactil ||
                                 (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame) ||
                                 (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

        if (disparoPresionado && timerDisparo <= 0f)
            IntentarDisparar();
    }

    void IntentarDisparar()
    {
        if (municionActual <= 0)
        {
            if (Nivel2Manager.Instancia != null)
                Nivel2Manager.Instancia.MostrarAlerta("¡SIN BALAS! Salta encima de un enemigo para aplastarlo o recoge Celdas Solares.", 2.8f);
            return;
        }

        municionActual--;
        timerDisparo = cadenciaDisparo;
        ActualizarHUD();

        if (AudioSintetizador.Instancia != null)
            AudioSintetizador.Instancia.PlaySalto();

        float dir = mirandoDerecha ? 1f : -1f;
        GameObject proj = new GameObject("ProyectilSolar");
        proj.transform.position = transform.position + new Vector3(dir * 0.9f, -0.05f, 0f);
        proj.transform.localScale = new Vector3(0.85f, 0.45f, 1f); // Más grande y visible

        SpriteRenderer sr = proj.AddComponent<SpriteRenderer>();
        sr.sprite = CrearSpriteProyectil();
        sr.color = new Color(0f, 1f, 0.95f); // Cian brillante para distinguirlo del fuego enemigo
        sr.sortingOrder = 14;

        Rigidbody2D rbProj = proj.AddComponent<Rigidbody2D>();
        rbProj.gravityScale = 0f;
        rbProj.linearVelocity = new Vector2(dir * velocidadDisparo, 0f);

        BoxCollider2D col = proj.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.2f, 1.4f); // Hitbox generosa para acertar fácil

        ProyectilSolarN2 scriptProj = proj.AddComponent<ProyectilSolarN2>();
        scriptProj.esDelJugador = true;
        Destroy(proj, 2.2f);
    }

    public void RebotarPorAplastamiento()
    {
        if (rb != null)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 12.5f);
        RecargarMunicion(2);
    }

    public void RecibirDanio(int cantidad, Vector2 origenDanio)
    {
        if (esInvulnerable || vidasActuales <= 0) return;

        vidasActuales = Mathf.Max(0, vidasActuales - cantidad);
        ActualizarHUD();

        if (rb != null)
        {
            float dirEmpuje = transform.position.x >= origenDanio.x ? 1f : -1f;
            rb.linearVelocity = new Vector2(dirEmpuje * 6.5f, 8.5f);
        }

        if (vidasActuales <= 0)
        {
            if (Nivel2Manager.Instancia != null)
                Nivel2Manager.Instancia.ActivarGameOver();
        }
        else
        {
            StartCoroutine(RutinaInvulnerabilidad());
        }
    }

    public void RecargarMunicion(int cantidad)
    {
        municionActual = Mathf.Min(municionMaxima, municionActual + cantidad);
        ActualizarHUD();
    }

    public void CurarVida(int cantidad)
    {
        vidasActuales = Mathf.Min(vidasMaximas, vidasActuales + cantidad);
        ActualizarHUD();
    }

    IEnumerator RutinaInvulnerabilidad()
    {
        esInvulnerable = true;
        float transcurrido = 0f;
        while (transcurrido < tiempoInvulnerable)
        {
            foreach (var r in renderers)
                if (r != null) r.enabled = !r.enabled;
            yield return new WaitForSeconds(0.1f);
            transcurrido += 0.1f;
        }
        foreach (var r in renderers)
            if (r != null) r.enabled = true;
        esInvulnerable = false;
    }

    public void ActualizarHUD()
    {
        if (Nivel2Manager.Instancia != null)
            Nivel2Manager.Instancia.ActualizarEstadoJugador(vidasActuales, vidasMaximas, municionActual, municionMaxima);
    }

    Sprite CrearSpriteProyectil()
    {
        Texture2D tex = new Texture2D(16, 8);
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 16; x++)
                tex.SetPixel(x, y, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 16, 8), new Vector2(0.5f, 0.5f), 16f);
    }
}