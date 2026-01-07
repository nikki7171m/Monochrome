using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float jumpForce;
    public int extraJump;
    public int extraJumpMax;

    public bool isGrounded;
    public Transform groundCheck;
    public float checkRadius;
    public LayerMask whatIsGround;

    Rigidbody2D rb2d;
    Animator anim;

    public float speed;

    //sound
    public AudioClip fxGetCoin, fxDamage;
    
    private AudioSource footstep;

    //UI
    static public int score;
    public Text txtscore;
    public int hp;
    public Slider sliderHP;

    void Start()
    {
        rb2d = transform.GetComponent<Rigidbody2D>();

        score = 0;
        sliderHP.minValue = 0;
        sliderHP.maxValue = hp;
        sliderHP.value = hp;

        rb2d = GetComponent<Rigidbody2D>();
        extraJump = extraJumpMax;
        anim = GetComponent<Animator>();
        footstep = GetComponent<AudioSource>();
        

        

        UpdateUI();
    }

    void Update()
    {
        
        txtscore.text = "Score : " + score;

        transform.position += Vector3.right * speed * Time.deltaTime;

        Jump();
    }

    void Jump()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, whatIsGround);

        if (isGrounded == true)
        {
            extraJump = extraJumpMax;            
        }
        if (extraJump == extraJumpMax)
        {
            anim.SetBool("isRunning", true);
        }
        if (Input.GetKeyDown(KeyCode.Space) && extraJump > 0 )
        {
            anim.SetBool("isRunning", false);
            anim.SetTrigger("isJumping");
            rb2d.velocity = Vector2.up * jumpForce;
            extraJump--;         
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            AudioSource.PlayClipAtPoint(fxDamage, transform.position);
            hp -= other.gameObject.GetComponent<EnemyCon>().GetDamage();
            UpdateUI();
            if (hp <= 0)
            {
                Die();
            }
        }
        else if (other.gameObject.CompareTag("Coin"))
        {
            AudioSource.PlayClipAtPoint(fxGetCoin, transform.position);
            score += other.gameObject.GetComponent<Coin>().GetScore();
            UpdateUI();
        }
    }/// OnTriggerEnter2D

    void Die()
    {
        Destroy(gameObject);

        SceneManager.LoadScene("LastScore");
    }/// Die

    void UpdateUI()
    {
        txtscore.text = "Score : " + score.ToString();
        sliderHP.value = hp;
    }///UpdateUI

    private void footStep()
    {
        footstep.Play();
    }

}
