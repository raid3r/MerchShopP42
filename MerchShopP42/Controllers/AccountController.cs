using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MerchShopP42.Models;
using MerchShopP42.Models.DTO;
using MerchShopP42.Services;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;

namespace MerchShopP42.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    TokenService tokenService,
    ICurrentUserService currentUserService
    ) : ControllerBase
{
    // register

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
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
        
        return Ok(new AuthResultDto
        {
            Token = await tokenService.GenerateTokenAsync(user)
        });
    }



    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var user = await userManager.FindByEmailAsync(loginDto.Email);

        if (user is null)
        {
            return Unauthorized(new { Error = "Invalid email or password." });
        }

        var checkPasswordResult = await signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);

        if (!checkPasswordResult.Succeeded)
        {
            return Unauthorized(new { Error = "Invalid email or password." });
        }

        return Ok(new AuthResultDto
        {
            Token = await tokenService.GenerateTokenAsync(user!)
        });
    }


    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = currentUserService.UserId;
        if (userId == null)
        {
            return Unauthorized();
        }
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return NotFound();
        }
        var userDto = new UserDto
        {
            Id = user.Id,
            DisplayName = user.DisplayName ?? string.Empty,
            Email = user.Email ?? string.Empty
        };
        return Ok(userDto);
    }







}
