using UnityEngine;

public class LoginScreen : MonoBehaviour
{
    private string enteredEmail;
    private string enteredPassword;

    private PlayFabManager playFabManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playFabManager = GetComponent<PlayFabManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateEmail(string email)
    {
        enteredEmail = email;
    }

    public void UpdatePassWord(string passWord)
    {
        enteredPassword = passWord;
    }

    public void AttemptLogin()
    {
        playFabManager.EmailLoginButtonClicked(enteredEmail, enteredPassword);
    }

}
