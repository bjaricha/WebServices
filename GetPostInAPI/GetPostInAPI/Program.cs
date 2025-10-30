using Newtonsoft.Json;
using System.Text;

namespace GetPostInAPI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var client = new HttpClient())
            {
                var endpoint = new Uri("https://jsonplaceholder.typicode.com/posts");
                //This is for getting the results from an API, as a string
                //   var result = client.GetAsync(endpoint).Result;
                //   var finalResult = result.Content.ReadAsStringAsync().Result;

                //Posting

                var newPost = new PostintToAPI
                {
                    Title = "Harare Primary Schools",
                    Body = "Glenview High School",
                    UserId = 2004
                };

                // We need to turn the above object into a json string: We can use the NewtonSoft.json library

                var newPostJson = JsonConvert.SerializeObject(newPost);

                // We now need to create some Http Content (it is a specific type of object in C# which allows specifying a payload in an http post command)

                var payload = new StringContent(newPostJson, Encoding.UTF8, "application/json");
                var result = client.PostAsync(endpoint, payload).Result;
                var finalResult = result.Content.ReadAsStringAsync().Result;
                
            }
        }
    }
}