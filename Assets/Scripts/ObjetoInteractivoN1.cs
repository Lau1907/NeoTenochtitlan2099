using UnityEngine;
using UnityEngine.InputSystem;

public class ObjetoInteractivoN1 : MonoBehaviour
{
    public enum TipoObjeto { NucleoJade, TerminalHolograma, PortalMeta, ZonaCaidaSegura }
    public TipoObjeto tipo;

    [Header("Configuración")]
    public int puntos = 100;
    public Transform puntoRespawnSeguro;
    public GameObject efectoParticulas;
    public AudioSource audioSource;
    public AudioClip sfxAccion;

    private bool jugadorCerca = false;
    private bool activado = false;

    void Update()
    {
        if (tipo == TipoObjeto.TerminalHolograma && jugadorCerca && !activado)
        {
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                activado = true;
                ReproducirFeedback();
                if (TutorialMisionesN1.Instancia != null)
                    TutorialMisionesN1.Instancia.RegistrarInteraccionTerminal();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (tipo == TipoObjeto.NucleoJade && !activado)
        {
            activado = true;
            ReproducirFeedback();
            if (TutorialMisionesN1.Instancia != null)
                TutorialMisionesN1.Instancia.RecolectarNucleo(puntos);
            Destroy(gameObject, 0.08f);
        }
        else if (tipo == TipoObjeto.TerminalHolograma)
        {
            jugadorCerca = true;
        }
        else if (tipo == TipoObjeto.PortalMeta)
        {
            if (TutorialMisionesN1.Instancia != null && TutorialMisionesN1.Instancia.PuedeCompletarNivel())
            {
                ReproducirFeedback();
                Nivel1Manager.Instancia.CompletarNivel();
            }
        }
        else if (tipo == TipoObjeto.ZonaCaidaSegura)
        {
            // Margen de error alto sin penalización: regresa al último punto seguro sin quitar puntos ni vidas
            if (puntoRespawnSeguro != null)
                other.transform.position = puntoRespawnSeguro.position;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && tipo == TipoObjeto.TerminalHolograma)
            jugadorCerca = false;
    }

    void ReproducirFeedback()
    {
        if (efectoParticulas != null)
            Instantiate(efectoParticulas, transform.position, Quaternion.identity);
        if (audioSource != null && sfxAccion != null)
            audioSource.PlayOneShot(sfxAccion);
    }
}