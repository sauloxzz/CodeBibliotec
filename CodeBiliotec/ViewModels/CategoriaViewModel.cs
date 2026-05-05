using System.ComponentModel.DataAnnotations;
namespace CodeBiliotec.ViewModels
{
    public class CategoriaViewModel
    {
        [Required(ErrorMessage ="O Nome da categoria é obrigatório")]
        [StringLength(50, ErrorMessage = "A categoria não pode exceder 50 caracteres")]
        public string Nome { get; set; } = null!;
    }
}
