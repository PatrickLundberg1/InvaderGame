using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public AudioClip deathSound;
    public GameObject explosionEffect;
    public float speed = 2.0f; // Speed of enemy movement
    public float moveduration = 1.0f; // Time in seconds for each movement phase
    public float currentMoveTime = 0.0f; // Timer to track movement duration, public if on a different position
    private int moveDirection = 1; // 1 for right, -1 for left
    private AudioSource audioSource;
    private Rigidbody2D rb;
    public GameObject bulletprefab;
    public AudioClip shootSound;
    private float shootCooldown = 0.0f;
    public bool canShoot = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody2D>();
        GameStateScript.EnemySpawned();
    }

    // Update is called once per frame
    void Update()
    {
        currentMoveTime += Time.deltaTime;
        if (currentMoveTime >= moveduration)
        {
            moveDirection *= -1; // Reverse direction
            currentMoveTime = 0.0f; // Reset timer
        }
    }

    void FixedUpdate()
    {
        Vector2 rbposition = rb.position;
        rbposition.x += moveDirection * speed * Time.fixedDeltaTime;
        rb.MovePosition(rbposition);

        if (canShoot)
        {
            shootCooldown -= Time.deltaTime;
            if (shootCooldown <= 0.0f)
            {
                Instantiate(bulletprefab, transform.position, transform.rotation);
                shootCooldown = 2.0f; // Cooldown of 2 seconds between shots
                audioSource.PlayOneShot(shootSound, 1.0f);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collisionObj)
    {
        if (collisionObj.CompareTag("Bullet"))
        {
            AudioSource.PlayClipAtPoint(deathSound, new Vector3(transform.position.x, transform.position.y, -10), 1.0f);
            Instantiate(explosionEffect, transform.position, transform.rotation);
            Destroy(collisionObj.gameObject);
            Destroy(gameObject);
            GameStateScript.EnemyDefeated();
            GameStateScript.IsGameOver();
        }
    }
}
