using UnityEngine;
using TMPro;
public class InformationUI : MonoBehaviour
{
    public static InformationUI Instance { get; private set; }
    [SerializeField] private GameObject ErrorPrefab;
    [SerializeField] private GameObject InfoPrefab;
    [SerializeField] private Transform Parent;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void Error(string msg)
    {
        while (Parent.childCount > 0) DestroyImmediate(Parent.GetChild(0).gameObject);
        GameObject err = Instantiate(ErrorPrefab, ErrorPrefab.transform.position, ErrorPrefab.transform.rotation);
        err.transform.SetParent(Parent);
        RectTransform errRect = err.GetComponent<RectTransform>();
        errRect.localPosition = Vector3.zero;
        TextMeshProUGUI errText = err.GetComponentInChildren<TextMeshProUGUI>();
        errText.text = msg;
        Vector2 size = errText.GetPreferredValues();
        errRect.sizeDelta = new Vector2(size.x + 20f, size.y + 20f);
        Destroy(err, 3);
    }
    public void Info(string msg)
    {
        while (Parent.childCount > 0) DestroyImmediate(Parent.GetChild(0).gameObject);
        GameObject err = Instantiate(InfoPrefab, InfoPrefab.transform.position, InfoPrefab.transform.rotation);
        err.transform.SetParent(Parent);
        RectTransform errRect = err.GetComponent<RectTransform>();
        errRect.localPosition = Vector3.zero;
        TextMeshProUGUI errText = err.GetComponentInChildren<TextMeshProUGUI>();
        errText.text = msg;
        Vector2 size = errText.GetPreferredValues();
        errRect.sizeDelta = new Vector2(size.x + 20f, size.y + 20f);
        Destroy(err, 3);
    }
}
