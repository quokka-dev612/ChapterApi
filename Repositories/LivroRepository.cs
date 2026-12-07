using System.Collections.Generic;
using System.Threading.Tasks;
using ChapterApi.Data;
using ChapterApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChapterApi.Repositories
{
    public class LivroRepository
    {
        private readonly ChapterContext _context;

        public LivroRepository(ChapterContext context)
        {
            _context = context;
        }

        public async Task<List<Livro>> ObterTodos()
        {
            return await _context.Livros.ToListAsync();
        }

        public async Task<Livro> ObterPorId(int id)
        {
            return await _context.Livros.FindAsync(id);
        }

        public async Task<Livro> Adicionar(Livro livro)
        {
            _context.Livros.Add(livro);
            await _context.SaveChangesAsync();
            return livro;
        }

        public async Task Atualizar(Livro livro)
        {
            await _context.SaveChangesAsync();
        }

        public async Task Excluir(Livro livro)
        {
            _context.Livros.Remove(livro);
            await _context.SaveChangesAsync();
        }
    }
}