using FrontADEA.Modelos;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Text;
using System.Linq;

namespace FrontADEA.Servicios
{
    public class AppiClient
    {
        private readonly HttpClient _http;

        public AppiClient(string baseUrl)
        {
            _http = new HttpClient();
            _http.BaseAddress = new Uri(baseUrl); // "http://localhost:8080/api/"
        }

        // --- LOGIN ---
        public async Task<LoginResponse?> LoginAsync(string login, string password)
        {
            var payload = new
            {
                login = login,
                password = password
            };

            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var res = await _http.PostAsync("auth/login", content);

            if (!res.IsSuccessStatusCode)
            {
                var txt = await res.Content.ReadAsStringAsync();
                throw new Exception($"Login fallido: {res.StatusCode} {txt}");
            }

            var responseJson = await res.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<LoginResponse>(responseJson);

        }

        // --- LISTAR POR STATUS ---
        public async Task<List<Users>> GetUsersAsync()
        {
            try
            {
                var res = await _http.GetAsync("usuarios");
                var responseString = await res.Content.ReadAsStringAsync();

                if (!res.IsSuccessStatusCode)
                    return new List<Users>();

                return JsonConvert.DeserializeObject<List<Users>>(responseString) ?? new List<Users>();
            }
            catch
            {
                return new List<Users>();
            }
        }

        // --- CREAR ---
        public async Task<Users?> CreateUserAsync(Users user)
        {
            // Solo enviar los campos que el backend necesita obligatoriamente
            var payload = new
            {
                login = user.Login,
                password = user.Password,   // obligatorio
                nombre = user.Nombre,
                apellidoPaterno = user.ApellidoPaterno,
                apellidoMaterno = user.ApellidoMaterno,
                email = user.Email,
                cliente = user.Cliente
                // No enviar Status, FchAlta, FchBaja, FechaModificacion, Intentos, NoAcceso
            };

            var json = JsonConvert.SerializeObject(payload);
            Console.WriteLine("JSON Enviado: " + json);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync("usuarios", content);
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Error al crear usuario: {response.StatusCode} - {result}");
            }

            return JsonConvert.DeserializeObject<Users>(result);
        }

        // --- ACTUALIZAR ---
        public async Task<Users?> UpdateUserAsync(string login, Users user)
        {
            user.FechaModificacion = DateTime.Now;

            var json = JsonConvert.SerializeObject(user, new JsonSerializerSettings
            {
                ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver(),
                NullValueHandling = NullValueHandling.Ignore
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PutAsync($"usuarios/{login}", content);
            var result = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Error al modificar usuario: {response.StatusCode} - {result}");
            }
            return JsonConvert.DeserializeObject<Users>(result);
        }

        // --- ELIMINAR ---
        public async Task<bool> DeleteUserAsync(string login)
        {
            try
            {
                var res = await _http.DeleteAsync($"usuarios/{Uri.EscapeDataString(login)}");
                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

    }
}
