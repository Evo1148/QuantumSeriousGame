using UnityEngine;
using UnityEngine.SceneManagement;

public class WinSceneController : MonoBehaviour
{
    [SerializeField] private string lobbySceneName = "Lobby";
    [SerializeField] private string retrySceneName = "Superposicion";

    public void BackToLobby()
    {
        SceneManager.LoadScene(lobbySceneName);
    }

    public void Retry()
    {
        SceneManager.LoadScene(retrySceneName);
    }
}
