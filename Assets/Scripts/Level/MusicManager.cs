using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MusicaFondo : MonoBehaviour
{  
    [SerializeField] private string escenaPrincipal = "Level";

    private static MusicaFondo instancia;
    private AudioSource audioSource;
    private bool haEmpezado = false;

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;

        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void Start()
    {
        ActualizarMusica(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        if (instancia == this)
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            instancia = null;
        }
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (modo == LoadSceneMode.Additive) return;
        ActualizarMusica(escena.name);
    }

    private void ActualizarMusica(string nombreEscena)
    {
        if (nombreEscena == escenaPrincipal)
        {
            if (audioSource.isPlaying) return;

            if (haEmpezado)
                audioSource.UnPause(); 
            else
            {
                audioSource.Play();
                haEmpezado = true;
            }
        }
        else
        {
            audioSource.Pause();
        }
    }
}