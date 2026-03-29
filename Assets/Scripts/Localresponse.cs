using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using API;
using System.IO;
using BestHTTP.JSON.LitJson;
using Newtonsoft.Json;
using API.Core;
using API;

public class Localresponse : MonoBehaviour
{

 
    void Start()
    {
        //var jsonTextFile = Resources.Load<TextAsset>("sample2");
        //Debug.Log(jsonTextFile);
        //Hotspot hotspot = JsonConvert.DeserializeObject<Hotspot>(jsonTextFile.text);
        //Debug.Log(hotspot.name);




        var jsonTextFile2 = Resources.Load<TextAsset>("sample");
        Debug.Log(jsonTextFile2);
        GetAttractionsResponseData getAttractionsResponseData = JsonConvert.DeserializeObject<GetAttractionsResponseData>(jsonTextFile2.text);
        Debug.Log(getAttractionsResponseData.hotspot.Count);
        Debug.Log(getAttractionsResponseData.hotspot[0].name);
    }
}