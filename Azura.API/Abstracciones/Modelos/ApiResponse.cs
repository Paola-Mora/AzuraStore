namespace Abstracciones.Modelos
{
    public sealed record ApiResponse<T>(
        bool Success,
        T? Data = default,
        string? Error = null,
        int StatusCode = 200)
    {
        public static ApiResponse<T> Exito(T data, int statusCode = 200) => 
            new(true, data, null, statusCode);

        public static ApiResponse<T> Falla(string error, int statusCode = 400) => 
            new(false, default, error, statusCode);
    }

    public sealed record ApiResponse(
        bool Success,
        string? Error = null,
        int StatusCode = 200)
    {
        public static ApiResponse Exito(int statusCode = 200) => 
            new(true, null, statusCode);

        public static ApiResponse Falla(string error, int statusCode = 400) => 
            new(false, error, statusCode);
    }
}
