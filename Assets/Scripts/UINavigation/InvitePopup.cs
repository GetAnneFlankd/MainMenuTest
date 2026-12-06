using UnityEngine;
using TMPro;
using Unity.Services.Friends.Notifications;
using Unity.Services.Lobbies;
using Unity.Services.Friends;
using Unity.Services.Friends.Exceptions;
[System.Serializable]
public struct DeclineMessage { }
public class InvitePopup : MonoBehaviour
{
    public IMessageReceivedEvent messageReceived;
    public TextMeshProUGUI MessageText;
    void Start()
    {
        MessageText.text = "Party invite from " + messageReceived.GetAs<InvitePayload>().PlayerName;
        Destroy(gameObject, 10f);
    }
    public async void Accept()
    {
        try
        {
            await LobbyService.Instance.JoinLobbyByCodeAsync(messageReceived.GetAs<InvitePayload>().LobbyCode);
            InformationUI.Instance.Info("Accepted invite");
            Debug.Log("Accepted lobby invite to lobby: " + messageReceived.GetAs<InvitePayload>().LobbyCode);
            Destroy(gameObject);
        }
        catch (LobbyServiceException ex)
        {
            InformationUI.Instance.Error(ex.Message);
            Debug.LogException(ex);
        }
    }
    public async void Decline()
    {
        try
        {
            DeclineMessage msg = new DeclineMessage();
            await FriendsService.Instance.MessageAsync(messageReceived.GetAs<InvitePayload>().PlayerID, msg);
            InformationUI.Instance.Info("Declined invite");
            Debug.Log("Declined lobby invite to lobby: " + messageReceived.GetAs<InvitePayload>().LobbyCode);
            Destroy(gameObject);
        }
        catch (FriendsServiceException ex)  
        {
            InformationUI.Instance.Error(ex.Message);
            Debug.LogException(ex);
        }
    }
}
