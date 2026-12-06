using UnityEngine;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine.UI;
using Unity.Services.Authentication;
using Unity.Services.Friends;
using Unity.Services.Friends.Exceptions;
using Unity.Services.Friends.Models;
using System.Linq;


//Additional code for friends manager setup in AuthenticationManager.cs
public class FriendsManager : MonoBehaviour
{
    public static bool isFriendsInitialized = false;

    public InformationUI informationUI;
    [Header("Your username UI")]
    [SerializeField] private TextMeshProUGUI YourUsernameTextField;
    [SerializeField] private Button CopyToClipboardButton;
    [Header("Friend menu toggles")]
    [SerializeField] private Button FriendsButton;
    [SerializeField] private Button AddButton;
    [SerializeField] private Button BlockedButton;
    [SerializeField] private Button IncomingButton;
    [SerializeField] private Button OutgoingButton;
    [Header("Friend profile prefabs")]
    [SerializeField] private GameObject FriendPrefab;
    [SerializeField] private GameObject BlockPrefab;
    [SerializeField] private GameObject IncomingPrefab;
    [SerializeField] private GameObject OutgoingPrefab;
    [Header("Friend profile prefabs")]
    [SerializeField] private Transform FriendsParent;
    [SerializeField] private Transform RequestsParent;
    [SerializeField] private TMP_InputField FriendRequestField;
    [Header("Status Buttons")]
    [SerializeField] private Button OnlineStatus;
    [SerializeField] private Button BusyStatus;
    [SerializeField] private Button AwayStatus;
    [SerializeField] private Button InvisibleStatus;

    KeyValuePair<string, object> currentActivity; 

    private void Start()
    {
        SubscribeToFriendsEventCallback();
        SetupButtons();
    }
    private void CopyToClipboard()
    {
        string playerName = AuthenticationService.Instance.PlayerName;
        if (playerName == null || playerName == "")
        {
            informationUI.Error("Authentication service could not fetch your username");
        } 
        GUIUtility.systemCopyBuffer = playerName;
        Debug.Log("Copied: " + playerName);
        informationUI.Info("Username copied to clipboard");
    }
    void SetupButtons()
    {
        CopyToClipboardButton.onClick.AddListener(CopyToClipboard);
        AddButton.onClick.AddListener(SendRequest);
        FriendsButton.onClick.AddListener(RefreshFriends);
        BlockedButton.onClick.AddListener(RefreshBlocked);
        IncomingButton.onClick.AddListener(RefreshIncoming);
        OutgoingButton.onClick.AddListener(RefreshOutgoing);
        OnlineStatus.onClick.AddListener(async () => await ChangeStatus(Availability.Online));
        BusyStatus.onClick.AddListener(async () => await ChangeStatus(Availability.Busy));
        AwayStatus.onClick.AddListener(async () => await ChangeStatus(Availability.Away));
        InvisibleStatus.onClick.AddListener(async () => await ChangeStatus(Availability.Invisible));
    }
    public void OnFriendsMenuOpened()
    {
        if (isFriendsInitialized)
        {
            YourUsernameTextField.text = AuthenticationService.Instance.PlayerName;
            RefreshStatusButtons();
            RefreshIncoming();
            RefreshFriends();
        }
        else
        {
            informationUI.Error("Friends services not initialized, please restart your game");
        }
    }
    private void RefreshStatusButtons()
    {
        int avaliabilityIndex = PlayerPrefs.GetInt("Avaliability", 1);
        SetButtonColour(OnlineStatus, avaliabilityIndex == 1, Color.green);
        SetButtonColour(BusyStatus, avaliabilityIndex == 2, Color.lightSkyBlue);
        SetButtonColour(AwayStatus, avaliabilityIndex == 3, Color.darkOrange);
        SetButtonColour(InvisibleStatus, avaliabilityIndex == 4, Color.deepPink);
    }
    private void RefreshFriendsListButtons(Button pressedButton)
    {
        //If the button was the friends buttons then return 0, else return 1
        int selectedButton = pressedButton == FriendsButton ? 0 : 1;
        SetButtonColour(FriendsButton, selectedButton == 0, Color.mediumSeaGreen);
        SetButtonColour(BlockedButton, selectedButton == 1, Color.indianRed);
    }
    private void RefreshRequestsListButtons(Button pressedButton)
    {
        //If the button was the incoming buttons then return 0, else return 1
        int selectedButton = pressedButton == IncomingButton ? 0 : 1;
        SetButtonColour(IncomingButton, selectedButton == 0, Color.mediumSeaGreen);
        SetButtonColour(OutgoingButton, selectedButton == 1, Color.goldenRod);
    }
    private void SetButtonColour(Button button, bool isSelected, Color activeColour)
    {
        ColorBlock cb = ColorBlock.defaultColorBlock;

        if (isSelected)
        {
            cb.normalColor = activeColour;
            cb.highlightedColor = activeColour;
            cb.selectedColor = activeColour;
            cb.pressedColor = activeColour * 0.8f;
        }
        else
        {
            cb.normalColor = Color.white;
            cb.highlightedColor = Color.gray8;
            cb.selectedColor = Color.white;
        }
        button.colors = cb;
    }
    public async Task ChangeStatus(Availability status)
    {
        try
        {
            await FriendsService.Instance.SetPresenceAsync(status, currentActivity);
            PlayerPrefs.SetInt("Avaliability", (int)status);
            RefreshStatusButtons();
        }
        catch (FriendsServiceException ex)
        {
            Debug.LogException(ex);
            informationUI.Error(ex.Message);
        }
        catch (ArgumentException ex)
        {
            Debug.LogException(ex);
            informationUI.Error(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Debug.LogException(ex);
            informationUI.Error(ex.Message);
        }
    }
    void SubscribeToFriendsEventCallback()
    {
        try
        {
            FriendsService.Instance.MessageReceived += (IMessageReceivedEvent) => {
                
            };
            FriendsService.Instance.PresenceUpdated += (IMessageReceivedEvent) => {
                
            };
            FriendsService.Instance.RelationshipAdded += (IMessageReceivedEvent) => {
                
            };
            FriendsService.Instance.RelationshipDeleted += (IMessageReceivedEvent) => {
                
            };
        }
        catch (FriendsServiceException ex)
        {
            Debug.LogException(ex);
            informationUI.Error(ex.Message);
        }
    }
    private string GetSenderNameFromRequestsList(string userId)
    {
        var friends = FriendsService.Instance.IncomingFriendRequests;
        if (friends != null)
        {
            foreach (var friend in friends)
            {
                if (friend.Id == userId)
                {
                    return friend.Member.Profile.Name;
                }
            }
        }
        return "Unknown Player";
    }

    private void ReceiveFriendRequest(string UserID)
    {
        informationUI.Info("You've received a friend request from: " + GetSenderNameFromRequestsList(UserID));
    }
    public void RefreshIncoming()
    {
        RefreshRequestsListButtons(IncomingButton);
        foreach (Transform child in RequestsParent)
        {
            Destroy(child.gameObject);
        }
        IReadOnlyList<Relationship> incoming = FriendsService.Instance.IncomingFriendRequests;
        incoming = incoming.Where(relationship => relationship.Type != RelationshipType.Block).ToList();
        foreach (Relationship request in incoming)
        {
            GameObject prefab = Instantiate(IncomingPrefab);
            prefab.transform.SetParent(RequestsParent, false);
            prefab.GetComponent<RequestPanel>().relationship = request;
        }
    }
    public void RefreshOutgoing()
    {
        RefreshRequestsListButtons(OutgoingButton);
        foreach (Transform child in RequestsParent)
        {
            Destroy(child.gameObject);
        }
        IReadOnlyList<Relationship> outgoing = FriendsService.Instance.OutgoingFriendRequests;
        foreach (Relationship request in outgoing)
        {
            GameObject prefab = Instantiate(OutgoingPrefab);
            prefab.transform.SetParent(RequestsParent, false);
            prefab.GetComponent<OutgoingPanel>().relationship = request;
        }
    }
    public void RefreshFriends()
    {
        RefreshFriendsListButtons(FriendsButton);
        foreach (Transform child in FriendsParent)
        {
            Destroy(child.gameObject);
        }
        IReadOnlyList<Relationship> friends = FriendsService.Instance.Friends;
        foreach (Relationship friend in friends)
        {
            GameObject prefab = Instantiate(FriendPrefab);
            prefab.transform.SetParent(FriendsParent, false);
            prefab.GetComponent<FriendPanel>().relationship = friend;
        }
    }
    public void RefreshBlocked()
    {
        RefreshFriendsListButtons(BlockedButton);
        foreach (Transform child in FriendsParent)
        {
            Destroy(child.gameObject);
        }
        IReadOnlyList<Relationship> blocks = FriendsService.Instance.Blocks;
        foreach (Relationship block in blocks)
        {
            GameObject prefab = Instantiate(BlockPrefab);
            prefab.transform.SetParent(FriendsParent, false);
            prefab.GetComponent<BlockedPanel>().relationship = block;
        }
    }
    public async void SendRequest()
    {
        try
        {
            var relationship = await FriendsService.Instance.AddFriendByNameAsync(FriendRequestField.text);
            if (relationship.Type == RelationshipType.Friend)
            {
                informationUI.Info("You are now friends!");
            }
            else
            {
                informationUI.Info("Request sent!");
            }
        }
        catch (FriendsServiceException ex)
        {
            Debug.LogException(ex);
            informationUI.Error(ex.Message);
        }
        catch (ArgumentException ex)
        {
            Debug.LogException(ex);
            informationUI.Error(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Debug.LogException(ex);
            informationUI.Error(ex.Message);
        }
    }
}
