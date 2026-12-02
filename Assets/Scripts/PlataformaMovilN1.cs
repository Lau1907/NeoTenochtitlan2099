using UnityEngine;

public class PlataformaMovilN1 : MonoBehaviour
{
    public Vector2 desplazamiento = new Vector2(0f, 1.8f);
    public float velocidad = 2f;

    private Vector3 posInicial;

    void Start()
    {
        posInicial = transform.position;
    }

    void Update()
    {
        float factor = Mathf.Sin(Time.time * velocidad);
        transform.position = posInicial + new Vector3(desplazamiento.x * factor, desplazamiento.y * factor, 0f);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            collision.transform.SetParent(transform);
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && gameObject.activeInHierarchy && collision.gameObject.activeInHierarchy)
        {
            collision.transform.SetParent(null);
        }
    }
}