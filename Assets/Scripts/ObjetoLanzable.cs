using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

/// <summary>
/// Gestiona el lanzamiento de objetos mediante gestos de swipe en realidad aumentada.
/// Permite arrastrar y soltar objetos aplicando fuerza según el movimiento del dedo.
/// </summary>
public class ObjetoLanzable : MonoBehaviour
{
    [Header("Configuracion de lanzamiento")]

    /// <summary>
    /// Multiplicador de fuerza aplicado al lanzamiento del objeto.
    /// </summary>
    public float fuerzaLanzamientoMultiplicador = 10f;

    /// <summary>
    /// Distancia mínima en píxeles que debe recorrer el dedo para considerar un swipe válido.
    /// </summary>
    public float distanciaSwipMin = 50f;

    public float velocidadSeguimiento = 15f;
    
    /// <summary>
    /// Distancia de separación entre objetos al ser lanzados.
    /// </summary>
    public float distanciaSeparacion = 0.5f;

    /// <summary>
    /// Componente Rigidbody que controla la física del objeto.
    /// </summary>
    private Rigidbody rb;

    /// <summary>
    /// Cámara principal de la escena AR.
    /// </summary>

    private Camera arCamera;

    /// <summary>
    /// Componente para realizar raycast y detectar superficies AR.
    /// </summary>
    private ARRaycastManager raycastManager;

    /// <summary>
    /// Lista que almacena los resultados de los raycasts realizados.
    /// </summary>
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    // Control de touch

    /// <summary>
    /// Indica si el usuario está arrastrando el objeto actualmente.
    /// </summary>
    private bool isDragging = false;

    /// <summary>
    /// Posición en pantalla donde inició el toque.
    /// </summary>
    private Vector2 touchEmpiezaPos;

    /// <summary>
    /// Posición en pantalla donde terminó el toque.
    /// </summary>
    private Vector2 touchTerminaPos;

    /// <summary>
    /// Tiempo en el que comenzó el toque, usado para calcular la duración.
    /// </summary>
    private float touchEmpiezaTiempo;

    // Calcular Swipe

    /// <summary>
    /// Posición del toque en el frame anterior.
    /// </summary>
    private Vector2 prevPosicionToque;

    /// <summary>
    /// Posición en el mundo correspondiente al toque anterior.
    /// </summary>
    private Vector2 prevPosMundo;

    /// <summary>
    /// Velocidad calculada del movimiento de swipe.
    /// </summary>
    private Vector3 velocidadSwipe;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        arCamera = Camera.main;
        raycastManager = FindFirstObjectByType<ARRaycastManager>();
    }

    // Update is called once per frame
    
    void Update()
    {    
        Debug.LogWarning($"touchCount {Input.touchCount}");

        if (Input.touchCount == 0) return;

        Debug.LogWarning("touchCount");

        Touch touch = Input.GetTouch(0);
        
        if (EventSystem.current.IsPointerOverGameObject(touch.fingerId))
            return;
        
        switch (touch.phase)
        {
            case TouchPhase.Began:
                isDragging = true;
                touchEmpiezaPos = touch.position;
                break;

            case TouchPhase.Ended:
                if (isDragging)
                {
                    touchTerminaPos = touch.position;
                    isDragging = false;
                    Vector2 swipeDelta = touchTerminaPos - touchEmpiezaPos;
                    if(swipeDelta.magnitude >= distanciaSwipMin)
                        LaunchObject(swipeDelta);
                }
                break;
        }
    }
    
    void LaunchObject(Vector2 swipeDelta)
    {
        transform.SetParent(null);
        rb.isKinematic = false;
        rb.useGravity = true;

        float lateralNormalizado = swipeDelta.x / Screen.width; // Posicion horizontal del swipe normalizada entre -1 y 1, donde -1 es un swipe completamente a la izquierda, 0 es un swipe vertical y 1 es un swipe completamente a la derecha.

        float fuerzaMagnitud = Mathf.Clamp(swipeDelta.magnitude, distanciaSwipMin, 600f);//Clamp restringe la magnitud del swipe entre un valor mínimo (distanciaSwipMin) y un valor máximo (600f) para evitar que el lanzamiento sea demasiado débil o demasiado fuerte. //Cuidado con learp que puede suavizar demasiado la fuerza y hacer que el lanzamiento no responda bien a swipes rápidos.
        float fuerzaNormalizada = fuerzaMagnitud / 600f;

        Vector3 direccion = arCamera.transform.forward //Foward= eje z
                            + arCamera.transform.up * 0.6f //Up eje y
                            + arCamera.transform.right * lateralNormalizado; //Right eje x
        
        Vector3 fuerzaFinal = direccion.normalized
                              * fuerzaNormalizada
                              * fuerzaLanzamientoMultiplicador;
        
        rb.AddForce(fuerzaFinal, ForceMode.Impulse);// F/m = impulso instanteneo
        //hace giro random para efecto de fuerza
        // insideUnitSphere = genera un vector3 aleatorio con un rango entre 0 y 1
        rb.AddTorque(UnityEngine.Random.insideUnitSphere*3f, ForceMode.Impulse);
        this.enabled = false;
    }

    Vector3 GetWorldPositionFromTouch(Vector2 posPantalla)
    {
        if(raycastManager != null && raycastManager.Raycast(posPantalla, hits, TrackableType.PlaneWithinPolygon))
        {
            Vector3 planePos = hits[0].pose.position;

            return planePos + Vector3.up * 0.1f;
        }

        Ray ray = arCamera.ScreenPointToRay(posPantalla);
        return ray.GetPoint(distanciaSeparacion);
    }

}
