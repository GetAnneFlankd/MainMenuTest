using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Threading.Tasks;

public class MainController : MonoBehaviour
{
    public AuthenticationUI authenticationUI;
    public InformationUI informationUI;
    public FriendsManager friendsManager;
    public GameObject MainMenu;

    [Header("Party Code Menu")]
    [SerializeField] private GameObject PartyCodeMenu;
    [SerializeField] private Button CopyToClipboardButton;
    [SerializeField] private Button GenerateCodeButton;
    [SerializeField] private Button PartyCodeButton;
    [SerializeField] private Button PartyCodeBackButton;
    [SerializeField] private TMP_Text PartyCodeField;
    [SerializeField] private Button JoinPartyButton;
    [SerializeField] private TMP_InputField JoinPartyInputField;
    private bool isPartyCodeGenerated = false;
    private string partyCode;

    [Header("Party Privacy")]
    [SerializeField] private Toggle PartyPrivacyToggle;
    [SerializeField] private Text PartyPrivacyText;

    [Header("Party Gamemode")]
    [SerializeField] private TMP_Dropdown PartyGamemodeDropdown;

    [Header("Friends menu")]
    public GameObject FriendsMenu;
    [SerializeField] private Button FriendsButton;
    [SerializeField] private Button FriendsBackButton;

    [Header("Other UI")]
    [SerializeField] private Button StartButton;
    [SerializeField] private Button LeavePartyButton;
    private void Start()
    {
        SetupButtons();
        MainMenu.SetActive(false);
    }
    void SetupButtons()
    {
        PartyCodeButton.onClick.AddListener(PartyCodeMenuOpen);
        PartyCodeBackButton.onClick.AddListener(PartyCodeMenuClose);
        GenerateCodeButton.onClick.AddListener(GeneratePartyCode);
        FriendsButton.onClick.AddListener(OpenFriends);
        FriendsBackButton.onClick.AddListener(CloseFriends);
        StartButton.onClick.AddListener(StartGame);
        LeavePartyButton.onClick.AddListener(LeaveParty);
        PartyPrivacyToggle.onValueChanged.AddListener(delegate { TogglePartyPrivacy(PartyPrivacyToggle.isOn); });
    }
    private void CopyToClipboard()
    {
        GUIUtility.systemCopyBuffer = partyCode;
        Debug.Log("Copied: " + partyCode);
        informationUI.Info("Copied to clipboard");
    }
    private void PartyCodeMenuOpen()
    {
        PartyCodeMenu.SetActive(true);
        if (isPartyCodeGenerated)
        {
            PartyCodeField.text = partyCode;
            CopyToClipboardButton.onClick.AddListener(CopyToClipboard);
            CopyToClipboardButton.enabled = true;
        }
        else
        {
            PartyCodeField.text = "Generate";
            CopyToClipboardButton.enabled = false;
        }
        JoinPartyButton.onClick.AddListener(JoinPartyThroughCode);
    }
    private void JoinPartyThroughCode()
    {
        string partyCode = JoinPartyInputField.text;
        Debug.LogWarning("Yet to implement");
    }
    private void PartyCodeMenuClose()
    {
        PartyCodeMenu.SetActive(false);
    }
    private void GeneratePartyCode()
    {
        //Yet to implement
        Debug.LogWarning("Yet to implement");
        partyCode = "Skib123";
        isPartyCodeGenerated = true;
        PartyCodeField.text = partyCode;
        CopyToClipboardButton.onClick.AddListener(CopyToClipboard);
        CopyToClipboardButton.enabled = true;
    }
    private void OpenFriends()
    {
        FriendsMenu.SetActive(true);
        friendsManager.OnFriendsMenuOpened();
    }
    private void CloseFriends()
    {
        FriendsMenu.SetActive(false);
    }
    private void StartGame()
    {
        Debug.Log("Started Game");
        Debug.LogWarning("Yet to implement");
        //To implement
    }
    private void LeaveParty()
    {
        Debug.Log("Left party");
        Debug.LogWarning("Yet to implement");
        //To implement
    }
    private void TogglePartyPrivacy(bool _isPrivate)
    {
        //To implement
        if (_isPrivate)
        {
            Debug.Log("Party is now private");
            PartyPrivacyText.text = "Party closed";
        }
        else
        {
            Debug.Log("Party is now public");
            PartyPrivacyText.text = "Party open";
        }
        Debug.LogWarning("Yet to implement");
    }
}
