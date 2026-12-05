using UnityEngine;
using TMPro;
using Unity.Services.Friends;
using Unity.Services.Friends.Exceptions;
using Unity.Services.Friends.Models;

public class OutgoingPanel : MonoBehaviour
{
    public Relationship relationship;
    public TextMeshProUGUI PlayerName;
    public void Start()
    {
        PlayerName.text = relationship.Member.Profile.Name;
    }
    public void Remove()
    {
        RemoveOutgoingFriendRequest();
    }
    private async void RemoveOutgoingFriendRequest()
    {
        try
        {
            await FriendsService.Instance.DeleteOutgoingFriendRequestAsync(relationship.Member.Id);
            Debug.Log("Successfully removed outgoing friend request");
            InformationUI.Instance.Info("Removed outgoing request");
            Destroy(gameObject);
        }
        catch (FriendsServiceException ex)
        {
            Debug.LogException(ex);
            InformationUI.Instance.Error("Please try again later");
        }
        catch (RelationshipNotFoundException ex)
        {
            Debug.LogException(ex);
            InformationUI.Instance.Info("Relationship not found");
        }
    }
}
