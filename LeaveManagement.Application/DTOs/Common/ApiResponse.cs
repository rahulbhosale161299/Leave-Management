using System;
using System.Collections.Generic;
using LeaveManagement.Application.DTOs.Common.Interface;

namespace LeaveManagement.Application.DTOs.Common
{
    public class ApiResponse : IApiResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public List<string>? Errors { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // ADD THIS - Static factory method for non-generic ApiResponse
        public static ApiResponse SuccessResult(string? message = null)
        {
            return new ApiResponse
            {
                Success = true,
                Message = message ?? "Operation completed successfully",
                Timestamp = DateTime.UtcNow
            };
        }

        // ADD THIS - Static factory method for failure responses
        public static ApiResponse FailureResult(string message, List<string>? errors = null)
        {
            return new ApiResponse
            {
                Success = false,
                Message = message,
                Errors = errors,
                Timestamp = DateTime.UtcNow
            };
        }
    }

    public class ApiResponse<T> : ApiResponse, IApiResponse<T>
    {
        public T? Data { get; set; }

        // This already exists - good!
        public static ApiResponse<T> SuccessResult(T data, string? message = null)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Data = data,
                Message = message ?? "Operation completed successfully",
                Timestamp = DateTime.UtcNow
            };
        }

        public static ApiResponse<T> FailureResult(string message, List<string>? errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Errors = errors,
                Timestamp = DateTime.UtcNow
            };
        }
    }
}