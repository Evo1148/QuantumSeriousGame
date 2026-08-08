using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartLevel : MonoBehaviour
{
    [SerializeField] private KeyCode restartKey = KeyCode.R;

    void Update()
    {
        if (Input.GetKeyDown(restartKey))
        {
            int r = PlayerPrefs.GetInt("ENT_Restarts", 0);
            PlayerPrefs.SetInt("ENT_Restarts", r + 1);
            PlayerPrefs.Save();

            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
