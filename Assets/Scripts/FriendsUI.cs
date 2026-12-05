using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class FriendsUI : MonoBehaviour
{
    public InformationUI informationUI;
    [SerializeField] private Button FriendsButton;

    [Header("Add friends")]
    [SerializeField] private TMP_InputField FriendRequestField;
    [SerializeField] private Button AddButton;

    [Header("Requests")]
    [SerializeField] private Transform RequestsParent;
    [SerializeField] private GameObject IncomingPrefab;
    [SerializeField] private GameObject OutgoingPrefab;
    [SerializeField] private Button IncomingButton;
    [SerializeField] private Button OutgoingButton;

    [Header("Friends")]
    [SerializeField] private Button BlockedButton;
    [SerializeField] private GameObject FriendPrefab;
    [SerializeField] private GameObject BlockPrefab;
    [SerializeField] private Transform FriendsParent;

    [Header("Status Buttons")]
    [SerializeField] private Button OnlineStatus;
    [SerializeField] private Button BusyStatus;
    [SerializeField] private Button AwayStatus;
    [SerializeField] private Button InvisibleStatus;
}
