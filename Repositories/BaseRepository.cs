using Microsoft.EntityFrameworkCore;

namespace ContactBook.Repositories
{
    public class BaseRepository <T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;
        public BaseRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();

        }
    }
}
