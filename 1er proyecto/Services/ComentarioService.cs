using _1er_proyecto.DTOs;
using _1er_proyecto.Models;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace _1er_proyecto.Services
{
    public class ComentarioService : IComentarioService
    {
        private readonly HttpClient _httpClient;
        private const string Url = "https://jsonplaceholder.typicode.com/comments";

        public ComentarioService(HttpClient httpClient) => _httpClient = httpClient;

        private async Task<List<ExternalComment>> GetOriginales()
        {
            var res = await _httpClient.GetAsync(Url);
            var json = await res.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ExternalComment>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<ExternalComment>();
        }

        // 1. GET /post/{postId}
        public async Task<object> GetComentariosPorPostAsync(int postId)
        {
            var todos = await GetOriginales();
            var lista = new List<ComentarioDto>();
            foreach (var c in todos)
            {
                if (c.PostId == postId)
                {
                    lista.Add(new ComentarioDto
                    {
                        Id = c.Id,
                        Autor = c.Name,
                        Email = c.Email,
                        EmailValido = Regex.IsMatch(c.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"),
                        Contenido = c.Body,
                        ContenidoResumido = c.Body.Length > 50 ? c.Body.Substring(0, 50) + "..." : c.Body
                    });
                }
            }
            if (lista.Count == 0) return new { mensaje = "El post no tiene comentarios, puede agregar uno" };
            return new { postId, totalComentarios = lista.Count, comentarios = lista };
        }

        // 2. GET /email?dominio={texto}
        public async Task<object> GetByDominioAsync(string dominio)
        {
            var todos = await GetOriginales();
            var filtrados = new List<object>();
            var distribucion = new Dictionary<string, int>();

            foreach (var c in todos)
            {
                if (c.Email.ToLower().Contains(dominio.ToLower()))
                {
                    string d = "@" + c.Email.Split('@')[1];
                    if (distribucion.ContainsKey(d)) distribucion[d]++; else distribucion[d] = 1;

                    filtrados.Add(new
                    {
                        id = c.Id,
                        autor = c.Name,
                        email = c.Email,
                        contenidoResumido = c.Body.Length > 30 ? c.Body.Substring(0, 30) + "..." : c.Body
                    });
                }
            }
            return new { dominioBuscado = dominio, totalEncontrados = filtrados.Count, distribucionPorDominio = distribucion, comentarios = filtrados };
        }

        // 3.ANALISIS ESTADISTICO 
        public async Task<object> GetAnalisisPostAsync(int postId)
        {
            var todos = await GetOriginales();
            var postComments = new List<ExternalComment>();
            foreach (var x in todos) if (x.PostId == postId) postComments.Add(x);
            if (postComments.Count == 0) return null;

            int validos = 0;
            double sumaLen = 0;
            var doms = new Dictionary<string, int>();
            var auts = new Dictionary<string, int>();
            var palabras = new Dictionary<string, int>();

            foreach (var c in postComments)
            {
                if (Regex.IsMatch(c.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) validos++;
                sumaLen += c.Body.Length;

                // Contar Dominios
                string d = "@" + c.Email.Split('@')[1];
                if (doms.ContainsKey(d)) doms[d]++; else doms[d] = 1;

                // Contar Autores
                if (auts.ContainsKey(c.Name)) auts[c.Name]++; else auts[c.Name] = 1;

                // Palabra mas comun
                string[] parts = c.Body.ToLower().Split(new[] { ' ', '\n', '\r', '.', ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var p in parts)
                {
                    if (p.Length > 3)
                    {
                        if (palabras.ContainsKey(p)) palabras[p]++; else palabras[p] = 1;
                    }
                }
            }

            // Buscar la palabra mas comun manualmente
            string topPalabra = ""; int maxPalabra = 0;
            foreach (var kvp in palabras) if (kvp.Value > maxPalabra) { topPalabra = kvp.Key; maxPalabra = kvp.Value; }

            // APLICAMOS EL RECORTE DE TOP 5 Y TOP 3 aqui MISMO
            return new
            {
                postId,
                analisis = new
                {
                    totalComentarios = postComments.Count,
                    emailsValidos = validos,
                    porcentajeValido = ((double)validos / postComments.Count * 100).ToString("N1") + "%",

                    // Ordenamos de mayor a menor y tomamos 5
                    topDominios = doms.OrderByDescending(x => x.Value).Take(5).ToDictionary(x => x.Key, x => x.Value),

                    // Ordenamos de mayor a menor y tomamos 3
                    topAutores = auts.OrderByDescending(x => x.Value).Take(3).ToDictionary(x => x.Key, x => x.Value),

                    palabraMasComun = new { palabra = topPalabra, frecuencia = maxPalabra },
                    longitudPromedio = Math.Round(sumaLen / postComments.Count, 1) // El profe puso 124.5 (1 decimal)
                }
            };
        }

        // 4. ALEATORIO (CORREGIDO ESPACIOS EN LA RUTA)
        public async Task<object> GetComentarioAleatorioAsync()
        {
            var todos = await GetOriginales();
            var c = todos[new Random().Next(todos.Count)];
            return new
            {
                comentarioAleatorio = new
                {
                    id = c.Id,
                    autor = c.Name,
                    email = c.Email,
                    mensaje = c.Body.Length > 100 ? c.Body.Substring(0, 100) + "..." : c.Body
                },
                sugerencias = new
                {
                    verConversacionCompleta = $"/api/comentarios/post/{c.PostId}",
                    otrosComentariosDelAutor = $"/api/comentarios/buscar?autor={c.Name}" 
                }
            };
        }
    }
}