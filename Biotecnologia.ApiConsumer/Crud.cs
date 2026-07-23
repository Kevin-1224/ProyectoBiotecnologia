using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Zoologico.Modelos;

namespace Zoologico.ApiConsumer
{
    public static class CrudConfig
    {
        public static string CurrentUserEmail { get; set; } = string.Empty;
    }

    public static class Crud<T>
    {
        public static string UrlBase = "http://localhost:5051/api/";

        private static string GetEndpoint()
        {
            var name = typeof(T).Name;

            // Usuarios y autenticación
            if (name == "Usuario") return $"{UrlBase}Usuarios";
            if (name == "Rol") return $"{UrlBase}Catalogos/roles";
            if (name == "TipoIdentificacion") return $"{UrlBase}Catalogos/tiposidentificacion";
            if (name == "Genero") return $"{UrlBase}Taxonomia/generos";

            // Jerarquía taxonómica completa
            if (name == "Dominio") return $"{UrlBase}Taxonomia/dominios";
            if (name == "Reino") return $"{UrlBase}Taxonomia/reinos";
            if (name == "Filo") return $"{UrlBase}Taxonomia/filos";
            if (name == "Clase") return $"{UrlBase}Taxonomia/clases";
            if (name == "Orden") return $"{UrlBase}Taxonomia/ordenes";

            // Taxonomía simplificada
            if (name == "Familia") return $"{UrlBase}Taxonomia/familias";
            if (name == "TipoPlanta") return $"{UrlBase}Taxonomia/tiposplanta";
            if (name == "Especie") return $"{UrlBase}Taxonomia/especies";

            // Plantas madre
            if (name == "PlantaMadre") return $"{UrlBase}PlantasMadres";

            // Proyectos
            if (name == "Proyecto") return $"{UrlBase}Proyectos";
            if (name == "ProyectoUsuario") return $"{UrlBase}Proyectos";

            // Lotes de cultivo y catálogos
            if (name == "LoteCultivo") return $"{UrlBase}LotesCultivo";
            if (name == "FaseCultivo") return $"{UrlBase}Catalogos/fasescultivo";
            if (name == "TipoCultivo") return $"{UrlBase}Catalogos/tiposcultivo";
            if (name == "MedioCultivo") return $"{UrlBase}Catalogos/medioscultivo";
            if (name == "UbicacionFisica") return $"{UrlBase}Catalogos/ubicaciones";
            if (name == "GeneroUsuario") return $"{UrlBase}Catalogos/generosusuarios";

            // Operaciones
            if (name == "MonitoreoFitosanitario") return $"{UrlBase}Operaciones/monitoreos";
            if (name == "PermisoAmbiental") return $"{UrlBase}Operaciones/permisos";
            if (name == "Documento") return $"{UrlBase}Operaciones/documentos";
            if (name == "TareaOperativa") return $"{UrlBase}Operaciones/tareas";

            // Equipos
            if (name == "Equipo") return $"{UrlBase}Equipos";
            if (name == "ReservaEquipo") return $"{UrlBase}Equipos/reservas";
            if (name == "Reactivo") return $"{UrlBase}Equipos/reactivos";

            // Auditoría
            if (name == "Bitacora") return $"{UrlBase}Bitacoras";

            return $"{UrlBase}{name}s";
        }

        private static HttpClient CreateClient()
        {
            var client = new HttpClient();
            if (!string.IsNullOrEmpty(CrudConfig.CurrentUserEmail))
            {
                client.DefaultRequestHeaders.Add("X-User-Email", CrudConfig.CurrentUserEmail);
            }
            return client;
        }

        // POST
        public static ApiResult<T> Create(T data)
        {
            try
            {
                using (var httpClient = CreateClient())
                {
                    var json = JsonConvert.SerializeObject(data);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = httpClient.PostAsync(GetEndpoint(), content).Result;
                    json = response.Content.ReadAsStringAsync().Result;
                    
                    if (response.IsSuccessStatusCode)
                    {
                        var newData = JsonConvert.DeserializeObject<ApiResult<T>>(json);
                        return newData;
                    }
                    else
                    {
                        var failData = JsonConvert.DeserializeObject<ApiResult<T>>(json);
                        return failData ?? ApiResult<T>.Fail($"Error: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                return ApiResult<T>.Fail(ex.Message);
            }
        }

        // GET ALL
        public static ApiResult<List<T>> ReadAll()
        {
            try
            {
                using (var httpClient = CreateClient())
                {
                    var response = httpClient.GetAsync(GetEndpoint()).Result;
                    var json = response.Content.ReadAsStringAsync().Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var data = JsonConvert.DeserializeObject<ApiResult<List<T>>>(json);
                        return data;
                    }
                    else
                    {
                        return ApiResult<List<T>>.Fail($"Error: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                return ApiResult<List<T>>.Fail(ex.Message);
            }
        }

        // GET BY ID
        public static ApiResult<T> ReadById(string id)
        {
            try
            {
                using (var httpClient = CreateClient())
                {
                    var response = httpClient.GetAsync($"{GetEndpoint()}/{id}").Result;
                    var json = response.Content.ReadAsStringAsync().Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var data = JsonConvert.DeserializeObject<ApiResult<T>>(json);
                        return data;
                    }
                    else
                    {
                        var failData = JsonConvert.DeserializeObject<ApiResult<T>>(json);
                        return failData ?? ApiResult<T>.Fail($"Error: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                return ApiResult<T>.Fail(ex.Message);
            }
        }

        // GET by custom sub-route (e.g., "ByLote/5")
        public static ApiResult<List<T>> ReadByRoute(string route)
        {
            try
            {
                using (var httpClient = CreateClient())
                {
                    var response = httpClient.GetAsync($"{GetEndpoint()}/{route}").Result;
                    var json = response.Content.ReadAsStringAsync().Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var data = JsonConvert.DeserializeObject<ApiResult<List<T>>>(json);
                        return data;
                    }
                    else
                    {
                        return ApiResult<List<T>>.Fail($"Error: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                return ApiResult<List<T>>.Fail(ex.Message);
            }
        }

        // Custom Login endpoint for Usuario
        public static ApiResult<Usuario> ExecuteLogin(string email, string password)
        {
            try
            {
                using (var httpClient = CreateClient())
                {
                    var payload = JsonConvert.SerializeObject(new { Email = email, Contrasena = password });
                    var content = new StringContent(payload, Encoding.UTF8, "application/json");
                    var response = httpClient.PostAsync($"{GetEndpoint()}/login", content).Result;
                    var json = response.Content.ReadAsStringAsync().Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var data = JsonConvert.DeserializeObject<ApiResult<Usuario>>(json);
                        return data;
                    }
                    else
                    {
                        var failData = JsonConvert.DeserializeObject<ApiResult<Usuario>>(json);
                        return failData ?? ApiResult<Usuario>.Fail($"Error: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                return ApiResult<Usuario>.Fail(ex.Message);
            }
        }

        // PUT
        public static ApiResult<bool> Update(string id, T data)
        {
            try
            {
                using (var httpClient = CreateClient())
                {
                    var json = JsonConvert.SerializeObject(data);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = httpClient.PutAsync($"{GetEndpoint()}/{id}", content).Result;
                    json = response.Content.ReadAsStringAsync().Result;
                    if (response.IsSuccessStatusCode)
                    {
                        return ApiResult<bool>.Ok(true);
                    }
                    else
                    {
                        return ApiResult<bool>.Fail($"Error {response.StatusCode}: {json}");
                    }
                }
            }
            catch (Exception ex)
            {
                return ApiResult<bool>.Fail(ex.Message);
            }
        }

        // DELETE
        public static ApiResult<bool> Delete(string id)
        {
            try
            {
                using (var httpClient = CreateClient())
                {
                    var response = httpClient.DeleteAsync($"{GetEndpoint()}/{id}").Result;
                    var json = response.Content.ReadAsStringAsync().Result;
                    if (response.IsSuccessStatusCode)
                    {
                        return ApiResult<bool>.Ok(true);
                    }
                    else
                    {
                        var failResult = JsonConvert.DeserializeObject<ApiResult<bool>>(json);
                        return failResult ?? ApiResult<bool>.Fail($"Error: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                return ApiResult<bool>.Fail(ex.Message);
            }
        }
    }
}
