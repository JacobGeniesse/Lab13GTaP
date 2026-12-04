using UnityEngine;
using PlayFab.ClientModels;
using PlayFab;

public class LoginManager
{
    //Login Method supplied
    private ILogin loginMethod;

    //Func for setting the method by which the player will login
    public void SetLoginMethod(ILogin method)
    {
        loginMethod = method;
    }

    //Function for logging in with the desired method
    public void Login(System.Action<LoginResult> onSuccess, System.Action<PlayFabError> onFailure)
    {
        //Check if there is a login method set
        if(loginMethod != null)
        {
            //If so login with that method
            loginMethod.Login(onSuccess, onFailure);
        }
        else
        {
            //If not throw an error
            Debug.LogError("No Login Method Set!");
        }
    }
}
