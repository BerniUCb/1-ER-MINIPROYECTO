namespace _1er_proyecto.DTOs
{
    public class ComentarioDto
    {
        public int Id { get; set; }
        public string Autor { get; set; }
        public string Email { get; set; }
        public bool EmailValido { get; set; }
        public string Contenido { get; set; }
        public string ContenidoResumido { get; set; }
    }
}