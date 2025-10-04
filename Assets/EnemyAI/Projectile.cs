using System.Collections;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public GameObject impactEffect;
    public float radius = 3;
    public int damageAmount = 15;
    private void OnCollisionEnter(Collision collision)
    {
        FindObjectOfType<AudioManager>().Play("Explosion");
        GameObject impact  = Instantiate(impactEffect, transform.position, Quaternion.identity);
        Destroy(impact, 2);
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius);
        foreach (Collider nearbyObject in colliders)
        {
            // First try to find PlayerManager on the hit object or its parents
            var pm = nearbyObject.GetComponentInParent<PlayerManager>();

            // If not found but this collider looks like the player, fall back to scene lookup
            if (pm == null && (nearbyObject.CompareTag("Player") || nearbyObject.name.Contains("Player")))
            {
                pm = FindObjectOfType<PlayerManager>();
            }

            if (pm != null)
            {
                Debug.Log($"[Projectile] Damaging player for {damageAmount} at {transform.position} via {nearbyObject.name}");
                StartCoroutine(pm.TakeDamage(damageAmount));
            }
        }
        this.enabled = false;
        Destroy(gameObject);
    }
}
