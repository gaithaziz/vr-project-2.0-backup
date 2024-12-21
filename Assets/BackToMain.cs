using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMain : MonoBehaviour
{
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("1 Start Scene"); 
    }
}
