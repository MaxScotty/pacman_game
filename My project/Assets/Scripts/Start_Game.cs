using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class Start_Game : MonoBehaviour
{
    public void Start_game()
    {
        SceneManager.LoadScene("First Map");
    }

    public void Close_game()
    {
        Application.Quit();
    }
}
