using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nexus.API.Dtos;
using Nexus.API.Errors;
using Nexus.API.Extensions;
using Nexus.Domain.Entities;
using Nexus.Domain.Interfaces;
namespace Nexus.API.Controllers;
[Route("api/[controller]")]
[ApiController]
public class AccountController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly IMapper _mapper;
    private readonly IEmailService _emailService; // التعديل 1: حقن خدمة الإيميل
    public AccountController(UserManager<AppUser> userManager,
                         SignInManager<AppUser> signInManager,
                         ITokenService tokenService,
                         IMapper mapper,
                         IEmailService emailService) // التعديل 2: إضافتها للـ Constructor
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _mapper = mapper;
        _emailService = emailService;
    }

    [HttpGet("auth")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        if (!User.Identity?.IsAuthenticated ?? true)
            return Unauthorized(new ApiResponse(401, "User is not authenticated."));

        var email = User.RetrieveEmailFromPrincipal();

        if (string.IsNullOrEmpty(email))
            return Unauthorized(new ApiResponse(401, "Token is invalid or missing email claim."));

        var user = await _userManager.FindByEmailAsync(email);

        if (user == null)
            return Unauthorized(new ApiResponse(401, "User not found in database."));

        return new UserDto
        {
            Email = user.Email!,
            DisplayName = user.DisplayName,
            Token = await _tokenService.CreateToken(user)
        };
    }

    [Authorize]
    [HttpGet("address")]
    public async Task<ActionResult<AddressDto>> GetUserAddress()
    {
        var email = User.RetrieveEmailFromPrincipal();
        var user = await _userManager.Users
            .Include(x => x.Address)
            .SingleOrDefaultAsync(x => x.Email == email);

        if (user?.Address == null) return Ok(new AddressDto());

        return _mapper.Map<Nexus.Domain.Entities.Address, AddressDto>(user.Address);
    }

    [Authorize]
    [HttpPut("address")]
    public async Task<ActionResult<AddressDto>> UpdateUserAddress(AddressDto addressDto)
    {
        var email = User.RetrieveEmailFromPrincipal();
        var user = await _userManager.Users
            .Include(x => x.Address)
            .SingleOrDefaultAsync(x => x.Email == email);

        user!.Address = _mapper.Map<AddressDto, Nexus.Domain.Entities.Address>(addressDto);

        var result = await _userManager.UpdateAsync(user);

        if (result.Succeeded) return Ok(_mapper.Map<Nexus.Domain.Entities.Address, AddressDto>(user.Address!));

        return BadRequest(new ApiResponse(400, "Problem updating the user address"));
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.Email);
        if (user == null) return Unauthorized(new ApiResponse(401, "Invalid email or password."));

        var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
        if (!result.Succeeded) return Unauthorized(new ApiResponse(401, "Invalid email or password."));

        return new UserDto
        {
            Email = user.Email!,
            DisplayName = user.DisplayName,
            Token = await _tokenService.CreateToken(user)
        };
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
    {
        if (await _userManager.FindByEmailAsync(registerDto.Email) != null)
        {
            return BadRequest(new ApiResponse(400, "Email address is in use"));
        }

        var user = new AppUser
        {
            DisplayName = registerDto.DisplayName,
            Email = registerDto.Email,
            UserName = registerDto.Email
        };

        var result = await _userManager.CreateAsync(user, registerDto.Password);
        if (!result.Succeeded) return BadRequest(new ApiResponse(400, "Failed to create user."));

        await _userManager.AddToRoleAsync(user, "Member");

        // التعديل 3: إرسال إيميل الترحيب في الخلفية
        var emailBody = $@"
        <div style='font-family: Arial; padding: 20px; text-align: center;'>
            <h1 style='color: #0d6efd;'>Welcome to NEXUS!</h1>
            <p>Hi <strong>{user.DisplayName}</strong>,</p>
            <p>Thank you for creating an account with us. We're thrilled to have you.</p>
            <a href='http://localhost:4200/shop' style='background: #0d6efd; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px; display: inline-block; margin-top: 20px;'>Start Shopping</a>
        </div>";

        _ = _emailService.SendEmailAsync(user.Email, "Welcome to NEXUS Store", emailBody);

        return new UserDto
        {
            DisplayName = user.DisplayName,
            Token = await _tokenService.CreateToken(user),
            Email = user.Email!
        };
    }
}