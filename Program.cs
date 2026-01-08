using ApiConsumePractice.DTO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace ApiConsumePractice
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var apiClient = new ApiClient("https://localhost:7118");

            var users = await apiClient.GetUsersAsync();

            for(int i = 0; i < users.Count; i++)
            {
                Console.WriteLine($"ID: {users[i].Id} - Nome: {users[i].FullName}");
            }

            Console.WriteLine();
            Console.WriteLine();

            /*var user = await apiClient.GetUserByIdAsync(2);
            Console.WriteLine($"ID: {user.Id} - Nome: {user.FullName}");*/

            /*var updatedUser = await apiClient.PatchUserAsync(12, new UserUpdateDto
            {
                FirstName = "Carlos"
            });*/

            //await apiClient.DeleteUserAsync(12);
        }
    }
}

#region jsonplaceholder
/*var client = new HttpClient();

var response = await client.GetAsync("https://jsonplaceholder.typicode.com/posts");

if (response.IsSuccessStatusCode)
    Console.WriteLine("Sucesso");
else
    Console.WriteLine($"Falha: {response.StatusCode}");

var posts = await response.Content.ReadFromJsonAsync<List<Post>>();

for (int i = 0; i <= 5; i++)
{
    Console.WriteLine($"ID: {posts[i].Id} - Title: {posts[i].Title}");
}

Console.ReadLine();*/
#endregion