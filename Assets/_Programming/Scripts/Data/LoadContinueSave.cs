using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadContinueSave : MonoBehaviour
{
    
    public bool loadSave = false;
    public static LoadContinueSave instance;
    
    private void Awake()
    {
        if(instance == null)
        {
            instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetContinueActive()
    {
        if(SaveSystem.SaveExists())
        {
            loadSave = true;
            GameManager.LoadLevel();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

    }

    // called third
    public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameManager.LoadPlayer(FindObjectOfType<Player>());
        SceneManager.sceneLoaded -= OnSceneLoaded;
        loadSave = false;
    }

    public void OnSceneDeloaded(Scene scene, LoadSceneMode mode)
    {
        loadSave = false;
    }

    public void Test()
    {
        SetContinueActive();
    }
}
