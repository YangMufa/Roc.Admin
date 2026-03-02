using Microsoft.AspNetCore.Mvc;
using Roc.Admin.Application.IServices;
using Roc.Admin.WebApi.Models;

namespace Roc.Admin.WebApi.Controllers;

[ApiController]
[Route("i18n")]
public class I18nController : ControllerBase {
    
    private readonly II18nService _i18nService;

    public I18nController(II18nService iI18nService) {
        _i18nService = iI18nService;
    }
    
    [HttpGet]
    public async Task<ActionResult<ApiResponse<Dictionary<string, string>>>> GetI18n([FromQuery] string? lang) {
        var language = string.IsNullOrWhiteSpace(lang) ? "zh-CN" : lang;
        var data = await _i18nService.GetI18nAsync(lang, HttpContext.RequestAborted);
        return ApiResponse<Dictionary<string, string>>.Succeed(data);
    }
}
