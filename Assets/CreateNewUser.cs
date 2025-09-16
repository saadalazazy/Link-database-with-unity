using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CreateNewUser : MonoBehaviour
{
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public TMP_InputField confirmPassword;
    public Button loginButton;

    private void Start()
    {
        loginButton.onClick.AddListener(() =>
        {
            if (confirmPassword.text.Equals(passwordInput.text))
            {
                StartCoroutine(Database.instance.web.CreateNewUser(usernameInput.text, passwordInput.text));
            }
            else
            {
                Debug.Log("passwords not match");
            }
            Debug.Log("clicked");
        });
    }
}
