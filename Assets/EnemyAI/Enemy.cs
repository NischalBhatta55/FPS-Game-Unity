using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public static event Action<Enemy> OnEnemyDied;

    public int enemyHP = 100;
    public GameObject projectile;
    public Transform projectilePoint;

    public Animator animator;

    private bool isDead = false;

    public void Shoot()
    {
        Rigidbody rb = Instantiate(projectile, projectilePoint.position, Quaternion.identity).GetComponent<Rigidbody>();
        rb.AddForce(transform.forward * 30f, ForceMode.Impulse);
        rb.AddForce(transform.up * 7, ForceMode.Impulse);
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        enemyHP -= damageAmount;
        if(enemyHP <= 0)
        {
            Die();
        }
        else
        {
            if (animator) animator.SetTrigger("damage");
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (animator) animator.SetTrigger("death");

        var col = GetComponent<Collider>();
        if (col) col.enabled = false;

        OnEnemyDied?.Invoke(this);

        // Adjust delay to match your death animation length
        Destroy(gameObject, 3f);
    }
}
