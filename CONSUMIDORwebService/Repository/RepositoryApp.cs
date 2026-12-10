using CONSUMIDORwebService.Model;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace CONSUMIDORwebService.Repository
{
    public class RepositoryApp
    {
        private readonly HttpClient _httpClient;

        public RepositoryApp()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7284/");
        }

        // Mètode per buscar tots els genres
        public async Task<List<GenreDTO>> GetGenresAsync()
        {
            // Cridem a la ruta de la API que retorna els artistes ordenats
            var response = await _httpClient.GetAsync("api/genresOrderByName");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var genres = JsonSerializer.Deserialize<List<GenreDTO>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // Si artistes es null tornem una llista nova buida.
            return genres ?? new List<GenreDTO>();
        }

        public async Task<List<TrackDTO>> GetTracksAsync(int id)
        {
            // Cridem a la ruta de la API que retorna els artistes ordenats
            var response = await _httpClient.GetAsync($"api/genres/{id}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var tracks = JsonSerializer.Deserialize<List<TrackDTO>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // Si artistes es null tornem una llista nova buida.
            return tracks
                ?? new List<TrackDTO>();
        }

        // Per buscar un sol ID o Entre IDs (Fa servir la mateixa ruta)
        public async Task<List<GenreDTO>> GetGenresByIdsAsync(int? id1, int? id2 = null)
        {
            string url = "api/genres";
            if (id1.HasValue && id2.HasValue)
                url += $"?id1={id1}&id2={id2}";
            else if (id1.HasValue)
                url += $"?id1={id1}";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            var genres = JsonSerializer.Deserialize<List<GenreDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return genres ?? new List<GenreDTO>();
        }

        // Per buscar Entre Noms
        public async Task<List<GenreDTO>> GetGenresBetweenNamesAsync(string n1, string n2)
        {
            var response = await _httpClient.GetAsync($"api/genres/name/{n1}/{n2}");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            var genres = JsonSerializer.Deserialize<List<GenreDTO>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return genres ?? new List<GenreDTO>();
        }

        // Mètode per obtenir els països o ciutats on s'han venut les cançons d'un gènere
        public async Task<List<string>> GetLocationsByGenreIdAsync(int idGenre, string type)
        {
            // La teva API espera "city" o "pais"
            var response = await _httpClient.GetAsync($"api/genres/{idGenre}/{type}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var locations = JsonSerializer.Deserialize<List<string>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return locations ?? new List<string>();
        }

        // Mètode per inserir un gènere
        public async Task<bool> CreateGenreAsync(GenreDTO nouGenre)
        {
            var response = await _httpClient.PostAsJsonAsync("api/genres", nouGenre);
            return response.IsSuccessStatusCode;
        }

        // Mètode per modificar un gènere
        public async Task<bool> UpdateGenreAsync(GenreDTO genreModificat)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/genres/{genreModificat.GenreId}", genreModificat);
            return response.IsSuccessStatusCode;
        }

        // Mètode per esborrar NOMÉS si no té cançons
        public async Task<bool> DeleteGenreAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/genres/{id}");
            return response.IsSuccessStatusCode;
        }

        // Mètode per esborrar en cascada (esborrar totalment)
        public async Task<bool> DeleteGenreCascadeAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/genres/{id}/cascade");
            return response.IsSuccessStatusCode;
        }

    }
}
