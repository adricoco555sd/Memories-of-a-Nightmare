using UnityEngine;

public class Player : MonoBehaviour
{
    public Sprite[] sprites;
    public Sprite deadSprite;               // Sprite único al chocar (NO lo metas en "sprites")
    public float strength = 5f;
    public float gravity = -9.81f;
    public float tilt = 5f;

    [Header("Sonidos")]
    public AudioClip flySound;              // Suena cada vez que cambia el sprite
    public AudioClip hitSound;              // Sonido al chocar con un obstáculo
    public AudioClip scoreSound;            // Sonido al pasar entre los obstáculos
    [Range(0f, 1f)] public float scoreVolume = 1f;
    [Range(0f, 1f)] public float flyVolume = 0.5f;
    [Range(0f, 1f)] public float hitVolume = 1f;
    [Range(0.3f, 2f)] public float flyPitch = 1f;   // 1 = normal, menos = más lento y grave

    private SpriteRenderer spriteRenderer;
    private Vector3 direction;
    private int spriteIndex;
    private bool isDead;

    // Dos fuentes separadas para que cortar el aleteo no corte el sonido del golpe
    private AudioSource flySource;
    private AudioSource sfxSource;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        flySource = gameObject.AddComponent<AudioSource>();
        flySource.loop = false;
        flySource.playOnAwake = false;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
    }

    private void Start()
    {
        InvokeRepeating(nameof(AnimateSprite), 0.15f, 0.15f);
    }

    private void OnEnable()
    {
        Vector3 position = transform.position;
        position.y = 0f;
        transform.position = position;
        direction = Vector3.zero;

        // Al empezar una nueva partida vuelve a la animación normal
        isDead = false;
        spriteIndex = 0;
        if (spriteRenderer != null && sprites.Length > 0) {
            spriteRenderer.sprite = sprites[0];
        }
    }

    private void OnDisable()
    {
        // Al desactivar el jugador (game over), se corta cualquier aleteo que esté sonando
        if (flySource != null) {
            flySource.Stop();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) {
            direction = Vector3.up * strength;
        }

        // Apply gravity and update the position
        direction.y += gravity * Time.deltaTime;
        transform.position += direction * Time.deltaTime;
    }

    private void AnimateSprite()
    {
        // Si ha chocado, se queda con el sprite de muerte
        if (isDead) {
            return;
        }

        spriteIndex++;

        if (spriteIndex >= sprites.Length) {
            spriteIndex = 0;
            
            // Un aleteo por cada cambio de sprite, solo mientras se está jugando
            if (enabled && flySound != null) {
                flySource.pitch = flyPitch;
                flySource.PlayOneShot(flySound, flyVolume);
            }
        }

        if (spriteIndex < sprites.Length && spriteIndex >= 0) {
            spriteRenderer.sprite = sprites[spriteIndex];
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Obstacle")) {
            if (isDead) {
                return;
            }
            isDead = true;

            if (deadSprite != null) {
                spriteRenderer.sprite = deadSprite;
            }

            flySource.Stop();

            if (hitSound != null) {
                sfxSource.PlayOneShot(hitSound, hitVolume);
            }

            GameManager.Instance.GameOver();
        } else if (other.gameObject.CompareTag("Scoring")) {
            if (isDead) {
                return;
            }

            if (scoreSound != null) {
                sfxSource.PlayOneShot(scoreSound, scoreVolume);
            }

            GameManager.Instance.IncreaseScore();
        }
    }

}