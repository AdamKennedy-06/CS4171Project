using UnityEngine;

public class MovingTarget : MonoBehaviour
{
    public Vector3 moveOffset = new Vector3(0, 0, 1.5f);  
    public float speed = 1.5f;
    public string keyId = "Room2Key";                    

    Vector3 startPos;

    void Start() { startPos = transform.position; }

    void Update()
    {
        
        transform.position = startPos + moveOffset * Mathf.Sin(Time.time * speed);
    }

    void OnCollisionEnter(Collision other)
    {
        if (!other.gameObject.CompareTag("Projectile")) return;

        Destroy(other.gameObject);               
        PlayerInventory.Add(keyId);             
        MessageDisplay.Show("Target hit! You got the key.");

        Destroy(gameObject);                    
    }
}