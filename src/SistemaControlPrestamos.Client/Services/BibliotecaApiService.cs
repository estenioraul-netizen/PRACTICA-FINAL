using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using SistemaControlPrestamos.Application.DTOs;

namespace SistemaControlPrestamos.Client.Services;

public class BibliotecaApiService(HttpClient http)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Task<List<LibroDto>> ObtenerLibrosAsync() => GetAsync<List<LibroDto>>("api/libros");
    public Task<EstudianteDto[]> ObtenerEstudiantesArrayAsync() => GetAsync<EstudianteDto[]>("api/estudiantes");
    public async Task<List<EstudianteDto>> ObtenerEstudiantesAsync() => (await ObtenerEstudiantesArrayAsync()).ToList();
    public Task<List<PrestamoDto>> ObtenerPrestamosAsync() => GetAsync<List<PrestamoDto>>("api/prestamos");

    public Task<LibroDto> CrearLibroAsync(RegistrarLibroRequest request) => PostAsync<LibroDto>("api/libros", request);
    public Task<LibroDto> ActualizarLibroAsync(int id, ActualizarLibroRequest request) => PutAsync<LibroDto>($"api/libros/{id}", request);
    public Task EliminarLibroAsync(int id) => DeleteAsync($"api/libros/{id}");

    public Task<EstudianteDto> CrearEstudianteAsync(RegistrarEstudianteRequest request) => PostAsync<EstudianteDto>("api/estudiantes", request);
    public Task<EstudianteDto> ActualizarEstudianteAsync(int id, ActualizarEstudianteRequest request) => PutAsync<EstudianteDto>($"api/estudiantes/{id}", request);
    public Task EliminarEstudianteAsync(int id) => DeleteAsync($"api/estudiantes/{id}");

    public Task<PrestamoDto> CrearPrestamoAsync(RegistrarPrestamoRequest request) => PostAsync<PrestamoDto>("api/prestamos", request);
    public Task<PrestamoDto> RegistrarDevolucionAsync(int id) => PostAsync<PrestamoDto>($"api/prestamos/{id}/devolucion", new RegistrarDevolucionRequest());

    private async Task<T> GetAsync<T>(string url)
    {
        using var response = await http.GetAsync(url);
        return await LeerRespuesta<T>(response);
    }

    private async Task<T> PostAsync<T>(string url, object body)
    {
        using var response = await http.PostAsJsonAsync(url, body);
        return await LeerRespuesta<T>(response);
    }

    private async Task<T> PutAsync<T>(string url, object body)
    {
        using var response = await http.PutAsJsonAsync(url, body);
        return await LeerRespuesta<T>(response);
    }

    private async Task DeleteAsync(string url)
    {
        using var response = await http.DeleteAsync(url);
        if (!response.IsSuccessStatusCode) throw await CrearError(response);
    }

    private static async Task<T> LeerRespuesta<T>(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode) throw await CrearError(response);
        var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
        return result ?? throw new InvalidOperationException("El servidor devolvió una respuesta vacía.");
    }

    private static async Task<Exception> CrearError(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        try
        {
            using var json = JsonDocument.Parse(content);
            if (json.RootElement.TryGetProperty("mensaje", out var mensaje))
                return new InvalidOperationException(mensaje.GetString() ?? "Ocurrió un error.");
            if (json.RootElement.TryGetProperty("title", out var title))
                return new InvalidOperationException(title.GetString() ?? "Ocurrió un error.");
        }
        catch (JsonException) { }
        return new InvalidOperationException($"Error HTTP {(int)response.StatusCode}: {content}");
    }
}
