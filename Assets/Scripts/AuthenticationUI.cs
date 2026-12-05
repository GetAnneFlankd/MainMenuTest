using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Services.Authentication;
using System.Threading.Tasks;

public class AuthenticationUI : MonoBehaviour
{
    public AuthenticationManager authenticationManager;
    public MainRelay mainRelay;
    public InformationUI informationUI;

    [Header("References")]
    [SerializeField] private GameObject MainObj;
    [SerializeField] private GameObject SignupObj;
    [SerializeField] private GameObject LoginObj;
    [SerializeField] private GameObject SettingsPanel;
    [SerializeField] private GameObject SigningInText;

    [Header("Main UI")]
    [SerializeField] private Button SignupButton;
    [SerializeField] private Button LoginButton;
    [SerializeField] private Button SignOutButton;

    [Header("Signup UI")]
    [SerializeField] private Button SignupButtonConfirm;
    [SerializeField] private Button SignupBackButton;
    [SerializeField] private TMP_InputField SignupUsername;
    [SerializeField] private TMP_InputField SignupPassword;
    [SerializeField] private Toggle SignupRememberMeToggle;


    [Header("Login UI")]
    [SerializeField] private Button LoginButtonConfirm;
    [SerializeField] private Button LoginBackButton;
    [SerializeField] private TMP_InputField LoginUsername;
    [SerializeField] private TMP_InputField LoginPassword;
    [SerializeField] private Toggle LoginRememberMeToggle;

    [Header("Account settings UI")]
    [SerializeField] private Button OpenSettingsButton;
    [SerializeField] private Button CloseSettingsButton;
    [SerializeField] private Button UpdateAccountButton;
    [SerializeField] private TMP_InputField UsernameChange;
    [SerializeField] private TMP_InputField PasswordOriginal;
    [SerializeField] private TMP_InputField PasswordChange;
    private void Start()
    {
        SetupButtons();
        SetupEvents();
        MainMenu();
    }
    void SetupButtons()
    {
        SignupButtonConfirm.onClick.AddListener(Signup);
        LoginButtonConfirm.onClick.AddListener(Login);
        SignupButton.onClick.AddListener(SignupMenu);
        LoginButton.onClick.AddListener(LoginMenu);
        SignupBackButton.onClick.AddListener(MainMenu);
        LoginBackButton.onClick.AddListener(MainMenu);
        OpenSettingsButton.onClick.AddListener(OpenSettings);
        CloseSettingsButton.onClick.AddListener(CloseSettings);
        UpdateAccountButton.onClick.AddListener(UpdateAccountDetails);
        SignOutButton.onClick.AddListener(SignOut);
    }
    private void MainMenu()
    {
        SignupObj.SetActive(false);
        LoginObj.SetActive(false);
        MainObj.SetActive(true);
    }
    private void SignupMenu()
    {
        SignupObj.SetActive(true);
        LoginObj.SetActive(false);
        MainObj.SetActive(false);
    }
    private void LoginMenu()
    {
        SignupObj.SetActive(false);
        LoginObj.SetActive(true);
        MainObj.SetActive(false);
    }
    public void CloseUI()
    {
        SignupObj.SetActive(false);
        LoginObj.SetActive(false);
        MainObj.SetActive(false);
    }
    void SetupEvents()
    {
        AuthenticationService.Instance.SignedIn += () => {
            Debug.Log($"PlayerID: {AuthenticationService.Instance.PlayerId}");
            Debug.Log($"Access Token: {AuthenticationService.Instance.AccessToken}");
        };

        AuthenticationService.Instance.SignInFailed += (err) => {
            informationUI.Error(err.Message);
        };

        AuthenticationService.Instance.SignedOut += () => {
            Debug.Log("Player signed out.");
        };

        AuthenticationService.Instance.Expired += () =>
        {
            Debug.Log("Player session could not be refreshed and expired.");
        };
    }
    public void SignOut()
    {
        mainRelay.signedOut.Invoke();
        bool completed = authenticationManager.Signout();
        if (completed)
        {
            MainMenu();
        }
    }
    public async void AutoSignIn()
    {
        bool completed = await authenticationManager.SignInWithCachedToken();
        SigninText(false);
        if (completed)
        {
            string t = await AuthenticationService.Instance.GetPlayerNameAsync();
            Debug.Log("Player Username: " + t);
            mainRelay.signedIn.Invoke();
            CloseUI();
        }
    }
    
    private async void Signup()
    {
        bool completed = await authenticationManager.SignUpWithUsernamePasswordAsync(SignupUsername.text, SignupPassword.text, SignupRememberMeToggle.isOn);
        SigninText(false);
        if (completed)
        {
            string t = await AuthenticationService.Instance.GetPlayerNameAsync();
            Debug.Log("Player Username: " + t);
            informationUI.Info("Signup was successful!");
            mainRelay.signedIn.Invoke();
            CloseUI();
        }
    }
    private async void Login()
    {
        bool completed = await authenticationManager.SignInWithUsernamePasswordAsync(LoginUsername.text, LoginPassword.text, LoginRememberMeToggle.isOn);
        SigninText(false);
        if (completed)
        {
            string t = await AuthenticationService.Instance.GetPlayerNameAsync();
            Debug.Log("Player Username: " + t);
            mainRelay.signedIn.Invoke();
            CloseUI();
        }
    }
    public void SigninText(bool _toTurnOn)
    {
        if (_toTurnOn)
        {
            SigningInText.SetActive(true);
        }
        else SigningInText.SetActive(false);
    }
    private void OpenSettings()
    {
        SettingsPanel.SetActive(true);
    }
    private void CloseSettings()
    {
        SettingsPanel.SetActive(false);
    }

    private void UpdateAccountDetails()
    {
        if (UsernameChange.text != "")
        {
            ChangeUsername();
        }
        if (PasswordOriginal.text != "" && PasswordChange.text != "")
        {
            ChangePassword();
        }
    }
    private async void ChangeUsername()
    {
        bool completed = await authenticationManager.UpdateUsernameAsync(UsernameChange.text);
        if (completed)
        {
            informationUI.Info("Username Updated");
        }
    }
    private async void ChangePassword()
    {
        bool completed = await authenticationManager.UpdatePasswordAsync(PasswordOriginal.text, PasswordChange.text);
        if (completed)
        {
            informationUI.Info("Password Updated");
        }
    }
}
