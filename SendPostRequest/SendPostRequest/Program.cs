using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace SendPostRequest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var postData = new PostData
            {
                Name = "Brian Jaricha",
                Address = "51 Christo Avenue Olivedale Randburg",
                Age = 50

            };


            var client = new HttpClient();

            client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
            //Transform PostData object to Json so we can send Json to API

            var json = JsonSerializer.Serialize(postData);
            //Create string content that we can send to the API
            var content = new StringContent(json, Encoding.UTF8, "Application/Json");
            //Using the content object to post to the API
            // "posts" is the api endpoint and the "Result" will be our response
            var response = client.PostAsync("posts", content).Result;
            if (response.IsSuccessStatusCode)
            {
                //To resolve the issue of lowercases properties
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var responseContent = response.Content.ReadAsStringAsync().Result;
                Console.WriteLine(responseContent);

                // Now to turn the "responseContent" into a C# object
                var postResponse = JsonSerializer.Deserialize<PostResponse>(responseContent, options);
               // Console.WriteLine("Id :" + postResponse.Id);
            }
            else
            {
                Console.WriteLine("Error" + response.StatusCode);
            }

            



        }
    }
}
