using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class CiberJaguarController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 6.5f;
    public float fuerzaSalto = 13.5f;

    [Header("Detección de Suelo")]
    public Transform detectorSuelo;
    public float radioSuelo = 0.22f;
    public LayerMask capaSuelo;

    [Header("Cámara Suave")]
    public float suavizadoCamara = 8f;
    public Vector2 offsetCamara = new Vector2(1.5f, 1.1f);

    private Rigidbody2D rb;
    private float movX;
    private bool enSuelo;
    private bool mirandoDerecha = true;

    private Transform modeloVisual;
    private Transform camTransform;
    private Vector3 escalaBaseVisual = new Vector3(1.45f, 1.45f, 1f);
    private float timerAnim = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // 1. Separar la cámara del jugador para que no brinque al voltear
        Camera cam = Camera.main;
        if (cam != null)
        {
            camTransform = cam.transform;
            if (camTransform.parent == transform)
                camTransform.SetParent(null);
        }

        // 2. Crear contenedor visual separado del collider para animar sin trabar el piso
        SpriteRenderer srOriginal = GetComponent<SpriteRenderer>();
        GameObject visualObj = new GameObject("ModeloVisual_Jaguar");
        visualObj.transform.SetParent(transform);
        visualObj.transform.localPosition = new Vector3(0f, 0.12f, 0f);
        visualObj.transform.localScale = escalaBaseVisual;
        modeloVisual = visualObj.transform;

        SpriteRenderer srVisual = visualObj.AddComponent<SpriteRenderer>();
        if (srOriginal != null)
        {
            srVisual.sprite = CrearSpriteJaguarAltoContraste();
            srVisual.sortingOrder = 10;
            srOriginal.enabled = false;
        }

        // 3. Añadir aura luminosa detrás del personaje para que destaque sobre el fondo
        GameObject auraObj = new GameObject("AuraEnergia");
        auraObj.transform.SetParent(modeloVisual);
        auraObj.transform.localPosition = Vector3.zero;
        auraObj.transform.localScale = new Vector3(1.8f, 1.8f, 1f);
        SpriteRenderer srAura = auraObj.AddComponent<SpriteRenderer>();
        srAura.sprite = CrearSpriteAura();
        srAura.sortingOrder = 9;
    }

    void Update()
    {
        if (Nivel1Manager.Instancia != null && !Nivel1Manager.Instancia.EstaJugando())
            return;

        movX = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) movX = -1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) movX = 1f;
        }

        if (Mathf.Abs(movX) > 0.1f && TutorialMisionesN1.Instancia != null)
            TutorialMisionesN1.Instancia.RegistrarMovimiento();

        if (movX > 0 && !mirandoDerecha) Voltear(true);
        else if (movX < 0 && mirandoDerecha) Voltear(false);

        if (detectorSuelo != null)
            enSuelo = Physics2D.OverlapCircle(detectorSuelo.position, radioSuelo, capaSuelo);

        bool presionoSalto = Keyboard.current != null &&
            (Keyboard.current.spaceKey.wasPressedThisFrame ||
             Keyboard.current.wKey.wasPressedThisFrame ||
             Keyboard.current.upArrowKey.wasPressedThisFrame);

        if (presionoSalto && enSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
            if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlaySalto();

            if (TutorialMisionesN1.Instancia != null)
                TutorialMisionesN1.Instancia.RegistrarSalto();
        }

        AnimarPersonaje();
    }

    void FixedUpdate()
    {
        if (Nivel1Manager.Instancia != null && !Nivel1Manager.Instancia.EstaJugando())
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = new Vector2(movX * velocidad, rb.linearVelocity.y);
    }

    void LateUpdate()
    {
        if (camTransform == null) return;
        float destinoX = Mathf.Max(-2.5f, transform.position.x + offsetCamara.x);
        float destinoY = Mathf.Max(0.5f, transform.position.y + offsetCamara.y);
        Vector3 destino = new Vector3(destinoX, destinoY, -10f);
        camTransform.position = Vector3.Lerp(camTransform.position, destino, suavizadoCamara * Time.deltaTime);
    }

    void Voltear(bool derecha)
    {
        mirandoDerecha = derecha;
    }

    void AnimarPersonaje()
    {
        if (modeloVisual == null) return;

        timerAnim += Time.deltaTime;
        float dirSigno = mirandoDerecha ? 1f : -1f;
        float scaleX = escalaBaseVisual.x * dirSigno;
        float scaleY = escalaBaseVisual.y;
        float anguloZ = 0f;
        float offsetY = 0.12f;

        if (!enSuelo)
        {
            // Animación en el aire (estiramiento vertical)
            scaleX = escalaBaseVisual.x * 0.88f * dirSigno;
            scaleY = escalaBaseVisual.y * 1.15f;
            anguloZ = -dirSigno * 8f;
        }
        else if (Mathf.Abs(movX) > 0.1f)
        {
            // Animación de carrera (rebote + inclinación hacia adelante)
            float ciclo = Mathf.Sin(timerAnim * 16f);
            scaleY = escalaBaseVisual.y + ciclo * 0.10f;
            scaleX = (escalaBaseVisual.x - ciclo * 0.06f) * dirSigno;
            offsetY = 0.12f + Mathf.Abs(ciclo) * 0.08f;
            anguloZ = -dirSigno * 10f;
        }
        else
        {
            // Animación Idle (respiración suave)
            float resp = Mathf.Sin(timerAnim * 3.5f);
            scaleY = escalaBaseVisual.y + resp * 0.05f;
            scaleX = (escalaBaseVisual.x - resp * 0.03f) * dirSigno;
        }

        modeloVisual.localScale = Vector3.Lerp(modeloVisual.localScale, new Vector3(scaleX, scaleY, 1f), 18f * Time.deltaTime);
        modeloVisual.localPosition = new Vector3(0f, offsetY, 0f);
        modeloVisual.localRotation = Quaternion.Lerp(modeloVisual.localRotation, Quaternion.Euler(0f, 0f, anguloZ), 15f * Time.deltaTime);
    }

    Sprite CrearSpriteJaguarAltoContraste()
    {
        int w = 64, h = 64;
        Texture2D tex = new Texture2D(w, h);
        tex.filterMode = FilterMode.Point;
        Color transp = Color.clear;
        Color dorado = new Color(1f, 0.84f, 0.12f, 1f);
        Color cian = new Color(0.0f, 1f, 0.92f, 1f);
        Color cuerpo = new Color(0.14f, 0.22f, 0.36f, 1f);
        Color blanco = new Color(1f, 0.98f, 0.85f, 1f);

        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                tex.SetPixel(x, y, transp);

        // Orejas puntiagudas doradas
        for (int i = 0; i < 10; i++)
        {
            for (int x = 15; x <= 24 - i / 2; x++) tex.SetPixel(x, 44 + i, dorado);
            for (int x = 40 + i / 2; x <= 49; x++) tex.SetPixel(x, 44 + i, dorado);
        }

        // Cabeza con borde dorado brillante
        for (int y = 26; y <= 45; y++)
        {
            for (int x = 14; x <= 50; x++)
            {
                bool borde = x <= 16 || x >= 48 || y <= 28 || y >= 43;
                tex.SetPixel(x, y, borde ? dorado : cuerpo);
            }
        }

        // Visor cian brillante y ojos blancos
        for (int y = 33; y <= 38; y++)
            for (int x = 19; x <= 45; x++)
                tex.SetPixel(x, y, cian);

        for (int y = 34; y <= 37; y++)
        {
            for (int x = 22; x <= 28; x++) tex.SetPixel(x, y, blanco);
            for (int x = 36; x <= 42; x++) tex.SetPixel(x, y, blanco);
        }

        // Torso y piernas con armadura cian/dorada
        for (int y = 8; y <= 25; y++)
        {
            for (int x = 18; x <= 46; x++)
            {
                if (y < 14 && x > 28 && x < 36) continue; // Separación piernas
                bool borde = x <= 20 || x >= 44 || y <= 10;
                tex.SetPixel(x, y, borde ? cian : cuerpo);
            }
        }

        // Núcleo dorado en el pecho
        for (int y = 17; y <= 22; y++)
            for (int x = 27; x <= 37; x++)
                tex.SetPixel(x, y, dorado);

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 64f);
    }

    Sprite CrearSpriteAura()
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size);
        float centro = size / 2f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(centro, centro)) / centro;
                float alpha = Mathf.Clamp01(1f - dist);
                alpha = alpha * alpha * 0.35f;
                tex.SetPixel(x, y, new Color(0.0f, 1f, 0.9f, alpha));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 64f);
    }
}