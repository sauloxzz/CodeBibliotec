using System.ComponentModel.DataAnnotations;

namespace CodeBiliotec.ViewModels
{
    public class LivroViewModel
    {
        [Required(ErrorMessage ="O Título é obrigatório")]
        [StringLength(150, ErrorMessage = "O Título não pode exceder 150 caracteres")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "O Autor é obrigatório")]
        [StringLength(100, ErrorMessage = "O Autor não pode exceder 100 caracteres")]
        public string Autor { get; set; }


        [Required(ErrorMessage = "O Ano de Publicação é obrigatório")]
        [Range(0, 2026, ErrorMessage = "O Ano deve ser válido")]
        public int AnoPublicacao { get; set; } = 0;


        [StringLength(20, ErrorMessage = "O Status não exceder 20 caracteres")]
        public string Status { get; set; }


        public List<int>? CategoriaIds { get; set; } = new List<int>();
    }
}
