using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGate.DBL
{
    public class RestApiClient : IDisposable
    {
        private HttpWebRequest webRequest;
        private string url;
        private RequestType requestType;
        private bool _disposed;
        private Dictionary<string, string> _headers = new Dictionary<string, string>();
        private string _LogFile;

        public RestApiClient(string url, RequestType requestType, string logFile = "")
        {
            this.url = url;
            this.requestType = requestType;
            this._LogFile = logFile;
            //webRequest = (HttpWebRequest)WebRequest.Create(this.url);
            //webRequest.ContentType ="application/xml";

        }

        public RestApiClient(string url, RequestType requestType, Dictionary<string, string> headers, string logFile = "")
        {
            this.url = url;
            this.requestType = requestType;
            _headers = headers;
            this._LogFile = logFile;

            //this.url = url;
            //this.requestType = requestType;
            //webRequest = (HttpWebRequest)WebRequest.Create(url);
            ////webRequest.ContentType = "application/xml";

            ////---- Add headers
            //if (headers != null)
            //    foreach (var h in headers)
            //    {
            //        webRequest.Headers.Add(h.Key, h.Value);
            //    }
        }

        public async Task<HttpResult> SendRequestAsync(string requestData, ContentType contentTypes = ContentType.JSON)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //var handler = new HttpClientHandler { AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate };
                var handler = new HttpClientHandler
                {
                    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                    // // Bypass SSL certificate validation
                    ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
                };

                using (var httpClient = new HttpClient(handler))
                {
                    var contentType = new MediaTypeWithQualityHeaderValue("application/json");
                    if (contentTypes == ContentType.XML)
                    {
                        contentType = new MediaTypeWithQualityHeaderValue("application/xml");
                    }
                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    httpClient.DefaultRequestHeaders.Accept.Add(contentType);
                    httpClient.DefaultRequestHeaders.Add("User-Agent", "OrionGateSTPA");

                    HttpContent httpContent = null;
                    if (requestType == RequestType.Post)
                    {

                        if (contentTypes == ContentType.XML)
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/xml");

                        }
                        else
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/json");
                        }
                    }
                    else
                    {
                        if (contentTypes == ContentType.XML)
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/xml");
                        }
                        else
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/json");
                        }
                        if (!string.IsNullOrEmpty(requestData))
                        {
                            var qParams = requestData.JsonToQuery();
                            url += qParams;
                        }
                    }

                    var request = new HttpRequestMessage()
                    {
                        RequestUri = new Uri(url),
                        Method = requestType == RequestType.Post ? HttpMethod.Post : HttpMethod.Get,
                        Content = httpContent,

                    };

                    //---- Add headers
                    if (_headers != null)
                        foreach (var h in _headers)
                        {
                            request.Headers.Add(h.Key, h.Value);
                        }

                    //request.ClientCertificates.Add( );
                    //--- Send the request
                    Log.Infor(_LogFile, "HttpClient: Request -> ", JsonConvert.SerializeObject(request));
                    var response = await httpClient.SendAsync(request);
                    Log.Infor(_LogFile, "HttpClient: Response -> ", JsonConvert.SerializeObject(response));
                    int statusCode = (int)response.StatusCode;
                    if (response.IsSuccessStatusCode)
                    {
                        var responseData = await response.Content.ReadAsStringAsync();
                        return new HttpResult { Success = true, Data = responseData };
                    }
                    else
                    {
                        var responseData = await response.Content.ReadAsStringAsync();
                        return new HttpResult
                        {
                            Success = false,
                            Exception = new Exception(response.ReasonPhrase),
                            Data = responseData,
                            StatusCode = statusCode
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(_LogFile, "HttpClient: Exception ", ex);
                return new HttpResult { Success = false, Exception = ex };
            }
        }

        public async Task<HttpResult> SendRequestNCBAAsync(string requestData, ContentType contentTypes = ContentType.JSON)
        {
            try
            {
                var handler = new HttpClientHandler
                {
                    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                    // // Bypass SSL certificate validation
                    ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
                };
                //Attach Cert
                //handler.ClientCertificates.Add(clientCert);                 
                //ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using (var httpClient = new HttpClient(handler))
                {
                    var contentType = new MediaTypeWithQualityHeaderValue("application/json");
                    if (contentTypes == ContentType.XML)
                    {
                        contentType = new MediaTypeWithQualityHeaderValue("application/xml");
                    }
                    //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    //ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    httpClient.DefaultRequestHeaders.Accept.Add(contentType);
                    httpClient.DefaultRequestHeaders.Add("User-Agent", "OrionGateSTPA");

                    HttpContent httpContent = null;
                    if (requestType == RequestType.Post)
                    {

                        if (contentTypes == ContentType.XML)
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/xml");

                        }
                        else
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/json");
                        }
                    }
                    else
                    {
                        if (contentTypes == ContentType.XML)
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/xml");
                        }
                        else
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/json");
                        }
                        if (!string.IsNullOrEmpty(requestData))
                        {
                            var qParams = requestData.JsonToQuery();
                            url += qParams;
                        }
                    }

                    var request = new HttpRequestMessage()
                    {
                        RequestUri = new Uri(url),
                        Method = requestType == RequestType.Post ? HttpMethod.Post : HttpMethod.Get,
                        Content = httpContent,

                    };

                    //---- Add headers
                    //if (_headers != null)
                    //    foreach (var h in _headers)
                    //    {
                    //        request.Headers.Add(h.Key, h.Value);
                    //    }

                    //request.ClientCertificates.Add( );
                    //--- Send the request
                    //Log.Infor(_LogFile, "HttpClient-SendRequestNCBAAsync(): Request -> ", JsonConvert.SerializeObject(request));
                    var response = await httpClient.SendAsync(request);
                    //Log.Infor(_LogFile, "HttpClient-SendRequestNCBAAsync(): Response -> ", JsonConvert.SerializeObject(response));
                    int statusCode = (int)response.StatusCode;
                    if (response.IsSuccessStatusCode)
                    {
                        var responseData = await response.Content.ReadAsStringAsync();
                        return new HttpResult { Success = true, Data = responseData };
                    }
                    else
                    {
                        var responseData = await response.Content.ReadAsStringAsync();
                        return new HttpResult
                        {
                            Success = false,
                            Exception = new Exception(response.ReasonPhrase),
                            Data = responseData,
                            StatusCode = statusCode
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(_LogFile, "HttpClient-SendRequestNCBAAsync(): Exception ", ex);
                return new HttpResult { Success = false, Exception = ex };
            }
        }

        public async Task<HttpResult> SendRequestMTNAsync(string requestData, X509Certificate2 clientCert, ContentType contentTypes = ContentType.JSON)
        {
            try
            {

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                // Create an HttpClientHandler and set client certificate
                var handler = new HttpClientHandler { AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate };
                //Attach Cert
                handler.ClientCertificates.Add(clientCert);

                // Allow all SSL certificates (for testing purposes only)
                handler.ServerCertificateCustomValidationCallback =
                    (HttpRequestMessage message, X509Certificate2 cert, X509Chain chain, SslPolicyErrors errors) => true;

                using (var httpClient = new HttpClient(handler))
                {
                    var contentType = new MediaTypeWithQualityHeaderValue("application/json");
                    if (contentTypes == ContentType.XML)
                    {
                        contentType = new MediaTypeWithQualityHeaderValue("application/xml");
                    }

                    //ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    httpClient.DefaultRequestHeaders.Accept.Add(contentType);
                    httpClient.DefaultRequestHeaders.Add("User-Agent", "OrionGateSTPA");

                    HttpContent httpContent = null;
                    if (requestType == RequestType.Post)
                    {

                        if (contentTypes == ContentType.XML)
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/xml");

                        }
                        else
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/json");
                        }
                    }
                    else
                    {
                        if (contentTypes == ContentType.XML)
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/xml");
                        }
                        else
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/json");
                        }
                        if (!string.IsNullOrEmpty(requestData))
                        {
                            var qParams = requestData.JsonToQuery();
                            url += qParams;
                        }
                    }

                    var request = new HttpRequestMessage()
                    {
                        RequestUri = new Uri(url),
                        Method = requestType == RequestType.Post ? HttpMethod.Post : HttpMethod.Get,
                        Content = httpContent,

                    };

                    //---- Add headers
                    if (_headers != null)
                        foreach (var h in _headers)
                        {
                            request.Headers.Add(h.Key, h.Value);
                        }

                    //request.ClientCertificates.Add( );
                    //--- Send the request
                    Log.Infor(_LogFile, "SendRequestMTNAsync: Request -> ", JsonConvert.SerializeObject(request));
                    var response = await httpClient.SendAsync(request);
                    Log.Infor(_LogFile, "SendRequestMTNAsync: Response -> ", JsonConvert.SerializeObject(response));
                    int statusCode = (int)response.StatusCode;
                    if (response.IsSuccessStatusCode)
                    {
                        var responseData = await response.Content.ReadAsStringAsync();
                        return new HttpResult { Success = true, Data = responseData };
                    }
                    else
                    {
                        var responseData = await response.Content.ReadAsStringAsync();
                        return new HttpResult
                        {
                            Success = false,
                            Exception = new Exception(response.ReasonPhrase),
                            Data = responseData,
                            StatusCode = statusCode
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(_LogFile, "SendRequestMTNAsync: Exception ", ex);
                return new HttpResult { Success = false, Exception = ex };
            }
        }

        public async Task<HttpResult> SendRequestToRswitchAsync(string requestData, ContentType contentTypes = ContentType.JSON)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var handler = new HttpClientHandler
                {
                    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                    // // Bypass SSL certificate validation
                    ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
                };

                using (var httpClient = new HttpClient(handler))
                {
                    var contentType = new MediaTypeWithQualityHeaderValue("application/json");
                    if (contentTypes == ContentType.XML)
                    {
                        contentType = new MediaTypeWithQualityHeaderValue("application/xml");
                    }

                    httpClient.DefaultRequestHeaders.Accept.Clear();

                    httpClient.DefaultRequestHeaders.Accept.Add(contentType);
                    httpClient.DefaultRequestHeaders.Add("User-Agent", "OrionGateSTPA");

                    HttpContent httpContent = null;
                    if (requestType == RequestType.Post)
                    {
                        if (contentTypes == ContentType.XML)
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/xml");
                        }
                        else
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/json");
                        }
                    }
                    else
                    {
                        if (contentTypes == ContentType.XML)
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/xml");
                        }
                        else
                        {
                            httpContent = new StringContent(requestData, Encoding.UTF8, "application/json");
                        }
                        if (!string.IsNullOrEmpty(requestData))
                        {
                            var qParams = requestData.JsonToQuery();
                            url += qParams;
                        }
                    }

                    var request = new HttpRequestMessage()
                    {
                        RequestUri = new Uri(url),
                        Method = requestType == RequestType.Post ? HttpMethod.Post : HttpMethod.Get,
                        Content = httpContent,
                    };

                    //---- Add headers
                    if (_headers != null)
                        foreach (var h in _headers)
                        {
                            request.Headers.Add(h.Key, h.Value);
                        }

                    //--- Send the request
                    //Log.Infor(_LogFile, "HttpClient: Request -> ", JsonConvert.SerializeObject(request));
                    var response = await httpClient.SendAsync(request);
                    //Log.Infor(_LogFile, "HttpClient: Response -> ", JsonConvert.SerializeObject(response));
                    int statusCode = (int)response.StatusCode;
                    if (response.IsSuccessStatusCode)
                    {
                        var responseData = await response.Content.ReadAsStringAsync();
                        return new HttpResult { Success = true, Data = responseData };
                    }
                    else
                    {
                        var responseData = await response.Content.ReadAsStringAsync();
                        return new HttpResult
                        {
                            Success = false,
                            Exception = new Exception(response.ReasonPhrase),
                            Data = responseData,
                            StatusCode = statusCode
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(_LogFile, "SendRequestToRswitchAsync: Exception ", ex);
                return new HttpResult { Success = false, Exception = ex };
            }
        }

        public string SendRequest2(string requestData, out Exception error)
        {
            error = null;
            webRequest.Method = requestType == RequestType.Post ? "POST" : "GET";
            try
            {
                byte[] bytes = null;
                if (!string.IsNullOrEmpty(requestData))
                {
                    bytes = System.Text.Encoding.ASCII.GetBytes(requestData);
                    webRequest.ContentLength = bytes.Length;
                    using (Stream os = webRequest.GetRequestStream())
                    {
                        os.Write(bytes, 0, bytes.Length);
                    }
                }

                HttpWebResponse response;
                response = (HttpWebResponse)webRequest.GetResponse();
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    Stream responseStream = response.GetResponseStream();
                    string responseStr = new StreamReader(responseStream).ReadToEnd();
                    return responseStr;
                }
                else
                {
                    error = new Exception(response.StatusDescription);
                    return "Error!";
                }
            }
            catch (WebException wex)
            {
                if (wex.Response == null)
                {
                    error = new Exception(wex.Message);
                }
                else
                {
                    using (var stream = wex.Response.GetResponseStream())
                    {
                        using (var reader = new StreamReader(stream))
                        {
                            string respContent = reader.ReadToEnd();
                            if (!string.IsNullOrEmpty(respContent))
                            {
                                error = new Exception(respContent, wex);
                            }
                            else
                                error = wex;
                        }
                    }
                }
                webRequest.Abort();
                return string.Empty;
            }
            catch (Exception ex)
            {
                error = ex;
                webRequest.Abort();
                return string.Empty;
            }
            finally
            {

            }
        }

        public enum RequestType { Get = 0, Post = 1 }

        public enum ContentType { XML = 0, JSON = 1 }

        public class HttpResult
        {
            public bool Success { get; set; }
            public string Data { get; set; }
            public Exception Exception { get; set; }
            public int StatusCode { get; set; }
        }

        public void Dispose()
        {
            dispose(true);
            GC.SuppressFinalize(this);
        }

        private void dispose(bool disposing)
        {
            if (!_disposed)
            {
                _disposed = true;
            }
        }

        ~RestApiClient()
        {
            dispose(false);
        }
    }


}
