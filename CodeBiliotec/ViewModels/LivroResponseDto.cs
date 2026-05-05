namespace CodeBiliotec.ViewModels
{
    public class LivroResponseDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int AnoPublicacao { get; set; }
        public string Status { get; set; }
        public List<CategoriaResponseDto> IdCtaegoria { get; set; } = new List<CategoriaResponseDto>();
    }
}
