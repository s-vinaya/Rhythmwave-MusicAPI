using MusicAPI.Models;

namespace MusicAPI.Interfaces
{
    public interface ITokenGenerate
    {
        string GenerateToken(User user);
    }
}
