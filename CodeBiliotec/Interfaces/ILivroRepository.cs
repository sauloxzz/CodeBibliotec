using CodeBiliotec.Domains;

namespace CodeBiliotec.Interfaces
{
    public interface ILivroRepository
    {
        Task<Livro> CadsatrarLivroAsync(Livro livro);
        Task<Livro> ObterLivroPorIdAsync(int id);
        Task<List<Livro>> ObterTodosOsLivrosAsync();
        Task<bool> AtualizarLivroAsync(int id, Livro livro);
        Task<bool> DeletarLivroAsync(int id);
    }
}
