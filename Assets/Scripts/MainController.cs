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
    [SerializeField] private Button PartyCodeButton;
    [SerializeField] private Button PartyCodeBackButton;
    [SerializeField] private PartyManager PartyManager;

    [Header("Friends menu")]
    public GameObject FriendsMenu;
    [SerializeField] private Button FriendsButton;
    [SerializeField] private Button FriendsBackButton;

    [Header("Other UI")]
    [SerializeField] private Button StartButton;
    private void Start()
    {
        SetupButtons();
        MainMenu.SetActive(false);
    }
    void SetupButtons()
    {
        PartyCodeButton.onClick.AddListener(PartyCodeMenuOpen);
        PartyCodeBackButton.onClick.AddListener(PartyCodeMenuClose);
        FriendsButton.onClick.AddListener(OpenFriends);
        FriendsBackButton.onClick.AddListener(CloseFriends);
        StartButton.onClick.AddListener(StartGame);
    }
    private void PartyCodeMenuOpen()
    {
        PartyCodeMenu.SetActive(true);
    }
    private void PartyCodeMenuClose()
    {
        PartyCodeMenu.SetActive(false);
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
}
