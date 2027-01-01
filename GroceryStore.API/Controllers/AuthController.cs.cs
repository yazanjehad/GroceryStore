using System.Security.Claims;
using GroceryStore.Core.Common;
using GroceryStore.Core.DTOs.Auth;
using GroceryStore.Core.Exceptions;
using GroceryStore.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GroceryStore.API.Controllers;

/// <summary>
/// Authentication and current-user profile endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class AuthController(
    ILoginService loginService,
    ILocalizationService localization) : ControllerBase
{
    /// <summary>
    /// Register a new customer account.
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public ActionResult<ApiResponse<UserResponseDto>> Register([FromBody] RegisterDto dto)
    {
        var user = loginService.Register(dto);

        var response = ApiResponse<UserResponseDto>.Ok(
            data: user,
            messageKey: "common.success",
            message: localization.GetMessage("common.success"));

        return StatusCode(StatusCodes.Status201Created, response);
    }

    /// <summary>
    /// Authenticate a user and return a JWT access token.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public ActionResult<ApiResponse<LoginResponseDto>> Login([FromBody] LoginDto dto)
    {
        var result = loginService.Login(dto);

        var response = ApiResponse<LoginResponseDto>.Ok(
            data: result,
            messageKey: "common.success",
            message: localization.GetMessage("common.success"));

        return Ok(response);
    }

    /// <summary>
    /// Get the currently authenticated user's profile.
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<UserResponseDto>> Me()
    {
        var userId = GetCurrentUserId();
        var user = loginService.GetById(userId);

        var response = ApiResponse<UserResponseDto>.Ok(
            data: user,
            messageKey: "common.success",
            message: localization.GetMessage("common.success"));

        return Ok(response);
    }

    private int GetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? User.FindFirstValue("sub");

        if (!int.TryParse(raw, out var userId))
        {
            throw new InvalidCredentialsException();
        }

        return userId;
    }
}