using UnityEngine;
using UnityEngine.XR.ARFoundation;
using System.Collections;
using UnityEditor;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;
using UnityEngine.UI;

public class ARPlacementObjectZ : MonoBehaviour
{
    [Header("AR Components")] public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;

    [Header("Indicador")] public GameObject indicatorPrefab;

    [Header("prefab para colocar")] public GameObject prefab;

    [Header("GameManager")]
    public ARGameManagerTarea gameManagerTarea;

    [Header("UI")]
    public GameObject btnPlaceObject;

    //AR activity buttons
    public GameObject btnRefresh;
    public GameObject btnShot;
    public GameObject targetImage;
    public GameObject textCounter;
    public GameObject detectionPlanesText;

    //Private Variables
    private GameObject indicator;
    private GameObject model;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private bool detectedPlanes = false;
    private bool setedModel = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        btnRefresh.SetActive(false);
        btnShot.SetActive(false);
        targetImage.SetActive(false);
        textCounter.SetActive(false);
        btnPlaceObject.SetActive(false);
        detectionPlanesText.SetActive(false);

        indicator = Instantiate(indicatorPrefab);
        indicator.SetActive(false);

        planeManager.planesChanged += OnPlanesChanged;
    }

    void OnPlanesChanged(ARPlanesChangedEventArgs eventArgs)
    {
        if(eventArgs.added.Count > 0)
        detectedPlanes = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(setedModel) return;
        if(!detectedPlanes)return;

        Vector2 screenCenter = new Vector2(Screen.width/2, Screen.height/2);

        if(raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            indicator.SetActive(true);
            indicator.transform.position = hitPose.position;
            indicator.transform.rotation = Quaternion.Euler(0f, hitPose.rotation.eulerAngles.y, 0f);

            btnPlaceObject.SetActive(true);
        }
        else
        {
            indicator.SetActive(false);
            btnPlaceObject.SetActive(false);
        }
    }

    public void PlaceModel()
    {
        if(indicator.activeSelf == false) return;

        Vector3 spawnPos = indicator.transform.position;

        Quaternion spawnRot = Quaternion.Euler(0f, 0f, 0f);

        model = Instantiate(prefab, spawnPos, spawnRot);
        
        DesactivarPlanos();
        
        setedModel = true;

        if(btnShot != null) btnShot.SetActive(true);
        if(btnRefresh != null) btnRefresh.SetActive(true);
        if(targetImage != null) targetImage.SetActive(true);
        if(textCounter != null) textCounter.SetActive(true);
    }

    private void DesactivarPlanos()
    {
        foreach (var plano in planeManager.trackables)
        {
            plano.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if(planeManager != null)
        {
            planeManager.planesChanged -= OnPlanesChanged;
        }
    }

    public void ResetScene()
    {
        if(model != null)
        {
            Destroy(model);
        }

        if(gameManagerTarea != null)
        {
            gameManagerTarea.DestroyBullet();
            gameManagerTarea.ResetCounter();
            gameManagerTarea.UpdateCounterText();
        }

        foreach(var plano in planeManager.trackables)
        {
            plano.gameObject.SetActive(true);
        }

        setedModel = false;
        
        if(indicator != null) indicator.SetActive(false);
        if(btnPlaceObject != null) btnPlaceObject.SetActive(false);
        if(btnShot != null) btnShot.SetActive(false);
        if(btnRefresh != null) btnRefresh.SetActive(false);
        if(targetImage != null) targetImage.SetActive(false);
        if(textCounter != null) textCounter.SetActive(false);

        Debug.Log("Escena reiniciada");
    }
}
