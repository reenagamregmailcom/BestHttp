using System.Collections;
using System.Collections.Generic;
using System.Text.Json;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class Attraction
{
    public string name { get; set; }
    public double lat { get; set; }
    public double lon { get; set; }
}

public class Attractions : Dictionary<string, Attraction> {};

public class Restapi : MonoBehaviour
{
    private string URL = "https://mainau-api.wittystone-010a9b81.westeurope.azurecontainerapps.io/attractions";


        //"https://mainau-api.wittystone-010a9b81.westeurope.azurecontainerapps.io/attractions?List=True";
                         //"https://mainau-api.wittystone-010a9b81.westeurope.azurecontainerapps.io/attractions";

    void Start()
    {
        StartCoroutine(GetData());



        var jsonTextFile = Resources.Load<TextAsset>("sample");
        Debug.Log(jsonTextFile);
    }

    IEnumerator GetData()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(URL))
        {
            request.SetRequestHeader("x-api-key", "e23d0beda6d4f2fa8770193d22e475es");
            yield return request.SendWebRequest();


            if (request.result == UnityWebRequest.Result.ConnectionError)
                Debug.LogError(request.error);
            else
            {
                string json = request.downloadHandler.text;
                //var attractions = ;
                //Debug.Log(attractions.ToString());
                //SimpleJSON.JSONNode stats = SimpleJSON.JSON.Parse(json);
            }
        }
    }
}