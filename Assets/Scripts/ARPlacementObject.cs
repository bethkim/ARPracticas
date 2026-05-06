using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

/// <summary>
/// Controla la colocación de un modelo 3D en superficies AR detectadas.
/// Muestra un indicador visual sobre el plano y permite al usuario confirmar la posición.
/// </summary>
public class ARPlacementObject : MonoBehaviour
{
    [Header("Componentes AR")]

    /// <summary>
    /// Componente que realiza raycasts para detectar superficies AR.
    /// </summary>
    public ARRaycastManager raycastManager;

    /// <summary>
    /// Componente que gestiona la detección y visualización de planos AR.
    /// </summary>
    public ARPlaneManager planeManager;

    [Header ("Indicador Visual")]

    /// <summary>
    /// Prefab del indicador visual que muestra dónde se colocará el modelo.
    /// </summary>
    public GameObject indicadorPrefab;

    [Header ("Modelos 3D")]

    /// <summary>
    /// Prefab del modelo 3D que se instanciará en la escena.
    /// </summary>
    public GameObject Modelo3D;

    [Header("UI")]

    /// <summary>
    /// Botón de la interfaz para confirmar la colocación del modelo.
    /// </summary>
    public GameObject botonColocar;

    /// <summary>
    /// Botón de la interfaz para reiniciar la escena.
    /// </summary>
    public GameObject botonReset;

    [Header("GameManager")]

    /// <summary>
    /// Referencia al manager del juego AR.
    /// </summary>
    public ARGameManager gameManager;

    /* Variables Privadas */

    /// <summary>
    /// Instancia del indicador visual en la escena.
    /// </summary>
    private GameObject indicador;

    /// <summary>
    /// Instancia del modelo 3D colocado en la escena.
    /// </summary>
    private GameObject modelo;

    /// <summary>
    /// Lista que almacena los resultados de los raycasts realizados.
    /// </summary>
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    /// <summary>
    /// Indica si se han detectado planos AR disponibles.
    /// </summary>
    private bool planosDetectados = false;

    /// <summary>
    /// Indica si el modelo 3D ya fue colocado en la escena.
    /// </summary>
    private bool modeloColocado = false;

    /// <summary>
    /// Crea el indicador visual y suscribe al evento de detección de planos.
    /// </summary>
    void Start()
    {
        indicador = Instantiate(indicadorPrefab);
        indicador.SetActive(false);
        planeManager.planesChanged += OnPlanesChanged; 
    }

    /// <summary>
    /// Se ejecuta cuando cambian los planos detectados. Marca que se encontraron planos disponibles.
    /// </summary>
    /// <param name="args">Información sobre los planos añadidos, eliminados o actualizados.</param>
    void OnPlanesChanged(ARPlanesChangedEventArgs args)
    {
        if (args.added.Count > 0)
        planosDetectados = true;
    }

    /// <summary>
    /// Actualiza la posición del indicador visual sobre el plano detectado en cada frame.
    /// </summary>
    void Update()
    {
        if (modeloColocado == true) return;
        if (planosDetectados == false) return;

        Vector2 screenCenter = new Vector2(Screen.width/2, Screen.height/2);
        if (raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            indicador.SetActive(true);
            indicador.transform.position = hitPose.position;
            indicador.transform.rotation = Quaternion.Euler(0f, hitPose.rotation.eulerAngles.y, 0f);
        }
        else
        {
            indicador.SetActive(false);
        }
    }

    /// <summary>
    /// Coloca el modelo 3D en la posición actual del indicador, desactiva los planos
    /// y notifica al gameManager para generar el objeto lanzable.
    /// </summary>
    public void PlaceModel()
    {
        if (indicador.activeSelf == false)return;
        /* un IF pero resumido, cuando se cumple el primer valor es true y de lo contrario es un false

        planosDetectados = 1>0?true:false;*/

        Vector3 spawnPos = indicador.transform.position;
        Quaternion spawnRot = Quaternion.Euler(0f, 180f, 0f);

        modelo = Instantiate(Modelo3D, spawnPos, spawnRot);

        indicador.SetActive(false);

        DesactivarPlanos();

        modeloColocado = true;
        if(botonColocar != null)
        {
            botonColocar.SetActive(false);
        }

        if (gameManager != null)
        {
            gameManager.SpawnThrowable();
        }

        if (botonReset != null)
        {
            botonReset.SetActive(true);
        }
    }

    /// <summary>
    /// Desactiva la visualización de los planos detectados y deshabilita el planeManager.
    /// </summary>
    private void DesactivarPlanos()
    {
        foreach (var plano in planeManager.trackables)
        {
            plano.gameObject.SetActive(false);
        }
        planeManager.enabled = false;
    }

    /// <summary>
    /// Reinicia la escena a su estado inicial: elimina el modelo,
    /// reactiva los planos y restablece las variables de estado.
    /// </summary>
    public void ResetScene()
    {
        if(modelo != null)
        {
            
        }

        if (gameManager != null)
        {
            gameManager.DestroyThrowable();
        }

        planeManager.enabled = true;
        planeManager.planesChanged += OnPlanesChanged;

        foreach (var plano in planeManager.trackables)
            plano.gameObject.SetActive(true);
        
        planosDetectados = true;
        modeloColocado = false;

        indicador.SetActive(true);

        if (botonColocar != null)
        {
            botonColocar.SetActive(true);
        }

        if (botonReset != null)
        {
            botonReset.SetActive(true);
        }
    }
}
