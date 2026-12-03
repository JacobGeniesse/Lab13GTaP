using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;

public class PlayFabManager : MonoBehaviour
{
    private LoginManager loginManager;
    private string savedEmailKey = "SavedEmail";
    private string userEmail;

    private void Start()
    {
        loginManager = new LoginManager();

        if (PlayerPrefs.HasKey(savedEmailKey))
        {
            string savedEmail = PlayerPrefs.GetString(savedEmailKey);
            EmailLoginButtonClicked(savedEmail, "SavedPassword");
        }
    }

    public void EmailLoginButtonClicked(string email, string password)
    {
        loginManager.SetLoginMethod(new EmailLogin(email, password));
        loginManager.Login(OnLoginSuccess, OnLoginFailure);
    }

    public void DeviceIDLoginButtonClicked(string deviceID)
    {
        loginManager.SetLoginMethod(new DeviceLogin(deviceID));
        loginManager.Login(OnLoginSuccess, OnLoginFailure);
    }

    private void OnLoginSuccess(LoginResult result)
    {
        Debug.Log("Login Successful!");
        if (!string.IsNullOrEmpty(userEmail))
        {
            PlayerPrefs.SetString(savedEmailKey, userEmail);
        }
        LoadPlayerData(result.PlayFabId);
    }

    private void LoadPlayerData(string playFabID)
    {
        var request = new GetUserDataRequest
        {
            PlayFabId = playFabID
        };
        PlayFabClientAPI.GetUserData(request, OnDataSuccess, OnDataFailure);
    }

    private void OnLoginFailure(PlayFabError error)
    {
        Debug.LogError("Login Failed: " + error.ErrorMessage);
    }

    private void OnDataSuccess(GetUserDataResult result)
    {
        Debug.Log("Player data loaded successfully!");
    }

    private void OnDataFailure(PlayFabError error)
    {
        Debug.LogError("Failed to load player data: " + error.ErrorMessage);
    }

}
