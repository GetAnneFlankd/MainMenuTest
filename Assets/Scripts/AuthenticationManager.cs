using UnityEngine;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using System;
using Unity.Services.Friends;
using Unity.Services.Friends.Exceptions;

public class AuthenticationManager : MonoBehaviour
{
    public AuthenticationUI authenticationUI;
    async void Awake()
    {
        try
        {
            await UnityServices.InitializeAsync();
            CheckForAutoSignIn();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }
    public void CheckForAutoSignIn()
    {
        if (PlayerPrefs.GetInt("RememberMe") > 0)
        {
            authenticationUI.AutoSignIn();
        }
        else
        {
            Debug.Log("No saved session. Please log in.");
        }
    }
    public async Task<bool> SignInWithCachedToken()
    {
        try
        {
            string username = PlayerPrefs.GetString("SavedUsername");
            string password = PlayerPrefs.GetString("SavedPassword");
            await SignInWithUsernamePasswordAsync(username, password, true);
            Debug.Log("Auto sign-in successful! Player ID: " + AuthenticationService.Instance.PlayerId);
            return true;
        }
        catch (AuthenticationException ex)
        {
            Debug.LogError("Auto sign-in failed: " + ex.Message);
        }
        return false;
    }
    public async Task<bool> SignUpWithUsernamePasswordAsync(string username, string password, bool rememberMe)
    {
        try
        {
            authenticationUI.SigninText(true);
            await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(username, password);
            await UpdateUsernameAsync(username);
            await InitializeFriendsAsync();
            Debug.Log("SignUp is successful.");
            OnLoginSuccess(username, password, rememberMe);
            return true;
        }
        catch (AuthenticationException ex)
        {
            // Compare error code to AuthenticationErrorCodes
            // Notify the player with the proper error message
            Debug.LogException(ex);
            authenticationUI.informationUI.Error(ex.Message);
        }
        catch (RequestFailedException ex)
        {
            // Compare error code to CommonErrorCodes
            // Notify the player with the proper error message
            Debug.LogException(ex);
            authenticationUI.informationUI.Error(ex.Message);
        }
        return false;
    }

    public async Task<bool> SignInWithUsernamePasswordAsync(string username, string password, bool rememberMe)
    {
        try
        {
            authenticationUI.SigninText(true);
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(username, password);
            string original = await AuthenticationService.Instance.GetPlayerNameAsync();
            char delimiter = '#';
            int index = original.IndexOf(delimiter);
            string result = "";
            if (index != -1)
            {
                result = original.Substring(0, index);
            }
            if (result != username)
            {
                Debug.Log("Result was: " + result + " other was: " + username);
                await UpdateUsernameAsync(username);
            }
            await InitializeFriendsAsync();
            OnLoginSuccess(username, password, rememberMe);
            Debug.Log("SignIn is successful.");
            return true;
        }
        catch (AuthenticationException ex)
        {
            // Compare error code to AuthenticationErrorCodes
            // Notify the player with the proper error message
            Debug.LogException(ex);
            authenticationUI.informationUI.Error(ex.Message);
        }
        catch (RequestFailedException ex)
        {
            // Compare error code to CommonErrorCodes
            // Notify the player with the proper error message
            Debug.LogException(ex);
            authenticationUI.informationUI.Error(ex.Message);
        }
        return false;
    }
    public async Task<bool> UpdatePasswordAsync(string currentPassword, string newPassword)
    {
        try
        {
            await AuthenticationService.Instance.UpdatePasswordAsync(currentPassword, newPassword);
            Debug.Log("Password updated.");
            return true;
        }
        catch (AuthenticationException ex)
        {
            // Compare error code to AuthenticationErrorCodes
            // Notify the player with the proper error message
            Debug.LogException(ex);
            authenticationUI.informationUI.Error(ex.Message);
        }
        catch (RequestFailedException ex)
        {
            // Compare error code to CommonErrorCodes
            // Notify the player with the proper error message
            Debug.LogException(ex);
            authenticationUI.informationUI.Error(ex.Message);
        }
        return false;
    }
    public async Task<bool> UpdateUsernameAsync(string newUsername)
    {
        try
        {
            string original = await AuthenticationService.Instance.GetPlayerNameAsync();
            char delimiter = '#';
            int index = original.IndexOf(delimiter);
            string result = "";
            if (index != -1)
            {
                result = original.Substring(0, index);
            }
            if (result != newUsername)
            {
                await AuthenticationService.Instance.UpdatePlayerNameAsync(newUsername);
                Debug.Log("Username updated to " + await AuthenticationService.Instance.GetPlayerNameAsync());
                return true;
            }
            authenticationUI.informationUI.Info("Please make your new username different to the original username");
            return false;
        }
        catch (AuthenticationException ex)
        {
            // Compare error code to AuthenticationErrorCodes
            // Notify the player with the proper error message
            Debug.LogException(ex);
            authenticationUI.informationUI.Error(ex.Message);
        }
        catch (RequestFailedException ex)
        {
            // Compare error code to CommonErrorCodes
            // Notify the player with the proper error message
            Debug.LogException(ex);
            authenticationUI.informationUI.Error(ex.Message);
        }
        return false;
    }
    private async Task InitializeFriendsAsync()
    {
        try
        {
            await FriendsService.Instance.InitializeAsync();
            Debug.Log("You have " + FriendsService.Instance.Friends.Count + " Friends!");
            FriendsManager.isFriendsInitialized = true;
        }
        catch (FriendsServiceException ex)
        {
            Debug.LogException(ex);
            FriendsManager.isFriendsInitialized = false;
        }
    }
    public void OnLoginSuccess(string username, string password, bool rememberMe)
    {
        if (rememberMe)
        {
            PlayerPrefs.SetString("SavedUsername", username);
            PlayerPrefs.SetString("SavedPassword", password);
            PlayerPrefs.SetInt("RememberMe", 1);
        }
        else
        {
            PlayerPrefs.DeleteKey("SavedUsername");
            PlayerPrefs.DeleteKey("SavedPassword");
            PlayerPrefs.SetInt("RememberMe", 0);
        }
        PlayerPrefs.Save();
    }
    public bool Signout()
    {
        try
        {
            AuthenticationService.Instance.SignOut(true);
            return true;
        }
        catch (AuthenticationException ex)
        {
            // Compare error code to AuthenticationErrorCodes
            // Notify the player with the proper error message
            Debug.LogException(ex);
            authenticationUI.informationUI.Error(ex.Message);
        }
        return false;
    }
}
