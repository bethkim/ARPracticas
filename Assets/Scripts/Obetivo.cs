using TMPro;
using UnityEngine;

/// <summary>
/// Representa un objetivo que detecta colisiones con objetos lanzables,
/// lleva un conteo de impactos y gestiona efectos visuales y reaparición.
/// </summary>
public class Obetivo : MonoBehaviour
{
    /// <summary>
    /// Referencia al manager del juego AR.
    /// </summary>
    public ARGameManager gameManager;

    /// <summary>
    /// Animator que reproduce el efecto visual al recibir un impacto.
    /// </summary>
    public Animator hitEffect;

    /// <summary>
    /// Texto que muestra el contador de golpes al objetivo.
    /// </summary>
    public TextMeshPro texto;

    /// <summary>
    /// Contador de impactos recibidos por el objetivo.
    /// </summary>
    private int counter;

    /// <summary>
    /// Inicializa las referencias necesarias como el ARGameManager y el Animator.
    /// </summary>
    void Start()
    {
        gameManager = GameObject.FindFirstObjectByType<ARGameManager>();
        if (hitEffect != null)
        
        hitEffect = this.gameObject.GetComponent<Animator>();
    }

    /// <summary>
    /// Detecta cuando un objeto lanzable colisiona con el objetivo y ejecuta el efecto de impacto.
    /// </summary>
    /// <param name="collision">Información de la colisión detectada.</param>
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.GetComponent<ObjetoLanzable>() != null ||
        !collision.gameObject.GetComponent<ObjetoLanzable>().enabled == true)
        {
            OnHit(collision.contacts[0].point);
        }
    }

    /// <summary>
    /// Ejecuta la animación de golpe, incrementa el contador y programa la reaparición del objeto.
    /// </summary>
    /// <param name="hitPoint">Punto exacto donde se produjo el impacto.</param>
    private void OnHit(Vector3 hitPoint)
    {
        if(hitEffect != null)
            hitEffect.SetTrigger("golpe");
        
        if(hitEffect != null)
            Invoke (nameof(Respawn), 1.5f);
        
     
        counter++;
        texto.text = $"Golpes: {counter}";
    }

    /// <summary>
    /// Llama al gameManager para reaparecer el objeto lanzable.
    /// </summary>
    public void Respawn()
    {
        gameManager.RespawnLanzable();
    }

    /// <summary>
    /// Reinicia el contador de golpes a cero.
    /// </summary>
    public void ResetValue()
    {
        counter = 0;
    }
    
}
