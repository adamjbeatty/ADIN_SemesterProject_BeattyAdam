using UnityEngine;

public class Music : MonoBehaviour
{
    [SerializeField] AudioSource musicPlayer;


    [SerializeField] AudioClip mainAmbiance;
    [SerializeField] AudioClip combat;

    public static Music Instance { get; private set;}

    private void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }
    
    
    public void Ambiance()
    {
        musicPlayer.clip = mainAmbiance;
        musicPlayer.pitch = 0.8f;
        musicPlayer.volume = 0.5f;
        musicPlayer.Play();
    }

    public void Combat()
    {
        musicPlayer.clip = combat;
        musicPlayer.pitch = 1.2f;
        musicPlayer.volume = 0.30f;
        musicPlayer.Play();
    }

    public void Stop()
    {
        musicPlayer.Stop();
    }
}
