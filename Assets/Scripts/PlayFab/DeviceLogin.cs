using PlayFab;
using PlayFab.ClientModels;

public class DeviceLogin : ILogin
{
    private string deviceID; //Entered Device ID
    
    //Constructor for the device login
    public DeviceLogin(string deviceId)
    {
        this.deviceID = deviceId;
    }

    //Function for passing a login request with a custom device ID
    public void Login(System.Action<LoginResult> onSuccess, System.Action<PlayFabError> onFailure)
    {
        //Create a request using the deviceID
        var request = new LoginWithCustomIDRequest
        {
            CustomId = deviceID,
            CreateAccount = true
        };

        //Try to login with the customID request
        PlayFabClientAPI.LoginWithCustomID(request, onSuccess, onFailure);
    }
}
