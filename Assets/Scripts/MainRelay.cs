using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
public class MainRelay : MonoBehaviour
{
    public UnityEvent signedIn;
    public UnityEvent signedOut;
    public InformationUI informationUI;
    [Header("Menus")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject playMenu;
    [SerializeField] private GameObject shopMenu;
    [SerializeField] private GameObject optionsMenu;
    [SerializeField] private GameObject quitMenu;
    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button playBackButton;
    [SerializeField] private Button shopButton;
    [SerializeField] private Button shopBackButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button optionsBackButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private Button saveButton;
    private void Start()
    {
        SetupButtons();
    }
    void SetupButtons()
    {
        playButton.onClick.AddListener(Play);
        playBackButton.onClick.AddListener(Main);
        shopButton.onClick.AddListener(Shop);
        shopBackButton.onClick.AddListener(Main);
        optionsButton.onClick.AddListener(Options);
        optionsBackButton.onClick.AddListener(Main);
        quitButton.onClick.AddListener(AreYouSure);
        confirmButton.onClick.AddListener(Quit);
        cancelButton.onClick.AddListener(CloseAreYouSure);
        signedIn.AddListener(Main);
        signedIn.AddListener(LoadPlayerData);
        signedOut.AddListener(Close);
        signedOut.AddListener(SavePlayerData);
        saveButton.onClick.AddListener(SavePlayerData);
    }
    private async void LoadPlayerData()
    {
        bool completed = await CloudSaveManager.LoadData();
        if (!completed)
        {
            informationUI.Error("Couldn't load your player data, Trying again");
            await Task.Delay(3000); //Wait 3 seconds
            LoadPlayerData();
        }
    }
    private async void SavePlayerData()
    {
        bool completed = await CloudSaveManager.SaveData();
        if (!completed)
        {
            informationUI.Error("Couldn't save your player data, Trying again");
            await Task.Delay(3000); //Wait 3 seconds
            SavePlayerData();
        }
    }
    void Main()
    {
        mainMenu.SetActive(true);
        playMenu.SetActive(false);
        shopMenu.SetActive(false);
        optionsMenu.SetActive(false);
        quitMenu.SetActive(false);
    }
    void Close()
    {
        mainMenu.SetActive(false);
        playMenu.SetActive(false);
        shopMenu.SetActive(false);
        optionsMenu.SetActive(false);
        quitMenu.SetActive(false);
    }
    void Play()
    {
        mainMenu.SetActive(false);
        playMenu.SetActive(true);
        shopMenu.SetActive(false);
        optionsMenu.SetActive(false);
        quitMenu.SetActive(false);
    }
    void Shop()
    {
        mainMenu.SetActive(false);
        playMenu.SetActive(false);
        shopMenu.SetActive(true);
        optionsMenu.SetActive(false);
        quitMenu.SetActive(false);
    }
    void Options()
    {
        mainMenu.SetActive(false);
        playMenu.SetActive(false);
        shopMenu.SetActive(false);
        optionsMenu.SetActive(true);
        quitMenu.SetActive(false);
    }
    void AreYouSure()
    {
        quitMenu.SetActive(true);
    }
    void CloseAreYouSure()
    {
        quitMenu.SetActive(false);
    }
    void Quit()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif
    }
}
