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

        private async Task<List<ExternalComment>> GetAllAsync()
        {
            var res = await _httpClient.GetAsync(Url);
            var content = await res.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ExternalComment>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
        }

        // 1. Comentarios por Publicación
        public async Task<object> GetComentariosPorPostAsync(int postId)
        {
            var all = await GetAllAsync();
            var filtered = all.Where(c => c.PostId == postId).ToList();

            if (!filtered.Any()) return new { mensaje = "El post no tiene comentarios, ¡puedes agregar uno!" };

            return new
            {
                postId,
                totalComentarios = filtered.Count,
                comentarios = filtered.Select(c => new ComentarioDto
                {
                    Id = c.Id,
                    Autor = c.Name,
                    Email = c.Email,
                    EmailValido = Regex.IsMatch(c.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"),
                    Contenido = c.Body,
                    ContenidoResumido = c.Body.Length > 50 ? c.Body.Substring(0, 50) + "..." : c.Body
                })
            };
        }

        // 2. Busqueda por Dominio 
        public async Task<object> GetByDominioAsync(string dominio)
        {
            var all = await GetAllAsync();
            var matches = all.Where(c => c.Email.Contains(dominio, StringComparison.OrdinalIgnoreCase)).ToList();

            return new
            {
                dominioBuscado = dominio,
                totalEncontrados = matches.Count,
                distribucionPorDominio = matches.GroupBy(c => "@" + c.Email.Split('@').Last()).ToDictionary(g => g.Key, g => g.Count()),
                comentarios = matches.Select(c => new {
                    c.Id,
                    Autor = c.Name,
                    c.Email,
                    ContenidoResumido = c.Body.Length > 30 ? c.Body.Substring(0, 30) + "..." : c.Body
                })
            };
        }

        // 3. Analisis de Comentarios
        public async Task<object> GetAnalisisPostAsync(int postId)
        {
            var all = await GetAllAsync();
            var comments = all.Where(c => c.PostId == postId).ToList();
            if (!comments.Any()) return null;

            var validos = comments.Count(c => Regex.IsMatch(c.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"));

            var palabras = string.Join(" ", comments.Select(c => c.Body))
                .ToLower().Split(new[] { ' ', '\n', '\r', '.', ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(p => p.Length > 3)
                .GroupBy(p => p).OrderByDescending(g => g.Count()).FirstOrDefault();

            return new
            {
                postId,
                analisis = new
                {
                    totalComentarios = comments.Count,
                    emailsValidos = validos,
                    porcentajeValido = $"{(double)validos / comments.Count * 100:N1}%",
                    topDominios = comments.GroupBy(c => "@" + c.Email.Split('@').Last()).ToDictionary(g => g.Key, g => g.Count()),
                    topAutores = comments.GroupBy(c => c.Name).OrderByDescending(g => g.Count()).Take(3).ToDictionary(g => g.Key, g => g.Count()),
                    palabraMasComun = new { palabra = palabras?.Key, frecuencia = palabras?.Count() },
                    longitudPromedio = comments.Average(c => c.Body.Length)
                }
            };
        }

        // 4. Comentario Aleatorio 
        public async Task<object> GetComentarioAleatorioAsync()
        {
            var all = await GetAllAsync();
            var random = all[new Random().Next(all.Count)];

            return new
            {
                comentarioAleatorio = new
                {
                    random.Id,
                    Autor = random.Name,
                    random.Email,
                    mensaje = random.Body.Length > 100 ? random.Body.Substring(0, 100) + "..." : random.Body
                },
                sugerencias = new
                {
                    verConversacionCompleta = $"/api/comentarios/post/{random.PostId}",
                    otrosComentariosDelAutor = $"/api/comentarios/buscar?autor={random.Name}"
                }
            };
        }
    }
}