namespace _1er_proyecto.Services
{
    public interface IComentarioService
    {
        Task<object> GetComentariosPorPostAsync(int postId);
        Task<object> GetByDominioAsync(string dominio);
        Task<object> GetAnalisisPostAsync(int postId);
        Task<object> GetComentarioAleatorioAsync();
    }
}