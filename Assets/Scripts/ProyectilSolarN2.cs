using UnityEngine;

public class ProyectilSolarN2 : MonoBehaviour
{
    public bool esDelJugador = true;
    public int danio = 1;
    private bool impactoConfirmado = false;

    private static readonly string[] pistasEducativas = {
        "PISTA TÁCTICA: Apunta al centro de masa o salta encima para ahorrar munición solar.",
        "DATO CIBER-AZTECA: La obsidiana volcánica concentra energía térmica; dispara solo al tener línea de tiro.",
        "CONSEJO DE COMBATE: Las Torretas tienen cadencia fija; esquiva su bola de plasma y contraataca."
    };

    void OnTriggerEnter2D(Collider2D other)
    {
        if (esDelJugador)
        {
            EnemigoFuegoN2 enemigo = other.GetComponent<EnemigoFuegoN2>();
            if (enemigo != null)
            {
                impactoConfirmado = true;
                enemigo.RecibirImpacto(danio);
                Destroy(gameObject);
                return;
            }

            if (other.GetComponent("QuetzalcoatlBossN3") != null)
            {
                impactoConfirmado = true;
                return;
            }

            if (!other.isTrigger && !other.CompareTag("Player"))
            {
                impactoConfirmado = true;
                Destroy(gameObject);
            }
        }
        else
        {
            if (other.CompareTag("Player"))
            {
                impactoConfirmado = true;
                if (CiberJaguarCombateN2.Instancia != null)
                    CiberJaguarCombateN2.Instancia.RecibirDanio(danio, transform.position);
                Destroy(gameObject);
            }
            else if (!other.isTrigger && other.GetComponent<EnemigoFuegoN2>() == null)
            {
                impactoConfirmado = true;
                Destroy(gameObject);
            }
        }
    }

    void OnDestroy()
    {
        if (esDelJugador && !impactoConfirmado && Nivel2Manager.Instancia != null && Nivel2Manager.Instancia.EstaJugando())
        {
            Nivel2Manager.Instancia.SumarPuntaje(-25);
            string pista = pistasEducativas[Random.Range(0, pistasEducativas.Length)];
            Nivel2Manager.Instancia.MostrarAlerta($"TIRO FALLIDO (-25 pts) | {pista}", 3.0f);
        }
    }
}