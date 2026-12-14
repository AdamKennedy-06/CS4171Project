using UnityEngine;

public class FireButton : Interactable
{
    public GameObject projectilePrefab;   
    public Transform firePoint;
    public float speed = 20f;
    public float cooldown = 0.5f;
    public Transform[] ignoreRoots;       

    float nextFire;

    void Awake() { prompt = "Tap Use to fire"; }

    public override void Interact()
    {
        if (Time.time < nextFire) return;
        nextFire = Time.time + cooldown;

        Quaternion rot = Quaternion.LookRotation(firePoint.forward) * Quaternion.Euler(90f, 0f, 0f);
        GameObject p = Instantiate(projectilePrefab, firePoint.position, rot);

        
        Collider[] mine = p.GetComponentsInChildren<Collider>();
        foreach (Transform root in ignoreRoots)
        {
            if (root == null) continue;
            foreach (Collider other in root.GetComponentsInChildren<Collider>())
                foreach (Collider c in mine)
                    Physics.IgnoreCollision(c, other);
        }

        p.GetComponent<Rigidbody>().AddForce(firePoint.forward * speed, ForceMode.VelocityChange);
        Destroy(p, 5f);  
    }
}