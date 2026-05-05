using CodeBiliotec.Context;
using CodeBiliotec.Domains;
using CodeBiliotec.Interfaces;
using CodeBiliotec.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CodeBiliotec.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly BibliotecContext _context;

        public CategoriaRepository(BibliotecContext context)
        {
            _context = context;
        }

        public async Task<Categorium> CadastrarCategoriaAsync(Categorium categoria)
        {
            await _context.Categoria.AddAsync(categoria);
            await _context.SaveChangesAsync();

            return categoria;
        }

        public async Task<List<Categorium>> ObterTodasCategoriasAsync()
        {
            return await _context.Categoria.ToListAsync();
        }

        public async Task<Categorium> ObterCategoriaPorIdAsync(int id)
        {
            return await _context.Categoria.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> AtualizarCategoriaAsync(int id, Categorium categoriaAtualizada)
        {
           
                var categoriaExistente = await _context.Categoria.FindAsync(id);
                if (categoriaExistente == null)
                    return false;
    
    
                categoriaExistente.Nome = categoriaAtualizada.Nome;
          
    
                _context.Categoria.Update(categoriaExistente);
                await _context.SaveChangesAsync();
                return true;

        }

        public async Task<bool> DeletarCategoriaAsync(int id)
        {
            var categoriaExistente = await _context.Categoria.FindAsync(id);
            if (categoriaExistente == null)
                return false;

            _context.Categoria.Remove(categoriaExistente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}