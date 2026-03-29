using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using Debug = UnityEngine.Debug;
using Utilities;
//using Events;
using Newtonsoft.Json;
using API.Core;
using API;

using System.Net;
using Newtonsoft.Json.Linq;

namespace API
{
    public class RESTApiConnector : MonoBehaviour
    {
        private static RESTApiConnector _instance;
        private string accessToken = "e23d0beda6d4f2fa8770193d22e475es";

        public static RESTApiConnector Get
        {
            get
            {
                if (_instance == null)
                    _instance = FindObjectOfType<RESTApiConnector>();
                if (_instance == null)
                {
                    GameObject rcGameObject = new GameObject("RESTAPI_Connector");
                    rcGameObject.AddComponent<RESTApiConnector>();
                    _instance = rcGameObject.GetComponent<RESTApiConnector>();
                    DontDestroyOnLoad(rcGameObject);
                }
                return _instance;
            }
        }

        #region Get Request
        /// <summary>
        /// Request the specified requestUri and response.
        /// </summary>
        /// <param name="requestUri">Request URI.</param>
        /// <param name="response">Response.</param>
        public void GetRequest(string requestUrl, Action<UnityWebRequest> response, Action<string> OnFailure)
        {
            // TODO : Add access token
            Debug.Log($"request url - {requestUrl}".ToAqua().ToBold());
          
            string userAccessToken = $"Bearer {GetAccessToken()}";
            UnityWebRequest request = UnityWebRequest.Get(requestUrl);
            request.SetRequestHeader(RESTApiConstants.XAPIKEY, userAccessToken);
            StartCoroutine(_WaitForRequest(request, response, OnFailure));
        }

        /// <summary>
        /// Get request with extra parameters.
        /// </summary>
        /// <param name="requestUrl"></param>
        /// <param name="param"></param>
        /// <param name="response"></param>
        /// <param name="OnFailure"></param>
        public void GetRequest(string requestUrl, Dictionary<string, object> param, Action<UnityWebRequest> response, Action<string> OnFailure)
        {
            // TODO : Add access token
            Debug.Log($"request url - {requestUrl}".ToAqua().ToBold());
            string userAccessToken = string.Empty;
            UnityWebRequest request = UnityWebRequest.Get(requestUrl);
            request.SetRequestHeader(RESTApiConstants.XAPIKEY, userAccessToken);
            if (param != null)
            {
                foreach (var keyValuePair in param)
                {
                    Debug.Log($"[{keyValuePair.Key}]:[{keyValuePair.Value}]".ToYellow());
                    request.SetRequestHeader(keyValuePair.Key, keyValuePair.Value.ToString());
                }
            }
            StartCoroutine(_WaitForRequest(request, response, OnFailure));
        }
        #endregion

        #region Post Request
        /// <summary>
        /// Post request.
        /// </summary>
        /// <param name="requestUrl"></param>
        /// <param name="param"></param>
        /// <param name="response"></param>
        /// <param name="OnFailure"></param>
        public void PostRequest(string requestUrl, WWWForm param, Action<UnityWebRequest> response, Action<string> OnFailure)
        {
            // TODO : Add access token
       
            string userAccessToken = $"Bearer {GetAccessToken()}";
            Debug.Log($"request url - {requestUrl}".ToAqua().ToBold());
            var request = UnityWebRequest.Post(requestUrl, param);
            request.SetRequestHeader(RESTApiConstants.XAPIKEY, userAccessToken);
            StartCoroutine(_WaitForRequest(request, response, OnFailure));
        }

        public void PostRequest(string requestUrl, string jsonData, Action<UnityWebRequest> response, Action<string> OnFailure)
        {
            // TODO : Add access token
          
            string userAccessToken = $"Bearer {GetAccessToken()}";
            Debug.Log($"request url - {requestUrl}".ToAqua().ToBold());
            var jsonBinary = System.Text.Encoding.UTF8.GetBytes(jsonData);
            DownloadHandlerBuffer downloadHandlerBuffer = new DownloadHandlerBuffer();
            UploadHandlerRaw uploadHandlerRaw = new UploadHandlerRaw(jsonBinary);
            uploadHandlerRaw.contentType = "application/json";
            UnityWebRequest www = new UnityWebRequest(requestUrl, "POST", downloadHandlerBuffer, uploadHandlerRaw); www.SetRequestHeader(RESTApiConstants.XAPIKEY, userAccessToken);
            StartCoroutine(_WaitForRequest(www, response, OnFailure));
        }

        public void PostRequestForMedia(string requestUrl, WWWForm param, Action<UnityWebRequest> response, Action<string> OnFailure)
        {
            // TODO : Add access token
        
            string userAccessToken = $"Bearer {GetAccessToken()}";
            Debug.Log($"request url - {requestUrl}".ToAqua().ToBold());
            var request = UnityWebRequest.Post(requestUrl, param);
            request.SetRequestHeader(RESTApiConstants.XAPIKEY, userAccessToken);
            StartCoroutine(_WaitForRequest(request, response, OnFailure, 240));
        }
        #endregion

        #region Put Request
        /// <summary>
        /// Put Request with Extra Requestheaders
        /// </summary>
        /// <param name="requestUrl"></param>
        /// <param name="requestHeaders"></param>
        /// <param name="response"></param>
        /// <param name="OnFailure"></param>
        public void PutRequest(string requestUrl, byte[] requestBody, Dictionary<string, object> requestHeaders, Action<UnityWebRequest> response, Action<string> OnFailure)
        {
            // TODO : update request body
            Debug.Log($"request url - {requestUrl}".ToAqua().ToBold());
            Debug.Log($"request headers - {requestHeaders.Count}");
         
            string userAccessToken = $"Bearer {GetAccessToken()}";
            string requestBodyString = JsonConvert.SerializeObject(requestHeaders);
            Debug.Log($"Request header {requestBodyString}".ToBold().ToLightGreen());
            byte[] requestBodyData = System.Text.Encoding.UTF8.GetBytes(requestBodyString);
            //UnityWebRequest request = UnityWebRequest.Post(requestUrl, requestBodyString);
            UnityWebRequest request = UnityWebRequest.Put(requestUrl, requestBodyData);
            request.method = "PUT";
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader(RESTApiConstants.XAPIKEY, userAccessToken);
            request.SetRequestHeader("Content-length", (requestBodyData.Length.ToString()));
            //if (requestHeaders != null)
            //{
            //    foreach (var keyValuePair in requestHeaders)
            //    {
            //        Debug.Log($"[{keyValuePair.Key}]:[{keyValuePair.Value}]".ToYellow());
            //        request.SetRequestHeader(keyValuePair.Key, keyValuePair.Value.ToString());
            //    }
            //}
            StartCoroutine(_WaitForRequest(request, response, OnFailure));
        }

        public void PutRequestForMedia(string requestUrl, WWWForm param, Action<UnityWebRequest> response, Action<string> OnFailure)
        {
            // TODO : Add access token
           
            string userAccessToken = $"Bearer {GetAccessToken()}";
            Debug.Log($"request url - {requestUrl}".ToAqua().ToBold());
            byte[] formdata = param.data;
            var request = UnityWebRequest.Put(requestUrl, formdata);
            request.SetRequestHeader(RESTApiConstants.XAPIKEY, userAccessToken);
            StartCoroutine(_WaitForRequest(request, response, OnFailure, 100));
        }
        #endregion

        #region Patch Request
        /// <summary>
        /// Patch Request with Extra Requestheaders
        /// </summary>
        /// <param name="requestUrl"></param>
        /// <param name="requestHeaders"></param>
        /// <param name="response"></param>
        /// <param name="OnFailure"></param>
        public void PatchRequest(string requestUrl, byte[] requestBody, Dictionary<string, object> requestHeaders, Action<UnityWebRequest> response, Action<string> OnFailure)
        {
            // TODO : update request body
            Debug.Log($"request url - {requestUrl}".ToAqua().ToBold());
            
            string userAccessToken = $"Bearer {GetAccessToken()}";
            string requestBodyString = JsonConvert.SerializeObject(requestHeaders);
            byte[] requestBodyData = System.Text.Encoding.UTF8.GetBytes(requestBodyString);
            UnityWebRequest request = UnityWebRequest.Put(requestUrl, requestBodyData);
            request.method = "PATCH";
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader(RESTApiConstants.XAPIKEY, userAccessToken);
            request.SetRequestHeader("Content-length", (requestBodyData.Length.ToString()));
            //if (requestHeaders != null)
            //{
            //    foreach (var keyValuePair in requestHeaders)
            //    {
            //        Debug.Log($"[{keyValuePair.Key}]:[{keyValuePair.Value}]".ToYellow());
            //        request.SetRequestHeader(keyValuePair.Key, keyValuePair.Value.ToString());
            //    }
            //}
            StartCoroutine(_WaitForRequest(request, response, OnFailure));
        }

        public void PatchRequestWithMedia(string requestUrl, WWWForm param, Action<UnityWebRequest> response, Action<string> OnFailure)
        {
            // TODO : Add access token
          
            string userAccessToken = $"Bearer {GetAccessToken()}";
            Debug.Log($"request url - {requestUrl}".ToAqua().ToBold());
            byte[] formdata = param.data;
            var request = UnityWebRequest.Put(requestUrl, formdata);
            request.method = "PATCH";
            request.SetRequestHeader(RESTApiConstants.XAPIKEY, userAccessToken);
            StartCoroutine(_WaitForRequest(request, response, OnFailure, 240));
        }
        #endregion

        #region Delete Request
        /// <summary>
        /// Delete request with extra requestheaders
        /// </summary>
        /// <param name="requestUrl"></param>
        /// <param name="param"></param>
        /// <param name="response"></param>
        /// <param name="OnFailure"></param>
        public void DeleteRequest(string requestUrl, Dictionary<string, object> param, Action<UnityWebRequest> response, Action<string> OnFailure)
        {

            string userAccessToken = $"Bearer {GetAccessToken()}";
            UnityWebRequest request = UnityWebRequest.Delete(requestUrl);
            request.SetRequestHeader(RESTApiConstants.XAPIKEY, userAccessToken);
            if (param != null)
            {
                foreach (var keyValuePair in param)
                {
                    Debug.Log($"[{keyValuePair.Key}]:[{keyValuePair.Value}]".ToYellow());
                    request.SetRequestHeader(keyValuePair.Key, keyValuePair.Value.ToString());
                }
            }
            StartCoroutine(_WaitForRequest(request, response, OnFailure));
        }

        /// <summary>
        /// Delete request with only accesstoken as requestheader
        /// </summary>
        /// <param name="requestUrl"></param>
        /// <param name="param"></param>
        /// <param name="response"></param>
        /// <param name="OnFailure"></param>
        public void DeleteRequest(string requestUrl, Action<UnityWebRequest> response, Action<string> OnFailure)
        {
         
            string userAccessToken = $"Bearer {GetAccessToken()}";
            Debug.Log($"request url - {requestUrl}".ToAqua().ToBold());
            var request = UnityWebRequest.Delete(requestUrl);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader(RESTApiConstants.XAPIKEY, userAccessToken);
            StartCoroutine(_WaitForRequest(request, response, OnFailure));
        }
        #endregion

        private static int RequestID = 0;
        private IEnumerator _WaitForRequest(UnityWebRequest apiRequest, Action<UnityWebRequest> response, Action<string> OnFailure, int requestWaitTime = 120)
        {
           
            apiRequest.timeout = requestWaitTime;
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            yield return apiRequest.SendWebRequest();
            RequestID++;
            // string responseJson = string.Empty;
            Debug.Log($"[Response] {apiRequest.downloadHandler.text}".ToOrange().ToBold());
            JObject o = JObject.Parse(apiRequest.downloadHandler.text);
            if (o != null)
            {
                //Debug.Log($"{o["code"]}");
                JToken token = o["code"];
                int code = token.ToObject<int>();
                //if (code == 401)
                //{
                //    Debug.Log("Code is 401 for " +apiRequest.url.ToString());
                //    Debug.Log("Code is 401 for " + apiRequest.result.ToString());
                //    response?.Invoke(apiRequest);
                //}
                //else
                //{
                switch (apiRequest.result)
                {
                    case UnityWebRequest.Result.ConnectionError:
                    case UnityWebRequest.Result.DataProcessingError:
                        Debug.Log($"[Error]: {apiRequest.error}".ToRed());
                        Debug.Log($"[ResponseTime]: {stopwatch.ElapsedMilliseconds}".ToRed());
                        Debug.Log($"[RestAPIErrorResponse]: {apiRequest.error}".ToRed());
                        var dataprocessingErrorResponse = JsonConvert.DeserializeObject<ResponseData<FailureResponse>>(apiRequest.downloadHandler.text);
                        OnFailure($"{dataprocessingErrorResponse.message}");
                        Debug.Log($"data processing error message - {dataprocessingErrorResponse.message}");
                        break;
                    case UnityWebRequest.Result.ProtocolError:
                        Debug.Log($"[HTTP Error]: {apiRequest.error}".ToRed());
                        Debug.Log($"[ResponseTime]: {stopwatch.ElapsedMilliseconds}".ToRed());
                        Debug.Log($"[RestAPIErrorResponse]: {apiRequest.error}".ToRed());
                        var protocolErrorResponse = JsonConvert.DeserializeObject<ResponseData<FailureResponse>>(apiRequest.downloadHandler.text);
                        OnFailure($"{protocolErrorResponse.message}");
                        Debug.Log($"protocol error message - {protocolErrorResponse.message}");
                        break;
                    case UnityWebRequest.Result.Success:
                        response?.Invoke(apiRequest);
                        break;
                }
                // }
            }
            if (apiRequest != null) apiRequest.Dispose();
           
        }

        private static byte[] _ConstructByteArray(Dictionary<string, object> parameters) => System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(parameters));

        public string GetAccessToken()
        {
            return accessToken;
        }
    }
}