using System.Net.Mime;
using System.Security.AccessControl;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using API.Core;

namespace API
{

    [System.Serializable]
    public class Hotspot
    {
        [JsonProperty("id")] public string id { get; set; }
        [JsonProperty("name")] public string name { get; set; }
        [JsonProperty("lat")] public object lat { get; set; }
        [JsonProperty("lon")] public object lon { get; set; }
    }

    [System.Serializable]
    public class GetAttractionsResponseData
    {
        [JsonProperty("hotspot")] public List<Hotspot> hotspot { get; set; }
    }


    


    public class FailureResponse
    {
        public string message;
    }

}