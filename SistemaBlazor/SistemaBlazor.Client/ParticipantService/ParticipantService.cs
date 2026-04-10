using SistemaBlazor.Models;
using System.Net.Http.Json;

namespace SistemaBlazor.Client.ParticipantService
{
    public class ParticipantService
    {
        private readonly HttpClient _httpClient;

        public ParticipantService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Participant>> Initialize()
        {
            return await _httpClient.GetFromJsonAsync<List<Participant>>("api/Participant");
        }

        public async Task<bool> AddAsync(Participant participant)
        {
            var add = await _httpClient.PostAsJsonAsync($"api/Participant",participant);

            if(!add.IsSuccessStatusCode)
            {
                var erro = add.Content.ReadAsStringAsync();

                Console.WriteLine($"Erro : {erro}.");
            }

            return add.IsSuccessStatusCode;
        }

        public async Task<bool>EditAsync(Participant participant)
        {
            var edit = await _httpClient.PutAsJsonAsync($"api/Participant/{participant.Id}",participant);

            if (!edit.IsSuccessStatusCode)
            {
                var erro = await edit.Content.ReadAsStringAsync();

                Console.WriteLine($"Erro API:{erro}");
                Console.WriteLine(edit.StatusCode);
            }

            return edit.IsSuccessStatusCode;
        }

        public async Task<bool>Delete(Participant participant)
        {
            var remove = await _httpClient.DeleteAsync($"api/Participant/{participant.Id}");

            if(!remove.IsSuccessStatusCode)
            {
                var erro = remove.Content.ReadAsStringAsync();

                Console.WriteLine($"Erro: {erro}");
            }

            return remove.IsSuccessStatusCode;
        }
    }
}
