using Ecommerce.DTO;
using Ecommerce.WebAssembly.Servicios.Contrato;
using System.Net.Http.Json;

namespace Ecommerce.WebAssembly.Servicios.implementacion;

public class DashboardServicio(HttpClient httpClient) : IDashboardServicio
{

    private readonly HttpClient _httpClient = httpClient;

    public async Task<ResponseDTO<DashboardDTO>> Resumen()
    {
        return await _httpClient.GetFromJsonAsync<ResponseDTO<DashboardDTO>>($"Dashboard/Resumen");
    }
}
