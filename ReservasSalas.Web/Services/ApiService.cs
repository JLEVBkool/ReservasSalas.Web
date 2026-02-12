public class ApiService
{
    private readonly HttpClient _http;

    public ApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Sala>> GetSalas()
    {
        return await _http.GetFromJsonAsync<List<Sala>>("api/Salas");
    }

    public async Task<List<Grupo>> GetGrupos()
    {
        return await _http.GetFromJsonAsync<List<Grupo>>("api/Grupos");
    }

    public async Task CrearReservacion(Reservacion reservacion)
    {
        var response = await _http.PostAsJsonAsync("api/Reservaciones", reservacion);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }


    }


    public async Task<List<Reservacion>>GetReservaciones()
    {
        return await _http.GetFromJsonAsync<List<Reservacion>>("api/Reservaciones") ?? new List<Reservacion>();


    }

    // SALAS

    public async Task CrearSala(Sala sala)
    {
        var response = await _http.PostAsJsonAsync("api/Salas", sala);

        if (!response.IsSuccessStatusCode)
            throw new Exception(await response.Content.ReadAsStringAsync());
    }

    public async Task ActualizarSala(Sala sala)
    {
        var response = await _http.PutAsJsonAsync($"api/Salas/{sala.Id}", sala);

        if (!response.IsSuccessStatusCode)
            throw new Exception(await response.Content.ReadAsStringAsync());
    }

    public async Task EliminarSala(int id)
    {
        var response = await _http.DeleteAsync($"api/Salas/{id}");

        if (!response.IsSuccessStatusCode)
            throw new Exception(await response.Content.ReadAsStringAsync());
    }

    // GRUPOS

    public async Task CrearGrupo(Grupo grupo)
    {
        var response = await _http.PostAsJsonAsync("api/Grupos", grupo);

        if (!response.IsSuccessStatusCode)
            throw new Exception(await response.Content.ReadAsStringAsync());
    }

    public async Task ActualizarGrupo(Grupo grupo)
    {
        var response = await _http.PutAsJsonAsync($"api/Grupos/{grupo.Id}", grupo);

        if (!response.IsSuccessStatusCode)
            throw new Exception(await response.Content.ReadAsStringAsync());
    }

    public async Task EliminarGrupo(int id)
    {
        var response = await _http.DeleteAsync($"api/Grupos/{id}");

        if (!response.IsSuccessStatusCode)
            throw new Exception(await response.Content.ReadAsStringAsync());
    }


}
