using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using TMPro;

/// <summary>
/// Controlador de colocación de objetos en Realidad Aumentada.
/// Permite instanciar prefabs sobre superficies detectadas mediante AR Raycast,
/// cambiar el material de los objetos al tocarlos y eliminarlos al alcanzar el límite máximo.
/// </summary>
public class ARPlacementController : MonoBehaviour
{
    [Header("AR y UI")]

    /// <summary>
    /// Componente que realiza raycasts para detectar superficies AR.
    /// </summary>
    public ARRaycastManager raycastManager;

    /// <summary>
    /// Texto de la interfaz que muestra mensajes al usuario.
    /// </summary>
    public TextMeshProUGUI message;

    [Header("Modelos 3D")]
    [Tooltip("Asigna 3 modelos en el Inspector. Índice 0: Clics 1-2 | Índice 1: Clics 3-4 | Índice 2: Clic 5")]

    /// <summary>
    /// Arreglo de prefabs que se instanciarán según el contador de objetos colocados.
    /// </summary>
    public GameObject[] placementPrefabs;

    [Header("Materiales")]

    /// <summary>
    /// Material original que tienen los objetos al ser creados.
    /// </summary>
    public Material originalMaterial;

    /// <summary>
    /// Material alternativo que se aplica al tocar un objeto existente.
    /// </summary>
    public Material newMaterial;

    // Variables privadas

    /// <summary>
    /// Lista que almacena los resultados de los raycasts realizados.
    /// </summary>
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    /// <summary>
    /// Lista que lleva registro de todos los objetos creados en la escena.
    /// </summary>
    private List<GameObject> spawnObjectsInScene = new List<GameObject>();

    /// <summary>
    /// Último objeto que fue instanciado en la escena.
    /// </summary>
    private GameObject spawnedObject;

    /// <summary>
    /// Contador de objetos que se han creado en la escena.
    /// </summary>
    private int counterSpawn;

    /// <summary>
    /// Muestra un mensaje inicial al usuario cuando comienza la escena.
    /// </summary>
    private void Start()
    {
        SetMessage("Presiona la pantalla.");
    }

    /// <summary>
    /// Procesa la entrada del usuario en cada frame: detecta toques, cambia materiales
    /// en objetos existentes o crea nuevos objetos sobre superficies AR detectadas.
    /// </summary>
    private void Update()
    {
        // 1. Obtener la entrada del usuario (Touch o Mouse)
        Vector2 inputPosition = GetInputPosition(out bool wasPressed);

        // Si nadie presionó nada, salimos
        if (!wasPressed) return;

        Ray ray = Camera.main.ScreenPointToRay(inputPosition);

        // Prioridad 1: Objetos físicos en la escena (Cambiar Material)
        if (Physics.Raycast(ray, out RaycastHit physicsHit))
        {
            if (physicsHit.collider.gameObject.CompareTag("spawnObject"))
            {
                ChangeMaterial(physicsHit.collider.gameObject);
                return; // Bloqueamos el spawn si tocamos un objeto existente
            }
        }

        // Prioridad 2: AR Raycast para detectar planos y spawnear
        if (raycastManager.Raycast(inputPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            if (spawnedObject == null)
            {
                SetMessage(string.Empty);
            }

            // Si ya llegamos a 5 objetos y hacemos un nuevo clic, destruimos todo
            if (counterSpawn >= 5)
            {
                DestroyObject(spawnObjectsInScene);
                counterSpawn = 0;
                SetMessage("Presiona la pantalla.");
            }
            else
            {
                // --- LÓGICA DE SELECCIÓN DE MODELOS ---
                int prefabIndex = 0; 

                if (counterSpawn == 0 || counterSpawn == 1) // Clics 1 y 2
                {
                    prefabIndex = 0;
                }
                else if (counterSpawn == 2 || counterSpawn == 3) // Clics 3 y 4
                {
                    prefabIndex = 1;
                }
                else if (counterSpawn == 4) // Clic 5
                {
                    prefabIndex = 2;
                }

                // Validación de seguridad para evitar errores si olvidas asignar modelos en el Inspector
                if (placementPrefabs.Length > prefabIndex && placementPrefabs[prefabIndex] != null)
                {
                    spawnedObject = Instantiate(placementPrefabs[prefabIndex], hitPose.position, hitPose.rotation);
                    spawnObjectsInScene.Add(spawnedObject);
                    counterSpawn++;
                }
                else
                {
                    Debug.LogWarning($"Falta asignar un modelo en el índice {prefabIndex} del arreglo placementPrefabs.");
                }
            }
        }
    }

    /// <summary>
    /// Cambia el material del objeto evaluando cuál tiene puesto actualmente.
    /// </summary>
    /// <param name="obj">Objeto al que se le cambiará el material.</param>
    private void ChangeMaterial(GameObject obj)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null)
        {
            // Verificamos si el material actual es el original (usamos sharedMaterial.name para evitar fallos de instancia)
            if (renderer.sharedMaterial.name.Contains(originalMaterial.name))
            {
                renderer.material = newMaterial;
            }
            else
            {
                renderer.material = originalMaterial;
            }
        }
    }

    /// <summary>
    /// Actualiza el texto del mensaje mostrado en la interfaz.
    /// </summary>
    /// <param name="newMessage">Nuevo mensaje que se mostrará al usuario.</param>
    private void SetMessage(string newMessage)
    {
        if (message != null)
        {
            message.text = newMessage;
        }
    }

    /// <summary>
    /// Destruye todos los objetos de una lista y limpia la lista.
    /// </summary>
    /// <param name="objectList">Lista de objetos a destruir.</param>
    private void DestroyObject(List<GameObject> objectList)
    {
        foreach (GameObject obj in objectList)
        {
            Destroy(obj);
        }
        objectList.Clear();
    }

    /// <summary>
    /// Obtiene la posición del click o toque compatible con el New Input System.
    /// </summary>
    /// <param name="pressed">Devuelve true si se detectó una pulsación en este frame.</param>
    /// <returns>Posición en pantalla del toque o clic del ratón.</returns>
    private Vector2 GetInputPosition(out bool pressed)
    {
        pressed = false;

        // Soporte para Touch
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            pressed = true;
            return Touchscreen.current.primaryTouch.position.ReadValue();
        }
        
        // Soporte para Ratón en PC/Editor
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            pressed = true;
            return Mouse.current.position.ReadValue();
        }
        
        return Vector2.zero;
    }
}
