using UnityEngine;

public class Target : MonoBehaviour
{
    public ARGameManagerTarea gameManagerTarea;

    public int hitValue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManagerTarea = GameObject.FindFirstObjectByType<ARGameManagerTarea>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Bullet"))
        {
            Debug.Log("Entra al trigger");
            
            gameManagerTarea.CountCollisions(hitValue);
            gameManagerTarea.DestroyBullet();
        }    
    } 
}
