using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class PlayerControls : MonoBehaviour
{
    private Rigidbody2D rb;
    private InputManager inputManager;
    public float speed;
    private Vector2 moveDir;
    private Vector2 movement;
    public GameObject bulletprefab;
    private float cooldown;
    public AudioClip shootSound;
    private AudioSource audioSource;
    public AudioClip deathSound;
    public GameObject explosionEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        inputManager = GetComponent<InputManager>();
        cooldown = 0;
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        moveDir = inputManager.MoveInput.normalized;

        if(cooldown >= 0)
        {
            cooldown -= Time.deltaTime * 60;
            //Debug.Log(cooldown);
        }
    }

    /// <summary>
    /// This function is called every fixed framerate frame, if the MonoBehaviour is enabled.
    /// </summary>
    void FixedUpdate()
    {
        movement = moveDir * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);

        if (inputManager.ShootPressed && cooldown <= 0)
        {
            Instantiate(bulletprefab, transform.position, transform.rotation);
            cooldown = 100;
            audioSource.PlayOneShot(shootSound, 1.0f);
        }
    }

    void OnTriggerEnter2D(Collider2D collisionObj)
    {
        if (collisionObj.CompareTag("EnemyBullet"))
        {
            AudioSource.PlayClipAtPoint(deathSound, new Vector3(transform.position.x, transform.position.y, -10), 1.0f);
            Instantiate(explosionEffect, transform.position, transform.rotation);
            Destroy(collisionObj.gameObject);
            Destroy(gameObject);
            GameStateScript.PlayerHit();
            GameStateScript.IsGameOver();
        }
    }
}
