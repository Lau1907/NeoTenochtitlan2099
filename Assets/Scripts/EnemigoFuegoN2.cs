using UnityEngine;

public class EnemigoFuegoN2 : MonoBehaviour
{
    public enum TipoEnemigo
    {
        CentinelaObsidiana,
        TorretaMagma,
        DronVoladorFuego,
        ColosoTezcatlipoca
    }
    public TipoEnemigo tipo = TipoEnemigo.CentinelaObsidiana;

    [Header("Estadísticas")]
    public int salud = 2;
    public int saludMaxima = 2;
    public int puntosAlDerrotar = 250;

    [Header("Movimiento")]
    public float distanciaPatrulla = 5.2f;
    public float velocidadPatrulla = 3.0f;
    public float velocidadPersecucion = 5.2f;
    public float rangoDeteccion = 7.5f;

    [Header("Ataque a Distancia")]
    public float intervaloDisparo = 2.0f;
    private float timerDisparo = 1.2f;

    private Vector3 posInicial;
    private int direccion = 1;
    private Transform jugador;
    private SpriteRenderer sr;
    private Transform barraVidaFill;

    void Start()
    {
        posInicial = transform.position;
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = Color.white; // Quita cualquier tinte previo

        if (tipo == TipoEnemigo.ColosoTezcatlipoca)
        {
            salud = 6;
            saludMaxima = 6;
            puntosAlDerrotar = 1000;
            velocidadPatrulla = 3.5f;
            velocidadPersecucion = 5.8f;
            rangoDeteccion = 10f;
            intervaloDisparo = 1.8f;
            if (sr != null) sr.sprite = CrearSpriteColoso();
            CrearBarraVidaFlotante();
        }
        else if (tipo == TipoEnemigo.CentinelaObsidiana)
        {
            salud = 2;
            saludMaxima = 2;
            if (sr != null) sr.sprite = CrearSpriteCentinela();
            CrearBarraVidaFlotante();
        }
        else if (tipo == TipoEnemigo.TorretaMagma)
        {
            salud = 2;
            saludMaxima = 2;
            if (sr != null) sr.sprite = CrearSpriteTorreta();
            CrearBarraVidaFlotante();
        }
        else if (tipo == TipoEnemigo.DronVoladorFuego)
        {
            salud = 2;
            saludMaxima = 2;
            puntosAlDerrotar = 300;
            if (sr != null) sr.sprite = CrearSpriteDron();
            CrearBarraVidaFlotante();
        }

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) jugador = p.transform;
    }

    void CrearBarraVidaFlotante()
    {
        GameObject bg = new GameObject("BarraVidaBG");
        bg.transform.SetParent(transform);
        bg.transform.localPosition = new Vector3(0f, 0.85f, 0f);
        bg.transform.localScale = new Vector3(1.1f, 0.14f, 1f);
        SpriteRenderer srBg = bg.AddComponent<SpriteRenderer>();
        srBg.sprite = CrearCuadroBlanco();
        srBg.color = new Color(0.15f, 0.05f, 0.05f, 0.9f);
        srBg.sortingOrder = 14;

        GameObject fill = new GameObject("BarraVidaFill");
        fill.transform.SetParent(bg.transform);
        fill.transform.localPosition = Vector3.zero;
        fill.transform.localScale = Vector3.one;
        SpriteRenderer srFill = fill.AddComponent<SpriteRenderer>();
        srFill.sprite = CrearCuadroBlanco();
        srFill.color = new Color(1f, 0.25f, 0.1f, 1f);
        srFill.sortingOrder = 15;
        barraVidaFill = fill.transform;
    }

    void Update()
    {
        if (Nivel2Manager.Instancia != null && !Nivel2Manager.Instancia.EstaJugando())
            return;

        switch (tipo)
        {
            case TipoEnemigo.CentinelaObsidiana:
                ComportamientoCentinela();
                break;
            case TipoEnemigo.TorretaMagma:
                ComportamientoTorreta(false);
                break;
            case TipoEnemigo.DronVoladorFuego:
                ComportamientoDron();
                break;
            case TipoEnemigo.ColosoTezcatlipoca:
                ComportamientoCentinela();
                ComportamientoTorreta(true);
                break;
        }
    }

    void ComportamientoCentinela()
    {
        bool persiguiendo = false;
        if (jugador != null)
        {
            float dist = Vector2.Distance(transform.position, jugador.position);
            if (dist <= rangoDeteccion && Mathf.Abs(jugador.position.y - transform.position.y) < 3.0f)
            {
                persiguiendo = true;
                direccion = jugador.position.x >= transform.position.x ? 1 : -1;
            }
        }

        float vel = persiguiendo ? velocidadPersecucion : velocidadPatrulla;
        transform.Translate(Vector3.right * direccion * vel * Time.deltaTime);

        if (!persiguiendo)
        {
            if (transform.position.x > posInicial.x + distanciaPatrulla) direccion = -1;
            else if (transform.position.x < posInicial.x - distanciaPatrulla) direccion = 1;
        }

        if (sr != null)
            sr.flipX = direccion < 0;
    }

    void ComportamientoDron()
    {
        transform.Translate(Vector3.right * direccion * velocidadPatrulla * Time.deltaTime);
        if (transform.position.x > posInicial.x + distanciaPatrulla) direccion = -1;
        else if (transform.position.x < posInicial.x - distanciaPatrulla) direccion = 1;

        float flotarY = posInicial.y + Mathf.Sin(Time.time * 4.5f) * 0.85f;
        transform.position = new Vector3(transform.position.x, flotarY, 0f);
        if (sr != null) sr.flipX = direccion < 0;
    }

    void ComportamientoTorreta(bool abanico)
    {
        if (jugador == null) return;
        float dist = Vector2.Distance(transform.position, jugador.position);
        if (dist > 14f) return;

        timerDisparo -= Time.deltaTime;
        if (timerDisparo <= 0f)
        {
            timerDisparo = intervaloDisparo;
            Vector2 dirBase = (jugador.position - transform.position).normalized;
            DispararPlasma(dirBase, 8.2f);
            if (abanico)
            {
                DispararPlasma(Quaternion.Euler(0, 0, 18f) * dirBase, 7.8f);
                DispararPlasma(Quaternion.Euler(0, 0, -18f) * dirBase, 7.8f);
            }
        }
    }

    void DispararPlasma(Vector2 dir, float velocidad)
    {
        GameObject bola = new GameObject("BolaPlasma");
        bola.transform.position = transform.position + (Vector3)(dir * 0.95f);
        bola.transform.localScale = new Vector3(0.45f, 0.45f, 1f);

        SpriteRenderer srBola = bola.AddComponent<SpriteRenderer>();
        srBola.sprite = CrearCuadroBlanco();
        srBola.color = new Color(1f, 0.35f, 0.05f);
        srBola.sortingOrder = 11;

        Rigidbody2D rbBola = bola.AddComponent<Rigidbody2D>();
        rbBola.gravityScale = 0f;
        rbBola.linearVelocity = dir * velocidad;

        BoxCollider2D col = bola.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        ProyectilSolarN2 p = bola.AddComponent<ProyectilSolarN2>();
        p.esDelJugador = false;
        p.danio = 1;

        Destroy(bola, 3.0f);
    }

    public void RecibirImpacto(int danio)
    {
        salud -= danio;
        GenerarExplosionFuego(transform.position, new Color(1f, 0.6f, 0.1f), 14);

        if (barraVidaFill != null)
        {
            float pct = Mathf.Clamp01((float)salud / saludMaxima);
            barraVidaFill.localScale = new Vector3(pct, 1f, 1f);
        }

        if (salud <= 0)
        {
            GenerarExplosionFuego(transform.position, new Color(1f, 0.25f, 0.05f), 32);
            if (AudioSintetizador.Instancia != null) AudioSintetizador.Instancia.PlayPunto();
            if (Nivel2Manager.Instancia != null)
            {
                Nivel2Manager.Instancia.SumarPuntaje(puntosAlDerrotar);
                Nivel2Manager.Instancia.SacudirCamara(tipo == TipoEnemigo.ColosoTezcatlipoca ? 0.35f : 0.14f);
            }
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || CiberJaguarCombateN2.Instancia == null) return;

        Rigidbody2D rbJug = other.GetComponent<Rigidbody2D>();
        // Si el jugador viene cayendo desde arriba sobre el enemigo, lo aplasta y rebota
        bool caeEncima = rbJug != null && rbJug.linearVelocity.y < -0.5f && other.transform.position.y > transform.position.y + 0.25f;

        if (caeEncima)
        {
            CiberJaguarCombateN2.Instancia.RebotarPorAplastamiento();
            RecibirImpacto(2);
        }
        else
        {
            CiberJaguarCombateN2.Instancia.RecibirDanio(1, transform.position);
        }
    }

    void GenerarExplosionFuego(Vector3 pos, Color col, int cant)
    {
        GameObject psObj = new GameObject("ExplosionFuego");
        psObj.transform.position = pos;
        ParticleSystem ps = psObj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startColor = col;
        main.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.32f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 8f);
        main.startLifetime = 0.45f;
        main.loop = false;

        var em = ps.emission;
        em.rateOverTime = 0;
        em.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, (short)cant) });

        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Circle;
        sh.radius = 0.3f;

        ParticleSystemRenderer psr = psObj.GetComponent<ParticleSystemRenderer>();
        psr.material = new Material(Shader.Find("Sprites/Default"));
        psr.sortingOrder = 15;
        ps.Play();
        Destroy(psObj, 0.9f);
    }

    Sprite CrearCuadroBlanco()
    {
        Texture2D t = new Texture2D(8, 8);
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
                t.SetPixel(x, y, Color.white);
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8f);
    }

    Sprite CrearSpriteCentinela()
    {
        int w = 48, h = 48;
        Texture2D tex = new Texture2D(w, h);
        tex.filterMode = FilterMode.Point;
        Color obsidiana = new Color(0.15f, 0.12f, 0.2f);
        Color lava = new Color(1f, 0.25f, 0.05f);
        Color oro = new Color(1f, 0.82f, 0.15f);

        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if (x < 6 || x > 41 || y < 4 || y > 43) { tex.SetPixel(x, y, Color.clear); continue; }
                bool borde = x <= 9 || x >= 38 || y <= 7 || y >= 40;
                bool visor = y >= 28 && y <= 34 && x >= 14 && x <= 34;
                bool nucleo = y >= 14 && y <= 22 && x >= 19 && x <= 29;
                tex.SetPixel(x, y, borde ? oro : (visor || nucleo ? lava : obsidiana));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 48f);
    }

    Sprite CrearSpriteTorreta()
    {
        int w = 48, h = 48;
        Texture2D tex = new Texture2D(w, h);
        tex.filterMode = FilterMode.Point;
        Color metal = new Color(0.35f, 0.15f, 0.15f);
        Color fuego = new Color(1f, 0.5f, 0.05f);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool baseTorre = y < 20 && x >= 8 && x <= 40;
                bool canon = y >= 20 && y <= 36 && x >= 14 && x <= 34;
                bool ojo = y >= 24 && y <= 31 && x >= 19 && x <= 29;
                tex.SetPixel(x, y, ojo ? fuego : (baseTorre || canon ? metal : Color.clear));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 48f);
    }

    Sprite CrearSpriteDron()
    {
        int w = 48, h = 32;
        Texture2D tex = new Texture2D(w, h);
        tex.filterMode = FilterMode.Point;
        Color oscuro = new Color(0.22f, 0.1f, 0.16f);
        Color ala = new Color(1f, 0.45f, 0.1f);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool cuerpo = x >= 14 && x <= 34 && y >= 8 && y <= 24;
                bool alas = (x < 14 || x > 34) && y >= 14 && y <= 20;
                tex.SetPixel(x, y, cuerpo ? oscuro : (alas ? ala : Color.clear));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 48f);
    }

    Sprite CrearSpriteColoso()
    {
        int w = 64, h = 64;
        Texture2D tex = new Texture2D(w, h);
        tex.filterMode = FilterMode.Point;
        Color armadura = new Color(0.18f, 0.06f, 0.08f);
        Color corona = new Color(1f, 0.85f, 0.12f);
        Color magma = new Color(1f, 0.25f, 0.05f);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if (x < 6 || x > 57 || y < 2 || y > 61) { tex.SetPixel(x, y, Color.clear); continue; }
                bool penacho = y > 50 && (x % 6 < 3);
                bool ojos = y >= 38 && y <= 44 && ((x >= 16 && x <= 26) || (x >= 38 && x <= 48));
                bool pecho = y >= 16 && y <= 30 && x >= 22 && x <= 42;
                tex.SetPixel(x, y, penacho ? corona : (ojos || pecho ? magma : armadura));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 64f);
    }
}