using UnityEngine;

public class Blade : MonoBehaviour
{
    public float damage = 25f;
    private bool hasHit = false;

    void OnTriggerEnter(Collider collision)
    {
        if (hasHit) return;
        
        TitanController titan = collision.GetComponent<TitanController>();
        if (titan != null)
        {
            titan.TakeDamage(damage);
            hasHit = true;
            Destroy(gameObject);
        }
    }
}
