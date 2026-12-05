using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
public class EscapeCorrectButton : MonoBehaviour
{
    [SerializeField] private Button button;
    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            button.onClick.Invoke();
        }
    }
}
