using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SuporteWpfCliente.Models;

namespace SuporteWpfCliente.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private string? _token;

        public ApiService()
        {
            _httpClient = new HttpClient
            {
                // API em desenvolvimento está rodando em http://localhost:5080
                BaseAddress = new Uri("http://localhost:5080")
            };
        }

        public void SetToken(string token)
        {
            _token = token;
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public string? GetToken() => _token;

        public async Task<T?> GetAsync<T>(string url)
        {
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return default;
            
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(json);
        }

        public async Task<HttpResponseMessage> PostAsync<T>(string url, T data)
        {
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            return await _httpClient.PostAsync(url, content);
        }

        public async Task<HttpResponseMessage> PutAsync<T>(string url, T data)
        {
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            return await _httpClient.PutAsync(url, content);
        }

        public async Task<HttpResponseMessage> DeleteAsync(string url)
        {
            return await _httpClient.DeleteAsync(url);
        }

        // Métodos específicos para Chamados
        public async Task<List<Chamado>> ObterChamadosAsync()
        {
            return await GetAsync<List<Chamado>>("/api/chamados") ?? new List<Chamado>();
        }

        public async Task ExcluirChamadoAsync(int id)
        {
            var response = await DeleteAsync($"/api/chamados/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
