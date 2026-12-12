using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameAudio : MonoBehaviour
{
    [SerializeField] AudioClip buttonClick;
    [SerializeField] AudioClip mainSoundtrack;

    AudioSource clicks;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void CreatePlayer()
    {
        Instantiate(Resources.Load<GameObject>("GameAudio"));
    }

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        clicks = gameObject.AddComponent<AudioSource>();

        if (mainSoundtrack != null)
        {
            AudioSource music = gameObject.AddComponent<AudioSource>();
            music.clip = mainSoundtrack;
            music.loop = true;
            music.Play();
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += ConnectButtons;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= ConnectButtons;
    }

    void ConnectButtons(Scene scene, LoadSceneMode mode)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Button button in root.GetComponentsInChildren<Button>(true))
                button.onClick.AddListener(PlayClick);
        }
    }

    void PlayClick()
    {
        if (buttonClick != null)
            clicks.PlayOneShot(buttonClick);
    }
}
