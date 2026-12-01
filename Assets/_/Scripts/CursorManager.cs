using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public bool cursorVisible = true;

    void Start()
    {
        // Rend le curseur visible ou invisible selon la case cochée
        Cursor.visible = cursorVisible;

        // Déverrouille le curseur pour qu'il puisse bouger librement sur l'écran
        Cursor.lockState = CursorLockMode.None;
    }
}