using UnityEngine;
using System.Collections;

public class ObjetoInteractivoN2 : MonoBehaviour
{
    public enum TipoObjetoN2
    {
        NucleoFuego,
        CeldaSolar,
        ReparacionVida,
        PozoMagma,
        CheckpointFuego,
        PortalMetaN2,
        GeiserLavaIntermitente,
        PlataformaFragil
    }
    public TipoObjetoN2 tipo;
    public int valor = 150;

    public static Vector3 ultimoCheckpointN2;
    public static bool tieneCheckpointN2 = false;

    private Vector3 posInicial;
    private SpriteRenderer sr;
    private BoxCollider2D col;
    private float cooldownAviso = 0f;
    private bool geiserActivo = false;
    private bool plataformaCayendo = false;

    void Start()
    {
        posInicial = transform.position;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();

        if (sr != null)
        {
            if (tipo == TipoObjetoN2.NucleoFuego) sr.color = new Color(1f, 0.45f, 0.1f);
            else if (tipo == TipoObjetoN2.CeldaSolar) sr.color = new Color(1f, 0.9f, 0.15f);
            else if (tipo == TipoObjetoN2.ReparacionVida) sr.color = new Color(0.2f, 1f, 0.55f);
            else if (tipo == TipoObjetoN2.PozoMagma) sr.color = new Color(1f, 0.2f, 0.05f);
            else if (tipo == TipoObjetoN2.PlataformaFragil) sr.color = new Color(0.85f, 0.35f, 0.2f);
        }

        if (tipo == TipoObjetoN2.GeiserLavaIntermitente)
            StartCoroutine(CicloGeiserLava());
    }

    IEnumerator CicloGeiserLava()
    {
        while (true)
        {
            // Fase apagada (segura)
            geiserActivo = false;
            if (sr != null) sr.color = new Color(1f, 0.4f, 0.1f, 0.18f);
            yield return new WaitForSeconds(2.0f);

            // Aviso parpadeante antes de erupción
            if (sr != null) sr.color = new Color(1f, 0.7f, 0.1f, 0.55f);
            yield return new WaitForSeconds(0.7f);

            // Erupción ardiente (hace daño)
            geiserActivo = true;
            if (sr != null) sr.color = new Color(1f, 0.22f, 0.05f, 0.95f);
            yield return new WaitForSeconds(1.4f);
        }
    }

    void Update()
    {
        if (cooldownAviso > 0f) cooldownAviso -= Time.deltaTime;

        if (tipo == TipoObjetoN2.NucleoFuego || tipo == TipoObjetoN2.CeldaSolar || tipo == TipoObjetoN2.ReparacionVida)
        {
            transform.position = posInicial + new Vector3(0f, Mathf.Sin(Time.time * 4f) * 0.14f, 0f);
            transform.Rotate(0f, 0f, 85f * Time.deltaTime);
        }
        else if (tipo == TipoObjetoN2.PlataformaFragil && plataformaCayendo)
        {
            transform.position = posInicial + new Vector3(Mathf.Sin(Time.time * 45f) * 0.08f, 0f, 0f);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (tipo == TipoObjetoN2.PlataformaFragil && !plataformaCayendo && collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(RomperYRegenerarPlataforma());
        }
    }

    IEnumerator RomperYRegenerarPlataforma()
    {
        plataformaCayendo = true;
        if (sr != null) sr.color = new Color(1f, 0.2f, 0.1f);
        yield return new WaitForSeconds(1.0f);

        plataformaCayendo = false;
        if (sr != null) sr.enabled = false;
        if (col != null) col.enabled = false;

        yield return new WaitForSeconds(3.2f);

        transform.position = posInicial;
        if (sr != null)
        {
            sr.color = new Color(0.85f, 0.35f, 0.2f);
            sr.enabled = true;
        }
        if (col != null) col.enabled = true;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (tipo == TipoObjetoN2.GeiserLavaIntermitente && geiserActivo && other.CompareTag("Player"))
        {
            if (CiberJaguarCombateN2.Instancia != null)
                CiberJaguarCombateN2.Instancia.RecibirDanio(1, transform.position);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (tipo == TipoObjetoN2.NucleoFuego)
        {
            if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlayPunto();
            if (Nivel2Manager.Instancia != null) Nivel2Manager.Instancia.RecolectarNucleoFuego(valor);
            Destroy(gameObject);
        }
        else if (tipo == TipoObjetoN2.CeldaSolar)
        {
            if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlayPunto();
            if (CiberJaguarCombateN2.Instancia != null) CiberJaguarCombateN2.Instancia.RecargarMunicion(5);
            Destroy(gameObject);
        }
        else if (tipo == TipoObjetoN2.ReparacionVida)
        {
            if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlayPunto();
            if (CiberJaguarCombateN2.Instancia != null) CiberJaguarCombateN2.Instancia.CurarVida(1);
            Destroy(gameObject);
        }
        else if (tipo == TipoObjetoN2.CheckpointFuego)
        {
            tieneCheckpointN2 = true;
            ultimoCheckpointN2 = transform.position + new Vector3(0f, 0.6f, 0f);
            if (sr != null) sr.color = new Color(1f, 0.85f, 0.15f);
        }
        else if (tipo == TipoObjetoN2.PozoMagma)
        {
            if (CiberJaguarCombateN2.Instancia != null)
                CiberJaguarCombateN2.Instancia.RecibirDanio(1, transform.position);

            Vector3 destino = tieneCheckpointN2 ? ultimoCheckpointN2 : new Vector3(-4f, 0f, 0f);
            other.transform.position = destino;
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
        }
        else if (tipo == TipoObjetoN2.PortalMetaN2 && Nivel2Manager.Instancia != null)
        {
            if (Nivel2Manager.Instancia.PuedeCompletar())
            {
                if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlayVictoria();
                Nivel2Manager.Instancia.CompletarNivel();
            }
            else if (cooldownAviso <= 0f)
            {
                cooldownAviso = 2.5f;
                Nivel2Manager.Instancia.MostrarAlerta(
                    $"¡PORTAL SELLADO! Faltan {Nivel2Manager.Instancia.Faltantes()} Núcleo(s) de Fuego.", 3f);
            }
        }
    }
}