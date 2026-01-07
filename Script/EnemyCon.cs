using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCon : MonoBehaviour
{
    [SerializeField] private int hp;
    [SerializeField] private int damage;

    Rigidbody2D rb2d;
    public float speed;

    void Start()
    {
        rb2d = transform.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Bullet"))
        {
            // hp -= other.gameObject.GetComponents<Bullet>().GetDamage();

            if (hp <= 0)
            {
                Die();
            }
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
    public int GetDamage()
    {
        return damage;
    }
}
