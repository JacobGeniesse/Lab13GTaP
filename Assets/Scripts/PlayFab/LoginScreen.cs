using UnityEngine;

public class LoginScreen : MonoBehaviour
{
    private string enteredEmail; //Entered email info in the text box
    private string enteredPassword; //Entered password info in the textbox

    private PlayFabManager playFabManager; //reference to the playfab manager script

    void Start()
    {
        playFabManager = GetComponent<PlayFabManager>(); //Get the playfab manager component
    }

    //Function for updating the enteredEmail var with data from an input box
    public void UpdateEmail(string email)
    {
        enteredEmail = email;
    }

    //Function for updating the enteredPassword var with data from an input box
    public void UpdatePassWord(string passWord)
    {
        enteredPassword = passWord;
    }

    //Function for attempting a login
    public void AttemptLogin()
    {
        //Attempt a login with the entered information
        playFabManager.EmailLoginButtonClicked(enteredEmail, enteredPassword);
    }

}
