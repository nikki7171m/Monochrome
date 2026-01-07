using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class popBGController : MonoBehaviour
{
    [SerializeField] private float speed;

    private Rigidbody2D rg2d;

    // Start is called before the first frame update
    void Start()
    {
        rg2d = GetComponent<Rigidbody2D>();


    }

    void Update()
    {
        rg2d.velocity = Vector2.left * speed * Time.deltaTime;
    }
}
