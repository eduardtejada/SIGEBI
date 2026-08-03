namespace SIGEBI.Web.Models
{
    /// <summary>
    /// Wrapper para deserializar respuestas genéricas de la API.
    /// Se usa en lugar de OperationResult<T> que tiene private set.
    /// </summary>
    public class ApiResult<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }

    /// <summary>
    /// Wrapper para deserializar respuestas sin datos (POST/PUT) de la API.
    /// </summary>
    public class ApiResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
