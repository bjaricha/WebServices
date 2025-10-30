using System;

using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;


namespace EvenOddStudents
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var postData = new SendPostRequest
            {
                Name = "Brian Jaricha",
                Age = 50,
                Country = "Zimbabwe",
                Id = 20036
            };

            var client = new HttpClient();
            client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");

            var json = JsonSerializer.Serialize(postData);
            var content = new StringContent(json, Encoding.UTF8,"application/json");
        }
    }
}
