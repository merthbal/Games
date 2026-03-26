using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class CrewAIClient : MonoBehaviour
{
    private string apiUrl = "http://localhost:5000/kickoff"; // Ensure this is the correct URL

    void Start()
    {
        Debug.Log("Starting the CrewAI request...");
        StartCoroutine(SendRequestToCrewAI());
    }

    IEnumerator SendRequestToCrewAI()
    {
        UnityWebRequest request = new UnityWebRequest(apiUrl, "GET");
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        Debug.Log("Sending request to CrewAI...");
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Error: " + request.error);
        }
        else
        {
            Debug.Log("Response: " + request.downloadHandler.text);
            // Handle the response from CrewAI here
        }
    }
}
