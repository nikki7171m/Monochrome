using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CleanupPopBG2 : MonoBehaviour
{
    public PopBGSpawner2 popbgSpawner;

    [SerializeField] private float speed;

    private Rigidbody2D rb2d;

    void Start()
    {
        rb2d = transform.GetComponent<Rigidbody2D>();


    }

    void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("popBG2"))
        {
            Destroy(other.gameObject);
            popbgSpawner.GenerateBG();
        }
    }

}
