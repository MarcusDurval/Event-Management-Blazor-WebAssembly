
using Microsoft.Extensions.Logging;
using SistemaBlazor.Models;
using System.Net.Http.Json;

namespace SistemaBlazor.Client.EnrollmentService
{
    public class EnrollmentService
    {
        private readonly HttpClient _http;

        public EnrollmentService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Enrollment>> Initialize()
        {
            return await _http.GetFromJsonAsync<List<Enrollment>>("api/Enrollment");
        }

        public async Task<bool>addAsync(Enrollment @enrollment)
        {
            var data = await _http.PostAsJsonAsync($"api/Enrollment", @enrollment);
            

            return data.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(Enrollment enrollment)
        {
            var remove = await _http.DeleteAsync($"api/Enrollment/{enrollment.Id}");

            return remove.IsSuccessStatusCode;
        }

        public async Task<bool> EditAsync(Enrollment enrollment)
        {
            var edit = await _http.PutAsJsonAsync($"api/Enrollment/{enrollment.Id}",enrollment);

            if (!edit.IsSuccessStatusCode)
            {
                var erro = await edit.Content.ReadAsStringAsync();

                Console.WriteLine($"Erro API:{erro}");
            }

            return edit.IsSuccessStatusCode;
        }
    }
}
