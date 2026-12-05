using UnityEngine;
using TMPro;
using Unity.Services.Friends;
using Unity.Services.Friends.Exceptions;
using Unity.Services.Friends.Models;

public class RequestPanel : MonoBehaviour
{
    public Relationship relationship;
    public TextMeshProUGUI PlayerName;
    public void Start()
    {
        PlayerName.text = relationship.Member.Profile.Name;
    }
    public void Accept()
    {
        AcceptIncomingFriendRequest();
    }
    private async void AcceptIncomingFriendRequest()
    {
        try
        {
            await FriendsService.Instance.AddFriendAsync(relationship.Member.Id);
            Debug.Log("Successfully added " + relationship.Member.Profile.Name + " as a friend");
            InformationUI.Instance.Info("Added " + relationship.Member.Profile.Name + " as a friend");
            Destroy(gameObject);
        }
        catch (FriendsServiceException ex)
        {
            Debug.LogException(ex);
            InformationUI.Instance.Error("Please try again later");
        }
    }
    public void Block()
    {
        BlockIncomingFriendRequest();
    }
    private async void BlockIncomingFriendRequest()
    {
        try
        {
            await FriendsService.Instance.AddBlockAsync(relationship.Member.Id);
            Debug.Log("Successfully blocked " + relationship.Member.Profile.Name);
            InformationUI.Instance.Info("Successfully blocked " + relationship.Member.Profile.Name);
            Destroy(gameObject);
        }
        catch (FriendsServiceException ex)
        {
            Debug.LogException(ex);
            InformationUI.Instance.Error("Please try again later");
        }
    }
    public void Decline()
    {
        DeclineIncomingFriendRequest();
    }
    private async void DeclineIncomingFriendRequest()
    {
        try
        {
            await FriendsService.Instance.DeleteIncomingFriendRequestAsync(relationship.Member.Id);
            Debug.Log("Removed friend request: " + relationship.Member.Profile.Name);
            InformationUI.Instance.Info("Removed friend request: " + relationship.Member.Profile.Name);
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
