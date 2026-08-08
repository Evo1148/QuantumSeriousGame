using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyFlowController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject panelSelectMinigame;
    [SerializeField] private GameObject panelSelectMode;

    [Header("UI")]
    [SerializeField] private TMP_Text selectedMinigameText;
    [SerializeField] private TMP_Text selectedPlayersText; // opcional, para feedback

    private int chosenPlayers = 1;

    void Start()
    {
        // Estado inicial
        GameSession.SelectedMinigameScene = "";
        GameSession.Mode = PlayMode.Local;
        SetPlayers(1);

        ShowMinigamePanel();
        RefreshUI();
    }

    // ----- Paso 1: elegir minijuego -----

    public void ChooseSuperposicion() => ChooseMinigame("Superposicion");
    public void ChooseEntrelazamiento() => ChooseMinigame("Entrelazamiento");
    public void ChooseMedicion() => ChooseMinigame("Medicion");

    private void ChooseMinigame(string sceneName)
    {
        GameSession.SelectedMinigameScene = sceneName;
        ShowModePanel();
        RefreshUI();
    }

    // ----- Paso 2: elegir modalidad y jugadores -----

    public void SetPlayers1() => SetPlayers(1);
    public void SetPlayers2() => SetPlayers(2);
    public void SetPlayers3() => SetPlayers(3);
    public void SetPlayers4() => SetPlayers(4);

    private void SetPlayers(int count)
    {
        chosenPlayers = Mathf.Clamp(count, 1, 4);
        GameSession.PlayerCount = chosenPlayers;
        RefreshUI();
    }

    public void SetLocalMode()
    {
        GameSession.Mode = PlayMode.Local;
        RefreshUI();
    }

    public void SetOnlineMode()
    {
        // Por ahora solo dejamos preparado el flag.
        // Si no implementáis online, podéis ocultar este botón.
        GameSession.Mode = PlayMode.Online;
        RefreshUI();
    }

    public void Back()
    {
        // Vuelve al paso 1
        GameSession.SelectedMinigameScene = "";
        ShowMinigamePanel();
        RefreshUI();
    }

    public void Play()
    {
        if (string.IsNullOrEmpty(GameSession.SelectedMinigameScene))
        {
            Debug.LogWarning("No hay minijuego seleccionado.");
            return;
        }

        // Aquí luego podréis ramificar: si Online -> ir a un "OnlineLobby" o inicializar networking.
        SceneManager.LoadScene(GameSession.SelectedMinigameScene);
    }

    // ----- Helpers UI -----

    private void ShowMinigamePanel()
    {
        panelSelectMinigame.SetActive(true);
        panelSelectMode.SetActive(false);
    }

    private void ShowModePanel()
    {
        panelSelectMinigame.SetActive(false);
        panelSelectMode.SetActive(true);
    }

    private void RefreshUI()
    {
        if (selectedMinigameText != null)
        {
            var m = string.IsNullOrEmpty(GameSession.SelectedMinigameScene) ? "—" : GameSession.SelectedMinigameScene;
            selectedMinigameText.text = $"Has elegido: {m}";
        }

        if (selectedPlayersText != null)
        {
            selectedPlayersText.text = $"Jugadores: {GameSession.PlayerCount} | Modo: {GameSession.Mode}";
        }
    }
}
