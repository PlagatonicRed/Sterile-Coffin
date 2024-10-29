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
            Destroy(this);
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
    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameManager.LoadPlayer(FindObjectOfType<Player>());
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void Test()
    {
        SetContinueActive();
    }
}
