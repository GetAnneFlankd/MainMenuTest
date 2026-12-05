using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
public class TabInputFields : MonoBehaviour
{
    public bool SelectOnEnabled = true;
    public TMP_InputField[] inputs;
    private int InputSelected;
    private void Start()
    {
        foreach (TMP_InputField input in inputs)
        {
            input.onSelect.AddListener(SetInputs);
        }
    }
    private void OnEnable()
    {
        if (SelectOnEnabled)
        {
            inputs[0].Select();
        }
    }
    private void OnDisable()
    {
        InputSelected = 0;
    }
    private void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame && Keyboard.current.leftShiftKey.isPressed)
        {
            InputSelected--;
            if (InputSelected < 0) InputSelected = inputs.Length-1;
            inputs[InputSelected].Select();
        }
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            InputSelected++;
            if (InputSelected > inputs.Length-1) InputSelected = 0;
            inputs[InputSelected].Select();
        }
    }
    private void SetInputs(string currentText)
    {
        int i = 0;
        foreach (TMP_InputField input in inputs)
        {
            if (input.gameObject == inputs[i])
            {
                InputSelected = i;
            }
            i++;
        }
    }
}
