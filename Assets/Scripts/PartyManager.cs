using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Services.Friends;
using Unity.Services.Friends.Exceptions;
using Unity.Services.Friends.Notifications;
using Unity.Services.Authentication;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

[System.Serializable]
public struct InvitePayload
{
    public string LobbyCode;
    public string PlayerName;
    public string PlayerID;
    public InvitePayload(string LobbyCode, string PlayerName, string PlayerID)
    {
        this.LobbyCode = LobbyCode;
        this.PlayerName = PlayerName;
        this.PlayerID = PlayerID;
    }
}
public class PartyManager : MonoBehaviour
{
    private Lobby currentLobby = null;
    [SerializeField] private Button LeavePartyButton;
    [SerializeField] private GameObject InvitePopupPrefab;
    [SerializeField] private Transform Canvas;

    [Header("Party Code Menu")]
    [SerializeField] private Button CopyToClipboardButton;
    [SerializeField] private Button GenerateCodeButton;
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

    private void Start()
    {
        GenerateCodeButton.onClick.AddListener(GeneratePartyCode);
        PartyPrivacyToggle.onValueChanged.AddListener(delegate { TogglePartyPrivacy(PartyPrivacyToggle.isOn); });
        LeavePartyButton.onClick.AddListener(LeaveParty);
        FriendsService.Instance.MessageReceived += OnPartyInviteReceived;
    }
    private async Task CreateLobby()
    {
        try
        {
            string lobbyName = "MyLobby";
            int maxPlayers = 5;
            CreateLobbyOptions options = new CreateLobbyOptions
            {
                IsPrivate = false,
                IsLocked = false,
                Password = "SecretPassword123", //Password for entering lobby as a developer
                Player = new Player
                {
                    Data = new Dictionary<string, PlayerDataObject>
                {
                    { "PlayerName", new PlayerDataObject(PlayerDataObject.VisibilityOptions.Member, "HostPlayer") }
                }
                },
                //Data to be decided on later when making a game
                Data = new Dictionary<string, DataObject>
            {
                { "GameMode", new DataObject(DataObject.VisibilityOptions.Member, "CaptureTheFlag", DataObject.IndexOptions.S1) },
                { "RelayCode", new DataObject(DataObject.VisibilityOptions.Member, "XYZ123") }
            }
            };
            Lobby lobby = await LobbyService.Instance.CreateLobbyAsync(lobbyName, maxPlayers);
            currentLobby = lobby;
            Debug.Log("Created lobby: " + lobbyName + " max players: " + maxPlayers);
        }
        catch (LobbyServiceException ex)
        {
            Debug.Log(ex);
        }
    }
    public async void OnPartyInviteSent(string playerID)
    {
        try
        {
            if (currentLobby == null)
            {
                await CreateLobby();
            }
            string myName = AuthenticationService.Instance.PlayerName;
            string myID = AuthenticationService.Instance.PlayerId;
            InvitePayload messagePayload = new InvitePayload(currentLobby.LobbyCode, myName, myID);
            await FriendsService.Instance.MessageAsync(playerID, messagePayload);
            Debug.Log("Sent party invite successfully.");
        }
        catch (FriendsServiceException ex)
        {
            Debug.LogException(ex);
            InformationUI.Instance.Error(ex.Message);
        }

    }
    private void OnPartyInviteReceived(IMessageReceivedEvent messageReceived)
    {
        GameObject prefab = Instantiate(InvitePopupPrefab);
        prefab.transform.SetParent(Canvas, false);
        prefab.GetComponent<InvitePopup>().messageReceived = messageReceived;
    }
    private void OnEnable()
    {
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
    private async void JoinPartyThroughCode()
    {
        try
        {
            string partyCode = JoinPartyInputField.text;
            await LobbyService.Instance.JoinLobbyByCodeAsync(partyCode);
        }
        catch (LobbyServiceException ex)
        {
            Debug.LogException(ex);
            InformationUI.Instance.Error(ex.Message);
        }
    }
    private async void GeneratePartyCode()
    {
        if (currentLobby == null)
        {
            await CreateLobby();
        }
        partyCode = currentLobby.LobbyCode;
        PartyCodeField.text = partyCode;
        CopyToClipboardButton.onClick.AddListener(CopyToClipboard);
        CopyToClipboardButton.enabled = true;
    }
    private void CopyToClipboard()
    {
        GUIUtility.systemCopyBuffer = partyCode;
        Debug.Log("Copied: " + partyCode);
        InformationUI.Instance.Info("Copied to clipboard");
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
    private void LeaveParty()
    {
        Debug.Log("Left party");
        Debug.LogWarning("Yet to implement");
        //To implement
    }
    public static PartyManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
}
