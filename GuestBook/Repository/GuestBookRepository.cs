using Microsoft.EntityFrameworkCore;
using GuestBook.Models;

namespace GuestBook.Repository
{
    public class GuestBookRepository : IRepository
    {
        private readonly GuestBookContext _context;

        public GuestBookRepository(GuestBookContext context)
        {
            _context = context;
        }

        public async Task<List<Message>> GetAllMessages()
        {
            return await _context.Messages
                .Include(m => m.User)
                .OrderByDescending(m => m.MessageDate)
                .ToListAsync();
        }

        public async Task<Message?> GetMessage(int id)
        {
            return await _context.Messages.FindAsync(id);
        }

        public async Task<User?> GetUserByName(string name)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Name == name);
        }

        public async Task<bool> UserExists(string name)
        {
            return await _context.Users.AnyAsync(u => u.Name == name);
        }

        public async Task CreateUser(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task CreateMessage(Message message)
        {
            await _context.Messages.AddAsync(message);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
