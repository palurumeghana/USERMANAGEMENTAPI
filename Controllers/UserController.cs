using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
namespace UserManagementAPI.Controllers;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/[Controller]")]
public class UserController: ControllerBase
{
    private static readonly List<User> Users = new List<User>();

    [Authorize]
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll() => Ok(Users);

    [HttpGet("{id}")]

    public ActionResult<User> GetUserById(int id)
    {
        try
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An error occurred while processing your request.");
        }
    }

    [HttpPost]
    public ActionResult<User> CreateUser(User user)
    {
        try
        {
            user.Id = Users.Count > 0 ? Users.Max(u => u.Id) + 1 : 1;
            Users.Add(user);
            return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An error occurred while processing your request.");
        }

    }

    [HttpPut("{id}")]
    public ActionResult<User> UpdateUser(int id, User updatedUser)

    {
        try
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound();
            }
            user.FirstName = updatedUser.FirstName;
            user.Lastname = updatedUser.Lastname;
            user.Email = updatedUser.Email;
            user.Department = updatedUser.Department;
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An error occurred while processing your request.");
        }
    }
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null) return NotFound();

        Users.Remove(user);
        return NoContent();
    }
}