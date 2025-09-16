using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using UnityEngine.Events;
using TMPro;

[System.Serializable]
public class UserData
{
    public string username;
    public string level;
}

public class Web : MonoBehaviour
{
    [SerializeField] UnityEvent loginSucses;
    [SerializeField] UnityEvent newUser;
    [SerializeField] TMP_Text[] leaderboardTexts;

    public IEnumerator Login(string username, string password)
    {
        string url = "http://localhost/GameBackEnd/Login.php";

        WWWForm form = new WWWForm();
        form.AddField("login_username", username);
        form.AddField("login_password", password);

        using (UnityWebRequest www = UnityWebRequest.Post(url, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error: " + www.error);
            }
            else
            {
                string response = www.downloadHandler.text.Trim();

                if (response == "true")
                {
                    Debug.Log("Login success, loading leaderboard...");
                    loginSucses.Invoke();
                    yield return StartCoroutine(GetLeaderboard());
                }
                else
                {
                    Debug.Log("Login failed, show error UI here");
                }
            }
        }
    }

    public IEnumerator CreateNewUser(string username, string password)
    {
        string url = "http://localhost/GameBackEnd/CreateNewUser.php";

        WWWForm form = new WWWForm();
        form.AddField("login_username", username);
        form.AddField("login_password", password);

        using (UnityWebRequest www = UnityWebRequest.Post(url, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error: " + www.error);
            }
            else
            {
                string response = www.downloadHandler.text.Trim();

                if (response == "true")
                {
                    Debug.Log("Successfully inserted");
                    newUser.Invoke();
                }
                else
                {
                    Debug.Log("Error inserting");
                }
            }
        }
    }

    public IEnumerator GetLeaderboard()
    {
        string url = "http://localhost/GameBackEnd/GetLeaderboard.php";
        UnityWebRequest www = UnityWebRequest.Get(url);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Error: " + www.error);
        }
        else
        {
            Debug.Log("Raw response: " + www.downloadHandler.text);

            UserData[] users = JsonHelper.FromJson<UserData>(www.downloadHandler.text);

            for (int i = 0; i < leaderboardTexts.Length && i < users.Length; i++)
            {
                leaderboardTexts[i].text =
                    "User: " + users[i].username + " | Level: " + users[i].level;
            }
        }
    }
}
