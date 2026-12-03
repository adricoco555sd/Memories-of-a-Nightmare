using System.Collections.Generic;
using CEVideojocs.Bloc2;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class Snake : MonoBehaviour
{
    public Transform segmentPrefab;
    public Vector2Int direction = Vector2Int.right;
    public float speed = 10f;
    public float speedMultiplier = 1f;
    public int initialSize = 4;
    public bool moveThroughWalls = false;

    [Header("Sprites de la cabeza")]
    public Sprite headUp;
    public Sprite headDown;
    public Sprite headLeft;
    public Sprite headRight;

    [Header("Sonidos")]
    public AudioClip sonidoFondo;      // Ruido constante durante la partida
    public AudioClip sonidoComer;      // Ruido al comerse una fruta
    public AudioClip sonidoMorir;      // Ruido al chocarse (morir)
    [Range(0f, 1f)] public float volumenFondo = 0.5f;
    [Range(0f, 1f)] public float volumenComer = 1f;
    [Range(0f, 1f)] public float volumenMorir = 1f;

    [Tooltip("Cada cuántos segundos se repite el ruido de fondo. Más pequeño = más rápido.")]
    [Min(0.05f)] public float intervaloFondo = 0.25f;

    private readonly List<Transform> segments = new List<Transform>();
    private Vector2Int input;
    private float nextUpdate;
    private SpriteRenderer spriteRenderer;
    private Quaternion headRotation = Quaternion.identity;

    private AudioSource audioFondo;    // Reproduce el sonido constante
    private AudioSource audioEfectos;  // Reproduce los efectos puntuales
    private float siguienteFondo;      // Momento en que vuelve a sonar el fondo

    [Tooltip("Segundos tras morir en los que no se puede volver a morir (evita que el sonido se repita).")]
    public float tiempoInmunidad = 0.3f;
    private float inmuneHasta;         // Hasta cuándo se ignoran los choques

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Creamos dos AudioSource: uno para el fondo y otro para los efectos,
        // así el efecto de comer no corta el sonido constante.
        audioFondo = gameObject.AddComponent<AudioSource>();
        audioFondo.clip = sonidoFondo;
        audioFondo.loop = false;       // Lo repetimos nosotros desde Update()
        audioFondo.playOnAwake = false;
        audioFondo.volume = volumenFondo;

        audioEfectos = gameObject.AddComponent<AudioSource>();
        audioEfectos.loop = false;
        audioEfectos.playOnAwake = false;
    }

    private void Start()
    {
        ResetState();
        siguienteFondo = Time.time;
    }

    private void Update()
    {
        // Ruido de fondo: vuelve a empezar cada "intervaloFondo" segundos
        if (sonidoFondo != null && Time.time >= siguienteFondo)
        {
            audioFondo.Stop();
            audioFondo.Play();
            siguienteFondo = Time.time + intervaloFondo;
        }

        // Only allow turning up or down while moving in the x-axis
        if (direction.x != 0f)
        {
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) {
                input = Vector2Int.up;

            } else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) {
                input = Vector2Int.down;

            }
        }
        // Only allow turning left or right while moving in the y-axis
        else if (direction.y != 0f)
        {
            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) {
                input = Vector2Int.right;

            } else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) {
                input = Vector2Int.left;

            }
        }
    }

    private void FixedUpdate()
    {
        if (Time.time < nextUpdate) {
            return;
        }

        if (input != Vector2Int.zero) {
            direction = input;
        }

        UpdateHeadSprite();

        for (int i = segments.Count - 1; i > 0; i--) {
            segments[i].position = segments[i - 1].position;

            segments[i].rotation = (i == 1) ? headRotation : segments[i - 1].rotation;
        }

        headRotation = GetRotation(direction);

        int x = Mathf.RoundToInt(transform.position.x) + direction.x;
        int y = Mathf.RoundToInt(transform.position.y) + direction.y;
        transform.position = new Vector2(x, y);

        nextUpdate = Time.time + (1f / (speed * speedMultiplier));
    }

    private void UpdateHeadSprite()
    {
        if (direction == Vector2Int.up) {
            spriteRenderer.sprite = headUp;
        } else if (direction == Vector2Int.down) {
            spriteRenderer.sprite = headDown;
        } else if (direction == Vector2Int.left) {
            spriteRenderer.sprite = headLeft;
        } else if (direction == Vector2Int.right) {
            spriteRenderer.sprite = headRight;
        }
    }

    private Quaternion GetRotation(Vector2Int dir)
    {
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        return Quaternion.Euler(0f, 0f, angle);
    }

    public void Grow()
    {
        Transform segment = Instantiate(segmentPrefab);
        Transform last = segments[segments.Count - 1];
        segment.position = last.position;
        segment.rotation = (segments.Count == 1) ? headRotation : last.rotation;
        segments.Add(segment);
    }

    public void ResetState()
    {
        direction = Vector2Int.right;
        input = Vector2Int.zero;
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
        headRotation = GetRotation(direction);
        UpdateHeadSprite();

        // Start at 1 to skip destroying the head
        for (int i = 1; i < segments.Count; i++) {
            Destroy(segments[i].gameObject);
        }

        // Clear the list but add back this as the head
        segments.Clear();
        segments.Add(transform);

        // -1 since the head is already in the list
        for (int i = 0; i < initialSize - 1; i++) {
            Grow();
        }
    }

    public bool Occupies(int x, int y)
    {
        foreach (Transform segment in segments)
        {
            if (Mathf.RoundToInt(segment.position.x) == x &&
                Mathf.RoundToInt(segment.position.y) == y) {
                return true;
            }
        }

        return false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Food"))
        {
            Grow();
            PlayerData.AddScore(5);
            Debug.Log(PlayerData.Score);

            // Sonido al comer la fruta
            if (sonidoComer != null) {
                audioEfectos.PlayOneShot(sonidoComer, volumenComer);
            }
        }
        else if (other.gameObject.CompareTag("Obstacle"))
        {
            Morir();
        }
        else if (other.gameObject.CompareTag("Wall"))
        {
            if (moveThroughWalls) {
                Traverse(other.transform);
            } else {
                Morir();
            }
        }
    }

    private void Morir()
    {
        // Si acabamos de morir, ignoramos los choques repetidos
        // (con la cola recién creada o varios colliders a la vez)
        if (Time.time < inmuneHasta) {
            return;
        }
        inmuneHasta = Time.time + tiempoInmunidad;

        // Sonido al chocarse
        if (sonidoMorir != null) {
            audioEfectos.PlayOneShot(sonidoMorir, volumenMorir);
        }

        ResetState();
    }

    private void Traverse(Transform wall)
    {
        Vector3 position = transform.position;

        if (direction.x != 0f) {
            position.x = Mathf.RoundToInt(-wall.position.x + direction.x);
        } else if (direction.y != 0f) {
            position.y = Mathf.RoundToInt(-wall.position.y + direction.y);
        }

        transform.position = position;
    }

}