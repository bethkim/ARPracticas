using UnityEngine;
using TMPro;
using System;
public class ARGameManagerTarea : MonoBehaviour
{
    public GameObject throwablePrefab;
    public TextMeshProUGUI counterText;
    public float bulletForce = 20f;

    private Camera arCamera;
    private int counter = 0;
    private GameObject currentThrowable;

    void Start()
    {
        arCamera = Camera.main;
        if(counterText != null)
        counterText.text = "Daño al zombie: 0";
    }

    public void CountCollisions(int hitValue)
    {
        counter = counter + hitValue;
        Debug.Log($"Counter: {counter}");
        UpdateCounterText();
    }

    public void UpdateCounterText()
    {
        if(counterText != null)
        counterText.text = $"Daño al zombie: {counter.ToString()}";
    }

    public void ResetCounter()
    {
        counter = 0;
    }

    public void SpawnBullet()
    {
        if (currentThrowable != null)
        {
            DestroyBullet();
        }

        Ray ray = arCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, -0.5f));


        Vector3 spawnPosition = ray.origin;
        Debug.Log($"spawnPosition: {spawnPosition}");

        currentThrowable = Instantiate(throwablePrefab, spawnPosition, Quaternion.identity);

        Rigidbody rb = currentThrowable.GetComponent<Rigidbody>();

        rb.linearVelocity = ray.direction * bulletForce;
    }

    public void DestroyBullet()
    {
        Destroy(currentThrowable);
        currentThrowable = null;
    }
}
