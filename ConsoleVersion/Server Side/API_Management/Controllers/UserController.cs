using API_Management.Models;
using BusinessLayer_Management;
using Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Management.Controllers
{
    [Authorize]
    [Route("api/Users")]

    public class UserController : Controller
    {
        private clsUser _BLuser;

        public UserController(clsUser User)
        {
            _BLuser = User;
        }



        [HttpGet("All", Name = "GetAllUsers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<OrderProductDTO>>> GetAllUsers()
        {
            var users = await _BLuser.GetAllUsers();

            IEnumerable<UserDTO> dto = users.Select(user => new UserDTO
            {
                ID = user.ID,
                UserName = user.UserName,
                Role = user.Role
            });

            if (dto.Any())
                return Ok(dto);
            else
                return NotFound("No Data Found");
        }

        // Later Add Other Methods .....


    }
}
