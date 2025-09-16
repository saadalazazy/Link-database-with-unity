using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Net;
using Unity.VisualScripting;

// UnityWebRequest.Get example

// Access a website and use UnityWebRequest.Get to download a page.
// Also try to download a non-existing page. Display the error.

public class Web : MonoBehaviour
{
    void Start()
    {
        // A correct website page.
       /* StartCoroutine(GetRequest("http://localhost/UnityBackEnd/GetDate.php"));
        StartCoroutine(GetRequest("http://localhost/UnityBackEnd/GetUsers.php"));*/
        StartCoroutine(SetNewUser("http://localhost/UnityBackEnd/SetNewUser.php", "seif", "1234"));
    }

    IEnumerator GetRequest(string uri)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();

            string[] pages = uri.Split('/');
            int page = pages.Length - 1;

            switch (webRequest.result)
            {
                case UnityWebRequest.Result.ConnectionError:
                case UnityWebRequest.Result.DataProcessingError:
                    Debug.LogError(pages[page] + ": Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.ProtocolError:
                    Debug.LogError(pages[page] + ": HTTP Error: " + webRequest.error);
                    break;
                case UnityWebRequest.Result.Success:
                    Debug.Log(pages[page] + ":\nReceived: " + webRequest.downloadHandler.text);
                    break;
            }
        }
    }
    IEnumerator Login(string uri, string username, string password)
    {
        WWWForm form = new WWWForm();
        form.AddField("login_user", username);
        form.AddField("login_pass", password);
        using (UnityWebRequest www = UnityWebRequest.Post(uri, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                Debug.Log(www.downloadHandler.text);
            }
        }
    }
    IEnumerator SetNewUser(string uri, string username, string password)
    {
        WWWForm form = new WWWForm();
        form.AddField("login_user", username);
        form.AddField("login_pass", password);
        using (UnityWebRequest www = UnityWebRequest.Post(uri, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                Debug.Log(www.downloadHandler.text);
            }
        }
    }
}