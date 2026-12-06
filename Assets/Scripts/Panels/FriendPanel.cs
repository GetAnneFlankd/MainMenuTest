using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;
using Unity.Services.Friends;
using Unity.Services.Friends.Exceptions;
using Unity.Services.Friends.Models;

public class FriendPanel : MonoBehaviour
{
    public Relationship relationship;
    public TextMeshProUGUI PlayerName;
    public Image StatusImage;
    private Dictionary<Availability, Color> StatusColourPairs = new Dictionary<Availability, Color>
    {
        [Availability.Online] = Color.green,
        [Availability.Busy] = new Color(0f, 174 / 255, 1f),
        [Availability.Away] = new Color(1f, 70 / 255, 0f),
        [Availability.Invisible] = Color.grey
    };
    private void Start()
    {
        PlayerName.text = relationship.Member.Profile.Name;
        InvokeRepeating(nameof(RefreshStatus), 0f, 5f);
    }
    private void RefreshStatus()
    {
        //Defaults to grey if friends avaliability status is not gettable (Offline or invisible)
        StatusImage.color = StatusColourPairs.GetValueOrDefault(relationship.Member.Presence.Availability, Color.grey);
    }
    public void Invite()
    {
        PartyManager.Instance.OnPartyInviteSent(relationship.Member.Id);
    }
    public void Block()
    {
        BlockFriend();
    }
    private async void BlockFriend()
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
    public void Remove()
    {
        RemoveFriend();
    }
    private async void RemoveFriend()
    {
        try
        {
            await FriendsService.Instance.DeleteRelationshipAsync(relationship.Member.Id);
            Debug.Log("Successfully removed friend " + relationship.Member.Profile.Name);
            InformationUI.Instance.Info("Successfully removed friend " + relationship.Member.Profile.Name);
            Destroy(gameObject);
        }
        catch (FriendsServiceException ex)
        {
            Debug.LogException(ex);
            InformationUI.Instance.Error("Please try again later");
        }
    }
}
