using UnityEngine;
using TMPro;
using Unity.Services.Friends;
using Unity.Services.Friends.Exceptions;
using Unity.Services.Friends.Models;
public class BlockedPanel : MonoBehaviour
{
    public Relationship relationship;
    public TextMeshProUGUI PlayerName;
    private void Start()
    {
        PlayerName.text = relationship.Member.Profile.Name;
    }
    public void Unblock()
    {
        UnblockFriend();
    }
    private async void UnblockFriend()
    {
        try
        {
            await FriendsService.Instance.DeleteBlockAsync(relationship.Member.Id);
            Debug.Log("Successfully unblocked " + relationship.Member.Profile.Name);
            InformationUI.Instance.Info("Successfully unblocked " + relationship.Member.Profile.Name);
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
