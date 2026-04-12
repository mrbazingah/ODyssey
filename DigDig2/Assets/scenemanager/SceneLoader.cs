using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{

    public void Return()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(0);

    }
    
    public void LoadLukas()
    {
        SceneManager.LoadScene("Lukas");
    }
    
    public void LoadFabian()
    {
        SceneManager.LoadScene("Fabian");
    }
    
    public void LoadSimon()
    {
        SceneManager.LoadScene("Simon");
    }
    
    public void LoadMain()
    {
        SceneManager.LoadScene("MainScene");
    }
}
