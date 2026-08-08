using TMPro;
using UnityEngine;

public class LobbyInfoJuegoUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text infoJuegoText;
    [SerializeField] private GameObject modePopupRoot; // Panel_ModePopup (opcional)

    public void ShowSuperposicion()
    {
        infoJuegoText.text =
            "<b><size=30>🧠 Superposición</size></b>\n\n" +
            "<b>Teoría:</b> Un qubit puede estar en 0 y 1 a la vez (superposición) hasta que se mide.\n\n" +
            "<b>Objetivo:</b> Usa la superposición para activar mecanismos en paralelo y llegar a la salida.\n\n" +
            "<b>Controles:</b>\n" +
            "• Moverse: WASD o Flechas\n" +
            "• Superposición / Colapsar: <i>ESPACIO</i>\n\n" +
            "<b>Consejo:</b> Coloca cada “estado” en una zona distinta antes de colapsar.";

        OpenModePopupIfAny();
    }

    public void ShowEntrelazamiento()
    {
        infoJuegoText.text =
            "<b><size=30>🔗 Entrelazamiento</size></b>\n\n" +
            "<b>Teoría:</b> Dos qubits entrelazados están correlacionados: conocer uno determina el otro.\n\n" +
            "<b>Objetivo:</b> Coloca cada qubit en el pedestal correcto según su estado (correlación o anticorrelación).\n\n" +
            "<b>Controles:</b>\n" +
            "• Moverse: WASD o Flechas\n" +
            "• Cambiar qubit controlado: <i>TAB</i>\n\n" +
            "<b>Consejo:</b> Si cambia uno, el otro queda ligado por la correlación.";

        OpenModePopupIfAny();
    }

    public void ShowMedicion()
    {
        infoJuegoText.text =
            "<b><size=30>🧪 Medición</size></b>\n\n" +
            "<b>Teoría:</b> Medir un qubit colapsa su estado. Medir da información, pero tiene coste.\n\n" +
            "<b>Objetivo:</b> Consigue el estado correcto (0 o 1) para abrir la puerta midiendo lo mínimo posible.\n\n" +
            "<b>Controles:</b>\n" +
            "• Moverse: WASD o Flechas\n" +
            "• Medición: entrar en una zona de medición\n\n" +
            "<b>Consejo:</b> Cada medición cuenta como penalización: planifica antes de medir.";

        OpenModePopupIfAny();
    }

    private void OpenModePopupIfAny()
    {
        if (modePopupRoot != null)
            modePopupRoot.SetActive(true);
    }
}
