using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
public class EnterCorrectButton : MonoBehaviour
{
    [SerializeField] private Button button;
    private void Update()
    {
        if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame)
        {
            button.onClick.Invoke();
        }
    }
}
