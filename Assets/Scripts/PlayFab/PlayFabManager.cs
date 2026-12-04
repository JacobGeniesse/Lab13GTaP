using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;

public class PlayFabManager : MonoBehaviour
{
    private LoginManager loginManager; //Reference to a LoginManager class

    private string savedEmailKey = "SavedEmail"; //key for the player's saved email
    private string userEmail; //Entered userEmail

    private string savedCustomID = "CustomID"; //key for the player's saved custom ID
    private string customID; //Entered Custom ID

    private void Start()
    {
        loginManager = new LoginManager(); //Create a new login manager

        //If there is a savedEmailKey use it to try and login
        if (PlayerPrefs.HasKey(savedEmailKey))
        {
            string savedEmail = PlayerPrefs.GetString(savedEmailKey); //Grab the saved Email key
            EmailLoginButtonClicked(savedEmail, "SavedPassword"); //Try to login with it and a saved password
        }
    }

    //Function for running an email login attmept
    public void EmailLoginButtonClicked(string email, string password)
    {
        //Set the login method to the email login
        loginManager.SetLoginMethod(new EmailLogin(email, password));

        //Attempt a login with the email login method entered above
        loginManager.Login(OnLoginSuccess, OnLoginFailure);
    }

    //Function for running a deviceID login attempt
    public void DeviceIDLoginButtonClicked(string deviceID)
    {
        //Check if there is a saved Device ID in player prefs
        if (PlayerPrefs.HasKey(savedCustomID))
        {
            Debug.Log("Previously Saved ID found!"); //If so, print a message saying so
            string savedCID = PlayerPrefs.GetString(savedCustomID); //Grab the savedCustomID
            deviceID = savedCID; //Set the deviceID to be that
        }
        else
        {
            Debug.Log("No previously saved ID found, generating..."); //If not, print a message saying so
            string compName = SystemInfo.deviceName; //Generate the deviceID to be the system name
            PlayerPrefs.SetString(savedCustomID, compName); //Save the device ID
            deviceID = compName; //Set the deviceID to be the same as the new ID
        }

        loginManager.SetLoginMethod(new DeviceLogin(deviceID)); //Create the login instructions for the new device ID
        loginManager.Login(OnLoginSuccess, OnLoginFailure); //Try to login with the entered info
    }

    //Function for if the logim was successful
    private void OnLoginSuccess(LoginResult result)
    {
        Debug.Log("Login Successful!"); //Debug message

        //If the user's email isn't empty save it
        if (!string.IsNullOrEmpty(userEmail))
        {
            PlayerPrefs.SetString(savedEmailKey, userEmail);
        }

        //Load the player data linked to the playfab id
        LoadPlayerData(result.PlayFabId);
    }

    //Function for if the login fails to work
    private void OnLoginFailure(PlayFabError error)
    {
        Debug.LogError("Login Failed: " + error.ErrorMessage); //Print an error message and the reason the error happened
    }


    //Function for loading player data from the PlayFab servers
    private void LoadPlayerData(string playFabID)
    {
        var request = new GetUserDataRequest //Make a request for the player data using their playerID
        {
            PlayFabId = playFabID
        };
        PlayFabClientAPI.GetUserData(request, OnDataSuccess, OnDataFailure); //Request the data from the playfab site
    }

    //Func for printing a message if the data was successfully retrieved
    private void OnDataSuccess(GetUserDataResult result)
    {
        Debug.Log("Player data loaded successfully!");
    }

    //Func for printing a message if the data failed to be retrieved
    private void OnDataFailure(PlayFabError error)
    {
        Debug.LogError("Failed to load player data: " + error.ErrorMessage); //Line saying the data request failed and then printing the error message behind it
    }
}
