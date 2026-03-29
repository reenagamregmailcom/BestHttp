using System;
using Newtonsoft.Json;

namespace API.Core
{
    #region GENERIC

    [Serializable]
    public class ResponseMessage
    {
        public int code;
        public string message;
    }

    [Serializable]
    public class ResponseData<T> : ResponseMessage
    {
        public T data;
    }

    [Serializable]
    public abstract class Response
    {
    }
    #endregion

    #region Test
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class ResponseData
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("org_id")]
        public int OrgId { get; set; }

        [JsonProperty("org_name")]
        public string OrgName { get; set; }

        [JsonProperty("org_logo")]
        public string OrgLogo { get; set; }

        [JsonProperty("org_logo_png")]
        public string OrgLogoPng { get; set; }

        [JsonProperty("org_logo_2x_png")]
        public string OrgLogo2xPng { get; set; }

        [JsonProperty("user_name")]
        public string UserName { get; set; }

        [JsonProperty("user_profile_image")]
        public string UserProfileImage { get; set; }

        [JsonProperty("role")]
        public string Role { get; set; }

        [JsonProperty("role_id")]
        public int RoleId { get; set; }
    }

    public class Root
    {
        [JsonProperty("responseCode")]
        public int ResponseCode { get; set; }

        [JsonProperty("responseMessage")]
        public string ResponseMessage { get; set; }

        [JsonProperty("responseData")]
        public ResponseData ResponseData { get; set; }
    }
    #endregion
}