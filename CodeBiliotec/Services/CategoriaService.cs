using CodeBiliotec.Domains;
using CodeBiliotec.Interfaces;
using CodeBiliotec.ViewModels;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repository;

    public CategoriaService(ICategoriaRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CategoriaResponseDto>> ObterTodasCategoriasAsync()
    {
        var categorias = await _repository.ObterTodasCategoriasAsync();

        return categorias.Select(c => new CategoriaResponseDto
        {
            IdCategoria = c.Id,
            Nome = c.Nome,
            IdLivros = c.IdLivros.Select(l => l.Titulo).ToList()
        }).ToList();
    }

    public async Task<CategoriaResponseDto> ObterCategoriaPorIdAsync(int id)
    {
        var categoria = await _repository.ObterCategoriaPorIdAsync(id);

        if (categoria == null)
            return null;

        return new CategoriaResponseDto
        {
            IdCategoria = categoria.Id,
            Nome = categoria.Nome
        };
    }

    public async Task<CategoriaResponseDto> CadastrarCategoriaAsync(CategoriaViewModel categoriaViewModel)
    {
        var categoria = new Categorium
        {
            Nome = categoriaViewModel.Nome
        };

        var resultado = await _repository.CadastrarCategoriaAsync(categoria);

        return new CategoriaResponseDto
        {
            IdCategoria = resultado.Id,
            Nome = resultado.Nome,
        };

    }

    public async Task<bool> DeletarCategoriaAsync(int id)
    {
        return await _repository.DeletarCategoriaAsync(id);
    }
    
    public async Task<bool> AtualizarCategoriaAsync(int id, CategoriaViewModel categoriaAtualizada)
    {
        var categoria = new Categorium
        {
            Nome = categoriaAtualizada.Nome
        };
        return await _repository.AtualizarCategoriaAsync(id, categoria);
    }


}







