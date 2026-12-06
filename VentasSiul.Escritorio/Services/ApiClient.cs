using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using VentasSiul.Escritorio.Helpers;
using VentasSiul.Models.DTOs;
using System.IO;
using VentasSiul.Models.Entities;

namespace VentasSiul.Escritorio.Services
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://localhost:5091/api/";

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ApiClient()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(BaseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            if (!string.IsNullOrEmpty(SessionHelper.Token))
            {
                SetToken(SessionHelper.Token);
            }
        }

        public void SetToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        // ==================== AUTENTICACION ====================
        public async Task<LoginResponseDTO?> LoginAsync(string usuario, string password)
        {
            var loginData = new { Usuario = usuario, Password = password };
            var json = JsonSerializer.Serialize(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("auth/login", content);

            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<LoginResponseDTO>(responseBody, _jsonOptions);

                if (result != null && !string.IsNullOrEmpty(result.Token))
                {
                    SetToken(result.Token);
                }
                return result;
            }

            var errorBody = await response.Content.ReadAsStringAsync();
            throw new Exception($"Error de autenticacion: {errorBody}");
        }

        // ==================== CATEGORIAS ====================
        public async Task<List<CategoriaDTO>> GetCategoriasAsync()
        {
            var response = await _httpClient.GetAsync("categorias");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<CategoriaDTO>>(json, _jsonOptions)
                ?? new List<CategoriaDTO>();
        }

        public async Task<CategoriaDTO> CrearCategoriaAsync(CategoriaCreateDTO dto)
        {
            var response = await _httpClient.PostAsJsonAsync("categorias", dto);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<CategoriaDTO>(json, _jsonOptions) ?? new CategoriaDTO();
        }

        public async Task<bool> ActualizarCategoriaAsync(int id, CategoriaUpdateDTO dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"categorias/{id}", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarCategoriaAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"categorias/{id}");
            return response.IsSuccessStatusCode;
        }

        // ==================== PRODUCTOS ====================
        public async Task<List<ProductoDTO>> GetProductosAsync()
        {
            var response = await _httpClient.GetAsync("productos");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ProductoDTO>>(json, _jsonOptions)
                ?? new List<ProductoDTO>();
        }

        public async Task<ProductoDTO?> GetProductoPorIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"productos/{id}");
            if (!response.IsSuccessStatusCode)
                return null;
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ProductoDTO>(json, _jsonOptions);
        }

        public async Task<ProductoDTO?> GetProductoPorCodigoAsync(string codigo)
        {
            var response = await _httpClient.GetAsync($"productos/codigo/{codigo}");
            if (!response.IsSuccessStatusCode)
                return null;
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ProductoDTO>(json, _jsonOptions);
        }

        public async Task<ProductoDTO> CrearProductoAsync(ProductoCreateDTO dto)
        {
            var response = await _httpClient.PostAsJsonAsync("productos", dto);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ProductoDTO>(json, _jsonOptions) ?? new ProductoDTO();
        }

        public async Task<bool> ActualizarProductoAsync(int id, ProductoUpdateDTO dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"productos/{id}", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarProductoAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"productos/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ActualizarStockAsync(int id, int cantidad)
        {
            var response = await _httpClient.PatchAsJsonAsync($"productos/{id}/stock", cantidad);
            return response.IsSuccessStatusCode;
        }
        // ==================== UPLOAD IMAGEN ====================
        public async Task<string?> SubirImagenAsync(string rutaArchivoLocal)
        {
            try
            {
                using var form = new MultipartFormDataContent();
                using var fileStream = File.OpenRead(rutaArchivoLocal);
                using var fileContent = new StreamContent(fileStream);

                fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
                form.Add(fileContent, "file", Path.GetFileName(rutaArchivoLocal));

                var response = await _httpClient.PostAsync("productos/upload-image", form);

                if (!response.IsSuccessStatusCode)
                    return null;

                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<UploadImageResponse>(json, _jsonOptions);
                return result?.ImagenUrl;
            }
            catch
            {
                return null;
            }
        }

        // Clase para respuesta
        public class UploadImageResponse
        {
            public string? ImagenUrl { get; set; }
        }

        // ==================== CLIENTES ====================
        public async Task<List<ClienteDTO>> GetClientesAsync()
        {
            var response = await _httpClient.GetAsync("clientes");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ClienteDTO>>(json, _jsonOptions)
                ?? new List<ClienteDTO>();
        }

        public async Task<ClienteDTO?> GetClientePorIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"clientes/{id}");
            if (!response.IsSuccessStatusCode)
                return null;
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ClienteDTO>(json, _jsonOptions);
        }

        public async Task<ClienteDTO> CrearClienteAsync(ClienteCreateDTO dto)
        {
            var response = await _httpClient.PostAsJsonAsync("clientes", dto);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ClienteDTO>(json, _jsonOptions) ?? new ClienteDTO();
        }

        public async Task<bool> ActualizarClienteAsync(int id, ClienteUpdateDTO dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"clientes/{id}", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarClienteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"clientes/{id}");
            return response.IsSuccessStatusCode;
        }

        // ==================== PROVEEDORES ====================
        public async Task<List<ProveedorDTO>> GetProveedoresAsync()
        {
            var response = await _httpClient.GetAsync("proveedores");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ProveedorDTO>>(json, _jsonOptions)
                ?? new List<ProveedorDTO>();
        }

        public async Task<ProveedorDTO> CrearProveedorAsync(ProveedorCreateDTO dto)
        {
            var response = await _httpClient.PostAsJsonAsync("proveedores", dto);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ProveedorDTO>(json, _jsonOptions) ?? new ProveedorDTO();
        }

        public async Task<bool> ActualizarProveedorAsync(int id, ProveedorUpdateDTO dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"proveedores/{id}", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarProveedorAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"proveedores/{id}");
            return response.IsSuccessStatusCode;
        }

        // ==================== VENTAS ====================
        public async Task<List<VentaDTO>> GetVentasAsync()
        {
            var response = await _httpClient.GetAsync("ventas");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<VentaDTO>>(json, _jsonOptions)
                ?? new List<VentaDTO>();
        }

        public async Task<VentaDTO?> GetVentaPorIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"ventas/{id}");
            if (!response.IsSuccessStatusCode)
                return null;
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<VentaDTO>(json, _jsonOptions);
        }

        public async Task<VentaDTO> CrearVentaAsync(VentaCreateDTO dto)
        {
            var response = await _httpClient.PostAsJsonAsync("ventas", dto);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<VentaDTO>(json, _jsonOptions) ?? new VentaDTO();
        }

        public async Task<bool> RegistrarPagoAsync(int ventaId, RegistrarPagoDTO dto)
        {
            var response = await _httpClient.PostAsJsonAsync($"ventas/{ventaId}/pagos", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> MarcarEntregadaAsync(int ventaId)
        {
            var response = await _httpClient.PostAsync($"ventas/{ventaId}/entregar", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> CancelarVentaAsync(int ventaId, CancelarVentaDTO dto)
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, $"ventas/{ventaId}")
            {
                Content = JsonContent.Create(dto)
            };
            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        // ==================== COMPRAS ====================
        public async Task<List<CompraDTO>> GetComprasAsync()
        {
            var response = await _httpClient.GetAsync("compras");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<CompraDTO>>(json, _jsonOptions)
                ?? new List<CompraDTO>();
        }

        public async Task<CompraDTO> CrearCompraAsync(CompraCreateDTO dto)
        {
            var response = await _httpClient.PostAsJsonAsync("compras", dto);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<CompraDTO>(json, _jsonOptions) ?? new CompraDTO();
        }
    }
}