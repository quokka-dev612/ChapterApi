using System.Threading.Tasks;
using ChapterApi.Data;
using ChapterApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChapterApi.Repositories
{
    public class UsuarioRepository
    {
        private readonly ChapterContext _context;

        public UsuarioRepository(ChapterContext context)
        {
            _context = context;
        }

        public async Task<Usuario> ObterPorEmail(string email)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}