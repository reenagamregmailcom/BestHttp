using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using API.Core;
using UnityEngine;
using UnityEngine.Networking;
using System.Threading.Tasks;
using Utilities;

namespace API
{
    public class RESTApiService
    {
        private static RESTApiConnector communicator;
       

        /// <summary>
        /// Init REST services.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void _ServiceInit()
        {
            communicator = RESTApiConnector.Get;
      
        }

        /// <summary>
        /// Get request without parameter and give you generic response.
        /// Access token by default added in the request. 
        /// </summary>
        /// <param name="requestMethod"></param>
        /// <param name="OnSuccess"></param>
        /// <param name="OnFailure"></param>
        /// <typeparam name="T"></typeparam>
        public static void GetRequest<T>(string requestMethod, Action<T> OnSuccess, Action<string> OnFailure = default(Action<string>)) where T : ResponseMessage
        {
            Debug.LogFormat("[GETRequest<T>]: {0}".ToYellow(), requestMethod);
            if (!InternetConnection.IsAvailable)
            {
                _InvokeFailure(OnFailure, RESTApiConstants.INTERNET_NOT_AVAILABLE);
                return;
            }
            communicator.GetRequest(requestMethod, (responseMsg) =>
            {
                _GetResponse<T>(responseMsg, OnSuccess, OnFailure);
            }, OnFailure);
        }

        /// <summary>
        /// Get request without parameter and give you string response.
        /// Access token by default added in the request.
        /// </summary>
        /// <param name="requestMethod"></param>
        /// <param name="OnCallback"></param>
        /// <param name="OnFailure"></param>
        public static void GetRequest(string requestMethod, Action<string> OnCallback, Action<string> OnFailure = default(Action<string>))
        {
            Debug.LogFormat("[GetRequest]: {0}".ToYellow(), requestMethod);
            if (!InternetConnection.IsAvailable)
            {
                _InvokeFailure(OnFailure, RESTApiConstants.INTERNET_NOT_AVAILABLE);
                return;
            }
            communicator.GetRequest(requestMethod, (request) =>
            {
                var jsonObj = Newtonsoft.Json.Linq.JObject.Parse(request.downloadHandler.text);
                var code = (int)jsonObj["code"];
                if (code != 1)
                {
                    _InvokeFailure(OnFailure, jsonObj["message"].ToString());
                }
                else
                {
                    if (OnCallback != null)
                        OnCallback.Invoke(request.downloadHandler.text);
                }
            }, OnFailure);
        }

        /// <summary>
        /// Get request with parameter and give you generic response.
        /// Access token by default added in the request.
        /// </summary>
        /// <param name="requestMethod"></param>
        /// <param name="param"></param>
        /// <param name="OnSuccess"></param>
        /// <param name="OnFailure"></param>
        /// <typeparam name="T"></typeparam>
        public static void GetRequest<T>(string requestMethod, Dictionary<string, object> param, Action<T> OnSuccess, Action<string> OnFailure = default(Action<string>)) where T : ResponseMessage
        {
            Debug.LogFormat("[GETRequest<T>]: {0}".ToYellow(), requestMethod);
            if (!InternetConnection.IsAvailable)
            {
                _InvokeFailure(OnFailure, RESTApiConstants.INTERNET_NOT_AVAILABLE);
                return;
            }

            communicator.GetRequest(requestMethod + _ConstructParams(param), (responseMsg) =>
            {
                _GetResponse<T>(responseMsg, OnSuccess, OnFailure);
            }, OnFailure);
        }

        /// <summary>
        /// Post request with parameter.
        /// It will provide you generic response.
        /// </summary>
        /// <param name="requestMethod"></param>
        /// <param name="param"></param>
        /// <param name="OnSuccess"></param>
        /// <param name="OnFailure"></param>
        /// <typeparam name="T"></typeparam>
        public static void PostRequest<T>(string requestMethod, WWWForm param, Action<T> OnSuccess, Action<string> OnFailure = default(Action<string>)) where T : ResponseMessage
        {
            Debug.LogFormat("[POSTRequest]: {0}".ToYellow(), requestMethod);

            if (!InternetConnection.IsAvailable)
            {
                _InvokeFailure(OnFailure, RESTApiConstants.INTERNET_NOT_AVAILABLE);
                return;
            }
            communicator.PostRequest(requestMethod, param, (responseMsg) =>
            {
                _GetResponse<T>(responseMsg, OnSuccess, OnFailure);
            }, OnFailure);
        }

        /// <summary>
        /// Post request with parameter.
        /// It will give you string response.
        /// </summary>
        /// <param name="requestMethod"></param>
        /// <param name="param"></param>
        /// <param name="OnCallback"></param>
        /// <param name="OnFailure"></param>
        public static void PostRequest(string requestMethod, WWWForm param, Action<string> OnCallback, Action<string> OnFailure = default(Action<string>))
        {
            Debug.LogFormat("[POSTRequest]: {0} : {1}".ToYellow(), requestMethod, JsonConvert.SerializeObject(param));
            if (!InternetConnection.IsAvailable)
            {
                _InvokeFailure(OnFailure, RESTApiConstants.INTERNET_NOT_AVAILABLE);
                return;
            }
            communicator.PostRequest(requestMethod, param, (request) =>
            {
                var jsonObj = Newtonsoft.Json.Linq.JObject.Parse(request.downloadHandler.text);

                var code = (int)jsonObj["code"];
                if (code != 1)
                {
                    _InvokeFailure(OnFailure, jsonObj["message"].ToString());
                }
                else
                {
                    if (OnCallback != null)
                        OnCallback.Invoke(request.downloadHandler.text);
                }
            }, OnFailure);
        }

        public static void PostRequest<T>(string requestMethod, string jsonData, Action<T> onSuccess, Action<string> onFailure = default) where T : ResponseMessage
        {    
            Debug.LogFormat("[POSTRequest]: {0}".ToYellow(), requestMethod);    
            if (!InternetConnection.IsAvailable)    
            {        
                _InvokeFailure(onFailure, RESTApiConstants.INTERNET_NOT_AVAILABLE);        
                return;    
            }    
            communicator.PostRequest(requestMethod, jsonData, (responseMsg) =>    
            {        
                _GetResponse<T>(responseMsg, onSuccess, onFailure);    
            }, onFailure);
        }

        public static void PostRequestForMedia<T>(string requestMethod, WWWForm param, Action<T> OnSuccess, Action<string> OnFailure = default(Action<string>)) where T : ResponseMessage
        {
            Debug.LogFormat("[POSTRequest for media upload]: {0}".ToYellow(), requestMethod);
            if (!InternetConnection.IsAvailable)
            {
                _InvokeFailure(OnFailure, RESTApiConstants.INTERNET_NOT_AVAILABLE);
                return;
            }
            communicator.PostRequestForMedia(requestMethod, param, (responseMsg) =>
            {
                _GetResponse<T>(responseMsg, OnSuccess, OnFailure);
            }, OnFailure);
        }

        public static void PutRequestForMedia<T>(string requestMethod, WWWForm param, Action<T> OnSuccess, Action<string> OnFailure = default(Action<string>)) where T : ResponseMessage
        {
            Debug.LogFormat("[PUTRequest for media upload]: {0}".ToYellow(), requestMethod);
            if (!InternetConnection.IsAvailable)
            {
                _InvokeFailure(OnFailure, RESTApiConstants.INTERNET_NOT_AVAILABLE);
                return;
            }
            communicator.PutRequestForMedia(requestMethod, param, (responseMsg) =>
            {
                _GetResponse<T>(responseMsg, OnSuccess, OnFailure);
            }, OnFailure);
        }

        public static void PatchRequest<T>(string requestMethod, Dictionary<string, object> requestHeaders, Action<T> OnCallback, Action<string> OnFailure = default(Action<string>)) where T : ResponseMessage
        {
            Debug.LogFormat("[PATCHRequest]: {0}".ToYellow(), requestMethod);
            if (!InternetConnection.IsAvailable)
            {
                _InvokeFailure(OnFailure, RESTApiConstants.INTERNET_NOT_AVAILABLE);
                return;
            }
            communicator.PatchRequest(requestMethod, _ConstructByteArray(requestHeaders), requestHeaders, (request) =>
            {
                _GetResponse<T>(request, OnCallback, OnFailure);
            }, OnFailure);
        }

        public static void PatchRequestWithMedia<T>(string requestMethod, WWWForm param, Action<T> OnSuccess, Action<string> OnFailure = default(Action<string>)) where T : ResponseMessage
        {
            Debug.LogFormat("[PATCHRequest for media upload]: {0}".ToYellow(), requestMethod);
            if (!InternetConnection.IsAvailable)
            {
                _InvokeFailure(OnFailure, RESTApiConstants.INTERNET_NOT_AVAILABLE);
                return;
            }
            communicator.PatchRequestWithMedia(requestMethod, param, (responseMsg) =>
            {
                _GetResponse<T>(responseMsg, OnSuccess, OnFailure);
            }, OnFailure);
        }

        public static void PutRequest<T>(string requestMethod, Dictionary<string, object> requestHeaders, Action<T> OnCallback, Action<string> OnFailure = default(Action<string>)) where T : ResponseMessage
        {
            Debug.LogFormat("[PUTRequest]: {0}".ToYellow(), requestMethod);
            Debug.Log($"request headers - {requestHeaders.Count}");
            if (!InternetConnection.IsAvailable)
            {
                _InvokeFailure(OnFailure, RESTApiConstants.INTERNET_NOT_AVAILABLE);
                return;
            }
            communicator.PutRequest(requestMethod, _ConstructByteArray(requestHeaders), requestHeaders, (request) =>
            {
                _GetResponse<T>(request, OnCallback, OnFailure);
            }, OnFailure);
        }

        public static void DeleteRequest<T>(string requestMethod, Action<T> OnSuccess, Action<string> OnFailure = default(Action<string>)) where T : ResponseMessage
        {
            if (!InternetConnection.IsAvailable)
            {
                _InvokeFailure(OnFailure, RESTApiConstants.INTERNET_NOT_AVAILABLE);
                return;
            }
            communicator.DeleteRequest(requestMethod, (responseMsg) =>
            {
                _GetResponse<T>(responseMsg, OnSuccess, OnFailure);
            }, OnFailure);
        }

        public static void DeleteRequest(string requestMethod, Action<string> OnCallback, Action<string> OnFailure = default(Action<string>))
        {
            if (!InternetConnection.IsAvailable)
            {
                _InvokeFailure(OnFailure, RESTApiConstants.INTERNET_NOT_AVAILABLE);
                return;
            }
            communicator.DeleteRequest(requestMethod, (request) =>
            {
                var jsonObj = Newtonsoft.Json.Linq.JObject.Parse(request.downloadHandler.text);
                var code = (int)jsonObj["code"];
                if (code != 1)
                {
                    _InvokeFailure(OnFailure, jsonObj["message"].ToString());
                }
                else
                {
                    if (OnCallback != null)
                        OnCallback.Invoke(request.downloadHandler.text);
                }
            }, OnFailure);
        }

        /// <summary>
        /// Failure cases handling method.
        /// </summary>
        /// <param name="OnFailure"></param>
        /// <param name="reason"></param>
        private static void _InvokeFailure(Action<string> OnFailure, string reason)
        {
            if (OnFailure != null)
            {
                OnFailure.Invoke(reason);
            }
        }

        /// <summary>
        /// Get response from UnityWebRequest.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="OnSuccess"></param>
        /// <param name="OnFailure"></param>
        /// <typeparam name="U"></typeparam>
        private static void _GetResponse<U>(UnityWebRequest request, Action<U> OnSuccess, Action<string> OnFailure) where U : ResponseMessage
        {
            if (request.responseCode == 0)
            {
                _InvokeFailure(OnFailure, request.error);
            }
            else
            {
                try
                {
                    var json = request.downloadHandler.text;
                    ResponseData<U> responseData = JsonConvert.DeserializeObject<ResponseData<U>>(json);
                    if (responseData == null || responseData.data == null)
                    {
                        _InvokeFailure(OnFailure, responseData.data.message);
                    }
                    else if (responseData.code == (int)RESTApiConstants.BadRequestType.Success || responseData.code == (int)RESTApiConstants.BadRequestType.UnauthorizedUser)
                    {
                        if (OnSuccess != null)
                            OnSuccess.Invoke(JsonConvert.DeserializeObject<U>(json));
                    }
                    else
                    {
                        _InvokeFailure(OnFailure, responseData.data.message);
                    }

                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogException(ex);
                    _InvokeFailure(OnFailure, RESTApiConstants.BadRequestType.SomethingWentWrong.ToString());
                }
            }
        }

    

    

        public static async Task<Texture2D> GetRemoteTexture( string url )
        {
            using( UnityWebRequest www = UnityWebRequestTexture.GetTexture(url) )
            {
                // begin request:
                var asyncOp = www.SendWebRequest();

                // await until it's done: 
                while( asyncOp.isDone==false )
                    await Task.Delay( 1000/30 );//30 hertz
                
                // read results:
                //if( www.isNetworkError || www.isHttpError || www.result != )
                if( www.result!=UnityWebRequest.Result.Success )// for Unity >= 2020.1
                {
                    // log error:
                    #if DEBUG
                    Debug.Log( $"{www.error}, URL:{www.url}" );
                    #endif
                    
                    // nothing to return on error:
                    return null;
                }
                else
                {
                    Debug.Log("Done loading image : "+www.result);
                    // return valid results:
                    return DownloadHandlerTexture.GetContent(www);
                }
            }
        }

        /// <summary>
        /// Construct API request parameters.
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private static string _ConstructParams(Dictionary<string, object> param)
        {
            string comb_params = "?";

            foreach (var item in param)
            {
                comb_params += item.Key.ToString() + "=" + item.Value.ToString() + "&";
            }
            if (comb_params.EndsWith("&"))
                comb_params.Remove(comb_params.Length - 1, 1);
            return comb_params;
        }

        
        private static byte[] _ConstructByteArray(Dictionary<string, object> parameters) => System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(parameters));
    }
}