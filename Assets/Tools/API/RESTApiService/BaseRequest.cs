using System;
using System.Collections.Generic;
using API.Core;
using UnityEngine;

namespace API
{
    internal class BaseRequest
    {
        #region DECLARACTIONS

        protected Dictionary<string, object> param = new Dictionary<string, object>();
        protected string methodName;
        #endregion

        #region PUBLIC METHODS

        internal BaseRequest()
        {
            this.param = new Dictionary<string, object>();
        }

        internal void GetRequest<T>(Action<ResponseData<T>> onSuccess, Action<string> onFailure = default)
        {
            RESTApiService.GetRequest<ResponseData<T>>(methodName, param, onSuccess, onFailure);
        }

        internal void GetRequest(Action<string> onSuccess, Action<string> onFailure = default)
        {
            RESTApiService.GetRequest(methodName, onSuccess, onFailure);
        }

        internal void PostRequest<T>(Action<ResponseData<T>> onSuccess, Action<string> onFailure = default)
        {
            RESTApiService.PostRequest<ResponseData<T>>(methodName, constructParam(), onSuccess, onFailure);
        }

        internal void PostRequest(Action<string> onSuccess, Action<string> onFailure = default)
        {
            RESTApiService.PostRequest(methodName, constructParam(), onSuccess, onFailure);
        }

        internal void PostRequestForMedia<T>(WWWForm formData, Action<ResponseData<T>> onSuccess, Action<string> onFailure = default)
        {
            RESTApiService.PostRequestForMedia<ResponseData<T>>(methodName, formData, onSuccess, onFailure);
        }

        internal void PostRequest<T>(string jsonData, Action<ResponseData<T>> onSuccess, Action<string> onFailure = default)
        {
            RESTApiService.PostRequest(methodName, jsonData, onSuccess, onFailure);
        }

        internal void PutRequestForMedia<T>(WWWForm formData, Action<ResponseData<T>> onSuccess, Action<string> onFailure = default)
        {
            RESTApiService.PutRequestForMedia<ResponseData<T>>(methodName, formData, onSuccess, onFailure);
        }

        internal void PatchRequest<T>(Action<ResponseData<T>> onSuccess, Action<string> onFailure = default)
        {
            RESTApiService.PatchRequest(methodName, param, onSuccess, onFailure);
        }

        internal void PatchRequestWithMedia<T>(WWWForm formData, Action<ResponseData<T>> onSuccess, Action<string> onFailure = default)
        {
            RESTApiService.PatchRequestWithMedia<ResponseData<T>>(methodName, formData, onSuccess, onFailure);
        }

        internal void PutRequest<T>(Action<ResponseData<T>> onSuccess, Action<string> onFailure = default)
        {
            RESTApiService.PutRequest(methodName, param, onSuccess, onFailure);
        }

        internal void DeleteRequest(Action<string> onSuccess, Action<string> onFailure = default)
        {
            RESTApiService.DeleteRequest(methodName, onSuccess, onFailure);
        }

        // internal void PutRequestForMedia<T>(WWWForm formData, Action<ResponseData<T>> onSuccess, Action<string> onFailure = default)
        // {
        //     RESTApiService.PutRequestForMedia<ResponseData<T>>(methodName, formData, onSuccess, onFailure);
        // }

        // internal void PatchRequest<T>(Action<ResponseData<T>> onSuccess, Action<string> onFailure = default)
        // {
        //     RESTApiService.PatchRequest(methodName, param, onSuccess, onFailure);
        // }

        // internal void PutRequest<T>(Action<ResponseData<T>> onSuccess, Action<string> onFailure = default)
        // {
        //     RESTApiService.PutRequest(methodName, param, onSuccess, onFailure);
        // }

        // internal void DeleteRequest(Action<string> onSuccess, Action<string> onFailure = default)
        // {
        //     RESTApiService.DeleteRequest(methodName, onSuccess, onFailure);
        // }

        internal void DeleteRequest<T>(Action<ResponseData<T>> onSuccess, Action<string> onFailure = default)
        {
            RESTApiService.DeleteRequest<ResponseData<T>>(methodName, onSuccess, onFailure);
        }

        private WWWForm constructParam()
        {
            WWWForm _form = new WWWForm();

            if (param != null && param.Count > 0)
            {
                foreach (var p in param)
                {
                    _form.AddField(p.Key, p.Value.ToString());
                }
            }
            return _form;
        }
        #endregion
    }
}