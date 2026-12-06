using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MerchShopP42.Models;
using MerchShopP42.Models.DTO;

namespace MerchShopP42.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager
    ) : ControllerBase
{
    // register

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        signInManager.AuthenticationScheme = IdentityConstants.BearerScheme;

        var user = new AppUser
        {
            UserName = registerDto.Email,
            Email = registerDto.Email,
            DisplayName = registerDto.DisplayName
        };

        var result = await userManager.CreateAsync(user, registerDto.Password);

        if (!result.Succeeded)
        {
            var validationErrors = result.Errors.Select(e => e.Description).ToList();
            return BadRequest(new { Errors = validationErrors });
        }

        await signInManager.PasswordSignInAsync(user, registerDto.Password, 
            isPersistent: false, lockoutOnFailure: false);
                
        return new EmptyResult(); // Вже записано токен в відповідь
    }



    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        signInManager.AuthenticationScheme = IdentityConstants.BearerScheme;

        var result = await signInManager.PasswordSignInAsync(loginDto.Email, loginDto.Password,
            isPersistent: false, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            return Unauthorized(new { Error = "Invalid email or password." });
        }
        return new EmptyResult(); // Вже записано токен в відповідь
    }






}
