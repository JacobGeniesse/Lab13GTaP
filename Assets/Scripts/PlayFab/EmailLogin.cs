using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;

//Class for email logins
public class EmailLogin: ILogin
{
    private string email; //string for the entered email
    private string password; //string for the entered password

    //Constructor for the email login
    public EmailLogin(string email, string password)
    {
        this.email = email; //set the email
        this.password = password; //set the password
    }

    //function for initiating the email login
    public void Login(System.Action<LoginResult> onSuccess, System.Action<PlayFabError> onFailure)
    {
        //Create the request using the entered email and password
        var request = new LoginWithEmailAddressRequest
        {
            Email = email,
            Password = password
        };

        //Try to login with the entered email and password
        PlayFabClientAPI.LoginWithEmailAddress(request, onSuccess, onFailure);
    }
}
