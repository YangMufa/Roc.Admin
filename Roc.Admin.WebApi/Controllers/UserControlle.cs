using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Roc.Admin.Application.IServices;
using Roc.Admin.Application.Features.User.Models;
using Roc.Admin.WebApi.Models;

namespace Roc.Admin.WebApi.Controllers;

[ApiController]
[Route("user")]
public class UserController : ControllerBase {

    private readonly IUserService _userService;

    public UserController(IUserService userService) {
        _userService = userService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResult>>> Login([FromBody] LoginRequest request) {
        try {
            var result = await _userService.LoginAsync(request.LoginName,request.Password,HttpContext.RequestAborted);
            return ApiResponse<LoginResult>.Succeed(result);
        } catch(Exception ex) {
            return ApiResponse<LoginResult>.Fail(ex.Message);
        }
    }

    [Authorize]
    [HttpGet("info")]
    public async Task<ActionResult<ApiResponse<UserInfo>>> GetUser() {
        try {
            // 从当前用户标识中获取用户名
            var loginName = User.Identity?.Name;
            if (string.IsNullOrWhiteSpace(loginName)) {
                return ApiResponse<UserInfo>.Fail("401", "未登录");
            }
            // 从服务中获取用户信息
            var result = await _userService.GetUserAsync(loginName, HttpContext.RequestAborted);
            return ApiResponse<UserInfo>.Succeed(result);
        } catch (Exception ex) {
            return ApiResponse<UserInfo>.Fail(ex.Message);
        }
    }

    [HttpPost("refresh-token")]
    public async Task<ActionResult<ApiResponse<LoginResult>>> RefreshToken([FromBody] RefreshTokenRequest request) {
        try {
            var result = await _userService.RefreshTokenAsync(request.refreshToken, HttpContext.RequestAborted);
            return ApiResponse<LoginResult>.Succeed(result);
        } catch (Exception ex) {
            return ApiResponse<LoginResult>.Fail(ex.Message, "8888");
        }
    }
    
    [HttpPost("update-lang")]
    public async Task<ActionResult<ApiResponse<Dictionary<string, string>>>> UpdateUserLang([FromBody] UpdateUserLangRequest request) {
        try {
            var language = string.IsNullOrWhiteSpace(request.lang) ? "zh-CN" : request.lang;
            var data = await _userService.UpdateUserLangAsync(request.id, request.loginName, request.lang, HttpContext.RequestAborted);
            return ApiResponse<Dictionary<string, string>>.Succeed(new Dictionary<string, string>(data));
        } catch (Exception ex) {
            return ApiResponse<Dictionary<string, string>>.Succeed(new Dictionary<string, string>());
        }
    }
}
