using System.Net;
using System.Text.Json;
using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using StorySpoilerSystem.Models;



namespace StorySpoilerSystem

{
    [TestFixture]
    public class StorySpoilerSystem

       {

        private RestClient client;
        private static string createdStoryId;
        private const string baseUrl = "https://d3s5nxhwblsjbi.cloudfront.net";

        [OneTimeSetUp]
        public void Setup()
        {
            string token = GetJwtToken("MayaX99", "nmkio789");

            var options = new RestClientOptions(baseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            };
            client = new RestClient(options);


        }

        private string GetJwtToken(string username, string password)
        {
            var loginClient = new RestClient(baseUrl);
            var request = new RestRequest("/api/User/Authentication", Method.Post);

            request.AddJsonBody(new { username, password });
            var response = loginClient.Execute(request);
            var json = JsonSerializer.Deserialize<JsonElement>(response.Content);
            return json.GetProperty("accessToken").GetString() ?? string.Empty;
        }


        //All Test
        [Test, Order(1)]

        public void CreateStorySpoiler_ShouldReturnCreated()
        {
            var storySpoiler = new
            {
                Title = "New StorySpoiler",
                Description = "Interesting new story spoiler item",
                Url = ""
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(storySpoiler);
            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            var json = JsonSerializer.Deserialize<JsonElement>(response.Content);
            createdStoryId = json.GetProperty("storyId").GetString() ?? string.Empty;
            Assert.That(createdStoryId, Is.Not.Null.And.Not.Empty, "Story ID should not be null or empty.");
        }

        [Test, Order(2)]

        public void EditStorySpoiler_WithValidId_ShouldReturnOk()
        {

            
            var request = new RestRequest($"/api/Story/Edit/{createdStoryId}", Method.Put);
            request.AddJsonBody(new { title = "NUnit Edited Story", description = "The story was edited by a test." });

            var response = client.Execute(request);

            
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var responseObject = JsonSerializer.Deserialize<JsonElement>(response.Content);
            Assert.That(responseObject.GetProperty("msg").GetString(), Is.EqualTo("Successfully edited"));
        }



        [Test, Order(3)]

        public void GetAllStorySpoiler_ShouldReturnArray()
        {
            var request = new RestRequest("/api/Story/All", Method.Get);
            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var json = JsonSerializer.Deserialize<JsonElement>(response.Content);

            Assert.That(json.EnumerateArray().Any(), Is.True);

        }


        [Test, Order(4)]

        public void DeleteStorySpoiler_ShoudReturnOk()
        {
            
            var request = new RestRequest($"/api/Story/Delete/{createdStoryId}", Method.Delete);

            var response = client.Execute(request);

            
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var responseObject = JsonSerializer.Deserialize<JsonElement>(response.Content);
            Assert.That(responseObject.GetProperty("msg").GetString(), Is.EqualTo("Deleted successfully!"));
        }




        [Test, Order(5)]

        public void CreateStorySpoiler_WithoutRequiredFields_ShouldFail()
        {

            
            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(new { title = "Incomplete Story" });

            var response = client.Execute(request);

            
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }



        [Test, Order(6)]
        public void EditNonExistingStorySpoiler_ShouldFail()
        {
            
            string nonExistentId = "non-existent-story-id";
            var request = new RestRequest($"/api/Story/Edit/{nonExistentId}", Method.Put);
            request.AddJsonBody(new { title = "Non-existent", description = "This should fail." });

            var response = client.Execute(request);

           
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

            var responseObject = JsonSerializer.Deserialize<JsonElement>(response.Content);
            Assert.That(responseObject.GetProperty("msg").GetString(), Is.EqualTo("No spoilers..."));
        }

        [Test, Order(7)]
        public void DeleteNonExistingStorySpoiler_ShouldFail()
        {
            
            string nonExistentId = "non-existent-story-id";
            var request = new RestRequest($"/api/Story/Delete/{nonExistentId}", Method.Delete);

            var response = client.Execute(request);

           
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            var responseObject = JsonSerializer.Deserialize<JsonElement>(response.Content);
            Assert.That(responseObject.GetProperty("msg").GetString(), Is.EqualTo("Unable to delete this story spoiler!"));
        }











        [OneTimeTearDown]
        public void Cleanup()
        {
            client?.Dispose();
        }

      
    }
}