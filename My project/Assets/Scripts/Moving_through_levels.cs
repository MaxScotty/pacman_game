using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Moving_through_levels : MonoBehaviour
{
    //[SerializeField] _gameTag = GameObject.FindGameObjectWithTag();

    [SerializeField] string _scene;
    // Update is called once per frame
    void Update()
    {
        if (GameObject.FindGameObjectWithTag("Pill") == null)
        {
            SceneManager.LoadScene(_scene);
            Debug.Log("Moved to the second scene");
        }
    }
}
