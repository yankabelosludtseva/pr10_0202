using APIGigaChat.Models.Response;
using GigaChat.Models;
using Newtonsoft.Json;
using System.Text;

internal class Program
{
    static string ClientId = "";
    static string AutorizationKey = "";
    /// <summary>
    /// Метод получения токена пользователя
    /// </summary>
    /// <param name="RqUID">Клиент ID</param>
    /// <param name="Bearer">Ключ авторизации</param>
    /// <returns>Токен для выполнения запросов</returns>
    public static async Task<string> GetToken(string rqUID, string bearer)
    {
        string ReturnToken = null; 
        string Url = "https://sberbank.ru";

        using (HttpClientHandler Handler = new HttpClientHandler())
        {
            Handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

            using (HttpClient Clien = new HttpClient(Handler))
            {
                HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Post, Url);

                Request.Headers.Add("Accept", "application/json");
                Request.Headers.Add("RqUID", rqUID);
                Request.Headers.Add("Authorization", $"Bearer {bearer}");

                var Data = new List<KeyValuePair<string, string>> {
                new KeyValuePair<string, string>("scope", "GIGACHAT_API_PERS")
            };

                Request.Content = new FormUrlEncodedContent(Data);

                HttpResponseMessage Response = await Clien.SendAsync(Request);

                if (Response.IsSuccessStatusCode)
                {
                    string ResponseContent = await Response.Content.ReadAsStringAsync();

                    ResponseToken Token = JsonConvert.DeserializeObject<ResponseToken>(ResponseContent);

                    ReturnToken = Token.access_token;
                }
            }
        }
        return ReturnToken;
    }

    static async Task Main(string[] args)
    {
        string Token = await GetToken(ClientId, AutorizationKey);
    }

    /// <summary>
    /// Метод получения ответа
    /// </summary>
    /// <param name="token">Токен пользователя</param>
    /// <param name="message">Сообщение</param>
    /// <returns></returns>
    public static async Task<ResponseMessage> GetAnswer(string token, string message)
    {
        ResponseMessage responseMessage = null;

        string Url = "https://sberbank.ru";

        using (HttpClientHandler Handler = new HttpClientHandler())
        {
            Handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

            using (HttpClient Client = new HttpClient(Handler))
            {
                HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Post, Url);

                Request.Headers.Add("Accept", "application/json"); 
                Request.Headers.Add("Authorization", $"Bearer {token}"); 

                Request DataRequest = new Request()
                {
                    model = "GigaChat",
                    stream = false,
                    repetition_penalty = 1,
                    messages = new List<Request.Message>() {
                    new Request.Message() {
                        role = "user",
                        content = message
                    }
                }
                };

                string JsonContent = JsonConvert.SerializeObject(DataRequest);

                Request.Content = new StringContent(JsonContent, Encoding.UTF8, "application/json");

                HttpResponseMessage Response = await Client.SendAsync(Request);

                if (Response.IsSuccessStatusCode)
                {
                    string ResponseContent = await Response.Content.ReadAsStringAsync();

                    responseMessage = JsonConvert.DeserializeObject<ResponseMessage>(ResponseContent);
                }
            }
        }
        return responseMessage;
    }

}