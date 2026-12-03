using PlayFab;
using PlayFab.ClientModels;

public class DeviceLogin : ILogin
{
    private string deviceID;
    
    public DeviceLogin(string deviceId)
    {
        this.deviceID = deviceId;
    }

    public void Login(System.Action<LoginResult> onSuccess, System.Action<PlayFabError> onFailure)
    {
        var request = new LoginWithCustomIDRequest
        {
            CustomId = deviceID,
            CreateAccount = true
        };
        PlayFabClientAPI.LoginWithCustomID(request, onSuccess, onFailure);
    }
}
