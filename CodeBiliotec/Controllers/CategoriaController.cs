using CodeBiliotec.Domains;
using CodeBiliotec.Interfaces;
using CodeBiliotec.ViewModels;
using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("api/[controller]")]
public class CategoriaController : ControllerBase
{
    private readonly ICategoriaService _CategoriaService;

    public CategoriaController(ICategoriaService service)
    {
        _CategoriaService = service;
    }

    [HttpGet]
    public async Task<IActionResult> ObterTodas()
    {
        var categorias = await _CategoriaService.ObterTodasCategoriasAsync();

        return Ok(categorias);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var categoria = await _CategoriaService.ObterCategoriaPorIdAsync(id);

        if (categoria == null)
            return NotFound("Categoria não encontrada");

        return Ok(categoria);
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar(CategoriaViewModel categoriaViewModel)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var categoria = await _CategoriaService.CadastrarCategoriaAsync(categoriaViewModel);

        return Ok(categoria);
    }

    [HttpPut("atualizar/{id}")]
    public async Task<IActionResult> Atualizar(int id, CategoriaViewModel categoriaAtualizada)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var categoria = await _CategoriaService.AtualizarCategoriaAsync(id, categoriaAtualizada);

        if (categoria == null)
            return NotFound("Categoria não encontrada");

        return Ok("Categoria atualizada com sucesso");
    }

    [HttpDelete("deletar/{id}")]
    public async Task<IActionResult> Deletar(int id)
    {
        var resultado = await _CategoriaService.DeletarCategoriaAsync(id);
        if (!resultado)
            return NotFound("Categoria não encontrada");
        return Ok("Categoria deletada com sucesso");
    }
}