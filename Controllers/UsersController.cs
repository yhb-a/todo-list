namespace todo_list.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using todo_list.Model;
    using todo_list.Services;

    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IUserService userService) : ControllerBase
    {

        [HttpPost("/register")]
        public async Task<IResult> Post(UserDTO request)
        {
            await userService.AddUser(request);

            return Results.Ok();
        }

        ////[HttpPost("/login")]
        ////public IResult Login(UserDTO request)
        ////{
        ////    var passwordVerificationResult = new PasswordHasher<User>()
        ////                                        .VerifyHashedPassword(user, user.Password, request.Password);

        ////    if (passwordVerificationResult == PasswordVerificationResult.Failed)
        ////    {
        ////        return Results.BadRequest("Incorrect Password");
        ////    }
        ////    else
        ////    {
        ////        var token = CreateToken(user);
        ////        return Results.Ok(token);
        ////    }

        ////}

        

        ////[Authorize]
        ////[HttpGet("/authenticate")]
        ////public IResult AuthenticatedEndpoint()
        ////{
        ////    return Results.Ok($"Authenticated as {User.Identity?.Name}");
        ////}
    }
}
