using Microsoft.AspNetCore.Mvc;
using UserManagementApi.Models;
using UserManagementApi.Services;

namespace UserManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAllUsers()
    {
        return Ok(userService.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<User> GetUserById(int id)
    {
        var user = userService.GetById(id);
        if (user is null)
        {
            return NotFound(new { message = $"User with id {id} was not found." });
        }

        return Ok(user);
    }

    [HttpPost]
    public ActionResult<User> CreateUser([FromBody] CreateUserRequest request)
    {
        if (userService.EmailExists(request.Email))
        {
            ModelState.AddModelError(nameof(request.Email), "Email address already exists.");
            return ValidationProblem(ModelState);
        }

        var createdUser = userService.Create(request);
        return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
    }

    [HttpPut("{id:int}")]
    public ActionResult<User> UpdateUser(int id, [FromBody] UpdateUserRequest request)
    {
        if (userService.EmailExists(request.Email, id))
        {
            ModelState.AddModelError(nameof(request.Email), "Email address already exists.");
            return ValidationProblem(ModelState);
        }

        var updatedUser = userService.Update(id, request);
        if (updatedUser is null)
        {
            return NotFound(new { message = $"User with id {id} was not found." });
        }

        return Ok(updatedUser);
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteUser(int id)
    {
        var deleted = userService.Delete(id);
        if (!deleted)
        {
            return NotFound(new { message = $"User with id {id} was not found." });
        }

        return NoContent();
    }
}
