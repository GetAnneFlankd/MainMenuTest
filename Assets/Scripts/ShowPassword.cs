using UnityEngine;
using TMPro;
public class ShowPassword : MonoBehaviour
{
    public TMP_InputField input;
    public void Change(bool _isShown)
    {
        if (_isShown)
        {
            input.contentType = TMP_InputField.ContentType.Standard;
        }
        else input.contentType = TMP_InputField.ContentType.Password;
        input.ForceLabelUpdate();
    }
}
