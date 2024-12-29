using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadContinueSave : MonoBehaviour
{
    
    public bool loadSave = false;
    
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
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
        Debug.Log(FindObjectOfType<Player>().transform.position);
        SceneManager.sceneLoaded -= OnSceneLoaded;
        //Destroy(gameObject);
    }

    public void Destroy()
    {
        Destroy(gameObject);
    }
}
