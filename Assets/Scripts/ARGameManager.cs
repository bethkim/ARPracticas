using UnityEngine;

/// <summary>
/// Gestiona la creación, reaparición y destrucción de objetos lanzables en la escena AR.
/// Se encarga de instanciar los prefabs en posiciones relativas a la cámara.
/// </summary>
public class ARGameManager : MonoBehaviour
{
    [Header("Objeto Lanzable")]

    /// <summary>
    /// Prefab del objeto lanzable que se instanciará en la escena.
    /// </summary>
    public GameObject prefabLanzable;

    /// <summary>
    /// Desplazamiento de posición relativo a la cámara donde aparecerá el objeto lanzable.
    /// </summary>
    public Vector3 spawnOffset = new Vector3(0f, 0f, -0.4f);

    /// <summary>
    /// Referencia a la cámara principal de la escena AR.
    /// </summary>
    private Camera arCamera;

    /// <summary>
    /// Referencia al objeto lanzable actualmente activo en la escena.
    /// </summary>
    private GameObject actualLanzable;

    /// <summary>
    /// Obtiene la cámara principal al iniciar la escena.
    /// </summary>
    void Start()
    {
        arCamera = Camera.main;
    }

    /// <summary>
    /// Crea un nuevo objeto lanzable en una posición frente a la cámara.
    /// Si ya existe uno, lo destruye primero.
    /// </summary>
    public void SpawnThrowable()
    {
        if (actualLanzable != null)
        {
            Destroy(actualLanzable);
        }
        //
        Vector3 spawnPosition = arCamera.transform.position + arCamera.transform.TransformDirection(spawnOffset);

        actualLanzable = Instantiate(prefabLanzable, spawnPosition, Quaternion.identity, arCamera.transform.transform );
    }

    /// <summary>
    /// Reaparece el objeto lanzable llamando a SpawnThrowable.
    /// </summary>
    public void RespawnLanzable()
    {
        SpawnThrowable();
    }

    /// <summary>
    /// Destruye el objeto lanzable actual y limpia su referencia.
    /// </summary>
    public void DestroyThrowable()
    {
        if (actualLanzable != null)
        {
            Destroy(actualLanzable);
            actualLanzable = null;
        }
    }
}
