using Dm;
using NetTaste;
using static Dm.net.buffer.ByteArrayBuffer;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Roc.Admin.WebApi.Models;

public class ApiResponse<T> {
    public bool Success { get; set; }
    public string Code { get; init; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string> Errors { get; set; }
    public string Timestamp { get; set; }

    public static ApiResponse<T> Succeed() {
        return new ApiResponse<T> {
            Success = true,
            Code = "200",
            Message = "成功",
            Data = {},
            Errors = null,
            Timestamp = DateTime.Now.ToString("yyyy:MM:dd-ss:HH:ss"),
        };
    }
    public static ApiResponse<T> Succeed(T data) {
        return new ApiResponse<T> {
            Success = true,
            Code = "200",
            Message = "成功",
            Data = data,
            Errors = null,
            Timestamp = DateTime.Now.ToString("yyyy:MM:dd-ss:HH:ss"),
        };
    }
    public static ApiResponse<T> Succeed(string code,T data) {
        return new ApiResponse<T> {
            Success = true,
            Code = code,
            Message = "成功",
            Data = data,
            Errors = null,
            Timestamp = DateTime.Now.ToString("yyyy:MM:dd-ss:HH:ss"),
        };
    }
    public static ApiResponse<T> Succeed(string code,string message,T data) {
        return new ApiResponse<T> { 
            Success = true,
            Code = code,
            Message = message,
            Data = data,
            Errors = null,
            Timestamp = DateTime.Now.ToString("yyyy:MM:dd-ss:HH:ss"),
        };
    }

    public static ApiResponse<T> Fail() {
        return new ApiResponse<T> {
            Success = false,
            Code = "500",
            Message = "失败",
            Data = {},
            Errors = null,
            Timestamp = DateTime.Now.ToString("yyyy:MM:dd-ss:HH:ss"),
        };
    }
    public static ApiResponse<T> Fail(string code) {
        return new ApiResponse<T> {
            Success = false,
            Code = code,
            Message = "失败",
            Data = {},
            Errors = null,
            Timestamp = DateTime.Now.ToString("yyyy:MM:dd-ss:HH:ss"),
        };
    }
    public static ApiResponse<T> Fail(string code, string message) {
        return new ApiResponse<T> {
            Success = false,
            Code = code,
            Message = message,
            Data = {},
            Errors = null,
            Timestamp = DateTime.Now.ToString("yyyy:MM:dd-ss:HH:ss"),
        };
    }
    public static ApiResponse<T> Fail(string code,string message,List<string> errors) {
        return new ApiResponse<T> {
            Success = false,
            Code = code,
            Message = message,
            Data = {},
            Errors = errors,
            Timestamp = DateTime.Now.ToString("yyyy:MM:dd-ss:HH:ss"),
        };
    }
}
