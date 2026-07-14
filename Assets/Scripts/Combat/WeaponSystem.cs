using UnityEngine;

public class WeaponSystem : MonoBehaviour
{
    public GameObject bladePrefab;
    public float bladeSpeed = 50f;
    public float bladeDamage = 25f;
    public float fireRate = 0.5f;
    public Transform firePoint;
    
    private float lastFireTime = 0f;

    void Update()
    {
        if (Input.GetMouseButton(1))
        {
            if (Time.time - lastFireTime >= fireRate)
            {
                Fire();
                lastFireTime = Time.time;
            }
        }
    }

    void Fire()
    {
        GameObject blade = Instantiate(bladePrefab, firePoint.position, firePoint.rotation);
        Rigidbody bladeRb = blade.GetComponent<Rigidbody>();
        bladeRb.velocity = firePoint.forward * bladeSpeed;
        
        Blade bladeScript = blade.GetComponent<Blade>();
        bladeScript.damage = bladeDamage;
        
        Destroy(blade, 5f);
    }
}
