using UnityEngine;
using UnityEngine.SceneManagement;
public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;
    [SerializeField] AudioClip menuMusic;
    [SerializeField] AudioClip levelMusic;
    void Awake(){
        if(instance !=null && instance!= this){
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    void OnSceneLoaded(Scene scene, LoadSceneMode mode){
        if(scene.name.StartsWith("Level")){
            PlayTrack(levelMusic);
        }
        else if(scene.name == "MainMenu" || scene.name == "HowToPlay"){
            PlayTrack(menuMusic);
        }
    }
    public void PlayTrack(AudioClip clip)
    {
        AudioSource source = GetComponent<AudioSource>();
        if (source.clip == clip) return;   // already playing this song: keep going
        source.clip = clip;
        source.Play();
    }
}
