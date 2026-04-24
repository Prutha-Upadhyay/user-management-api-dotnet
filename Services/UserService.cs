using UserManagementApi.Models;

namespace UserManagementApi.Services;

public class UserService : IUserService
{
    private readonly List<User> _users =
    [
        new User
        {
            Id = 1,
            FirstName = "Ava",
            LastName = "Shah",
            Email = "ava.shah@example.com",
            Age = 24
        },
        new User
        {
            Id = 2,
            FirstName = "Rohan",
            LastName = "Patel",
            Email = "rohan.patel@example.com",
            Age = 29
        }
    ];

    private int _nextId = 3;

    public IEnumerable<User> GetAll()
    {
        return _users;
    }

    public User? GetById(int id)
    {
        return _users.FirstOrDefault(user => user.Id == id);
    }

    public User Create(CreateUserRequest request)
    {
        var user = new User
        {
            Id = _nextId++,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Age = request.Age
        };

        _users.Add(user);
        return user;
    }

    public User? Update(int id, UpdateUserRequest request)
    {
        var existingUser = GetById(id);
        if (existingUser is null)
        {
            return null;
        }

        existingUser.FirstName = request.FirstName.Trim();
        existingUser.LastName = request.LastName.Trim();
        existingUser.Email = request.Email.Trim().ToLowerInvariant();
        existingUser.Age = request.Age;

        return existingUser;
    }

    public bool Delete(int id)
    {
        var existingUser = GetById(id);
        if (existingUser is null)
        {
            return false;
        }

        _users.Remove(existingUser);
        return true;
    }

    public bool EmailExists(string email, int? excludedUserId = null)
    {
        return _users.Any(user =>
            user.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase) &&
            (!excludedUserId.HasValue || user.Id != excludedUserId.Value));
    }
}
