using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyPopupController : MonoBehaviour
{
    [Header("Popup")]
    [SerializeField] private GameObject panelModePopup;
    [SerializeField] private TMP_Text popupTitleText;

    void Start()
    {
        panelModePopup.SetActive(false);
        GameSession.PlayerCount = 1;
        GameSession.SelectedMinigameScene = "";
    }

    // --------- Botones de Panel_SelectMinigame ---------
    public void JugarSuperposicion() => OpenPopup("Superposicion");
    public void JugarEntrelazamiento() => OpenPopup("Entrelazamiento");
    public void JugarMedicion() => OpenPopup("Medicion");

    private void OpenPopup(string sceneName)
    {
        GameSession.SelectedMinigameScene = sceneName;
        popupTitleText.text = $"Elige modalidad — {sceneName}";
        panelModePopup.SetActive(true);
    }

    // --------- Botones jugadores ---------
    public void Set1Player() => SetPlayers(1);
    public void Set2Player() => SetPlayers(2);
    public void Set3Player() => SetPlayers(3);
    public void Set4Player() => SetPlayers(4);

    private void SetPlayers(int count)
    {
        GameSession.PlayerCount = Mathf.Clamp(count, 1, 4);
        Debug.Log("PlayerCount = " + GameSession.PlayerCount);
    }

    // --------- Acciones popup ---------
    public void Play()
    {
        SceneManager.LoadScene(GameSession.SelectedMinigameScene);
    }

    public void Cancel()
    {
        panelModePopup.SetActive(false);
    }
}
