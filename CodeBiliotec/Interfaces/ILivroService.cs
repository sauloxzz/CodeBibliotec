using CodeBiliotec.Domains;
using CodeBiliotec.ViewModels;

namespace CodeBiliotec.Interfaces
{
    public interface ILivroService
    {
        Task<LivroResponseDto> CadastrarLivroAsync(LivroViewModel livroViewModel);
        Task<LivroResponseDto> ObterLivroPorIdAsync(int id);
        Task<List<LivroResponseDto>> ObterTodosOsLivrosAsync();
        Task<bool> AtualizarLivroAsync(int id, LivroViewModel livroViewModel);
        Task<bool> DeletarLivroAsync(int id);
    }
}
