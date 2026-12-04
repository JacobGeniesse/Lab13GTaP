using UnityEngine;
using PlayFab.ClientModels;
using PlayFab;

//Interface for login requests
public interface ILogin
{
    //Function for handling a login request
    void Login(System.Action<LoginResult> onSuccess, System.Action<PlayFabError> onFailure);
}
