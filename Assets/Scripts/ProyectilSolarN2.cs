using UnityEngine;

public class ProyectilSolarN2 : MonoBehaviour
{
    public bool esDelJugador = true;
    public int danio = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (esDelJugador)
        {
            EnemigoFuegoN2 enemigo = other.GetComponent<EnemigoFuegoN2>();
            if (enemigo != null)
            {
                enemigo.RecibirImpacto(danio);
                Destroy(gameObject);
                return;
            }

            if (other.gameObject.layer == LayerMask.NameToLayer("Suelo"))
                Destroy(gameObject);
        }
        else
        {
            if (other.CompareTag("Player") && CiberJaguarCombateN2.Instancia != null)
            {
                CiberJaguarCombateN2.Instancia.RecibirDanio(danio, transform.position);
                Destroy(gameObject);
                return;
            }

            if (other.gameObject.layer == LayerMask.NameToLayer("Suelo"))
                Destroy(gameObject);
        }
    }
}