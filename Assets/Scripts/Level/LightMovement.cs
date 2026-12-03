using UnityEngine;
using UnityEngine.InputSystem;
 
[RequireComponent(typeof(AudioSource))]
public class LightMovement : MonoBehaviour
{
    [SerializeField] private Light luz;
 
    [SerializeField] private AudioClip sonidoEncender;
    [SerializeField] private AudioClip sonidoApagar;
    [SerializeField, Range(0f, 1f)] private float volumen = 1f;
 
    private AudioSource audioSource;
    private Camera camara;
    private float distancia = 20f;
    private float suavizado = 0f;
 
    private void Awake()
    {
        if (camara == null)
            camara = Camera.main;
 
        if (luz == null)
            luz = GetComponent<Light>();
 
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
 
        luz.enabled = false;
    }
 
    private void Update()
    {
        if (Mouse.current == null) return;
 
        if (Mouse.current.leftButton.wasPressedThisFrame)
            ReproducirSonido(sonidoEncender);
 
        if (Mouse.current.leftButton.wasReleasedThisFrame)
            ReproducirSonido(sonidoApagar);
 
        bool clickPulsado = Mouse.current.leftButton.isPressed;
 
        luz.enabled = clickPulsado;
 
        if (!clickPulsado) return;
 
        Vector2 posRaton = Mouse.current.position.ReadValue();
        Ray rayo = camara.ScreenPointToRay(posRaton);
 
        Vector3 objetivo = Physics.Raycast(rayo, out RaycastHit hit, 100f)
            ? hit.point
            : rayo.GetPoint(distancia);
 
        Quaternion rotacionDeseada = Quaternion.LookRotation(objetivo - transform.position);
 
        if (suavizado <= 0f)
            transform.rotation = rotacionDeseada;
        else
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionDeseada, suavizado * Time.deltaTime);
    }
 
    private void ReproducirSonido(AudioClip clip)
    {
        audioSource.Stop();
 
        if (clip == null) return;
 
        audioSource.clip = clip;
        audioSource.volume = volumen;
        audioSource.Play();
    }
}