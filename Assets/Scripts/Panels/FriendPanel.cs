using UnityEngine;
using TMPro;
using Unity.Services.Friends;
using Unity.Services.Friends.Exceptions;
using Unity.Services.Friends.Models;

public class FriendPanel : MonoBehaviour
{
    public Relationship relationship;

    [Header("Player Data")]
    [SerializeField] private string playerName;
    private void Start()
    {
        playerName = relationship.Member.Profile.Name;
    }
    public void Invite()
    {
        
    }
    public void Block()
    {

    }
    public void Remove()
    {

    }
}
