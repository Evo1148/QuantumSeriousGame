using UnityEngine;

public class SwitchPlate : MonoBehaviour
{
    public bool isPressed = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("QubitClone"))
            isPressed = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("QubitClone"))
            isPressed = false;
    }
}
