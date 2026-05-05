using CodeBiliotec.Domains;
using CodeBiliotec.ViewModels;

namespace CodeBiliotec.Interfaces
{
    public interface ICategoriaService
    {
        Task<CategoriaResponseDto> CadastrarCategoriaAsync(CategoriaViewModel categoriaViewModel);
        Task<List<CategoriaResponseDto>> ObterTodasCategoriasAsync();
        Task<CategoriaResponseDto> ObterCategoriaPorIdAsync(int id);
        Task<bool> DeletarCategoriaAsync(int id);
        Task<bool> AtualizarCategoriaAsync(int id, CategoriaViewModel categoriaAtualizada);
    }
}
