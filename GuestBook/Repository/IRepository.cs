using GuestBook.Models;

namespace GuestBook.Repository
{
    public interface IRepository
    {
        Task<List<Message>> GetAllMessages();
        Task<Message?> GetMessage(int id);
        Task<User?> GetUserByName(string name);
        Task<bool> UserExists(string name);
        Task CreateUser(User user);
        Task CreateMessage(Message message);
        Task Save();
    }
}
