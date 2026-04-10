using SistemaBlazor.Models;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace SistemaBlazor.Service
{
    public class ServiceEvent
    {
        private readonly HttpClient _http;

        public ServiceEvent(HttpClient httpClient)
        {
            _http = httpClient;
        }

        public async Task<List<Event>> GetAsync()
        {
            return await _http.GetFromJsonAsync<List<Event>>("api/Events");
        }

       

        public async Task<bool> DeleteAsync(Event @event)
        {
             var delete = await _http.DeleteAsync($"api/Events/{@event.Id}");

            return delete.IsSuccessStatusCode;
        }

        public async Task<bool> CreateAsync(Event @event)
        {
            var dataCreate =  await _http.PostAsJsonAsync($"api/Events",@event);

            return dataCreate.IsSuccessStatusCode;
        }

        public async Task<bool> AlterAsync(Event events)
        {
            
            var resposta = await _http.PutAsJsonAsync($"api/Events/{events.Id}",events);

            return resposta.IsSuccessStatusCode;

           
        }
    }
}
