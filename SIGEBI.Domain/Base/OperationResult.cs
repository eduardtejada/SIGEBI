namespace SIGEBI.Domain.Base;

public class OperationResult
{
    public bool IsSuccess { get; private set; }
    public string Message { get; private set; } = string.Empty;

    public static OperationResult Success(string message = "Operación exitosa") =>
        new() { IsSuccess = true, Message = message };

    public static OperationResult Failure(string message) =>
        new() { IsSuccess = false, Message = message };

    /// <summary>
    /// Permite que las clases derivadas (como OperationResult&lt;T&gt;) establezcan
    /// el estado y mensaje del resultado, ya que IsSuccess/Message tienen setter privado.
    /// </summary>
    protected void SetStatus(bool isSuccess, string message)
    {
        IsSuccess = isSuccess;
        Message = message;
    }
}

public class OperationResult<T> : OperationResult
{
    public T? Data { get; private set; }

    public static OperationResult<T> Success(T data, string message = "Operación exitosa")
    {
        var result = new OperationResult<T> { Data = data };
        result.SetStatus(true, message);
        return result;
    }

    public new static OperationResult<T> Failure(string message)
    {
        var result = new OperationResult<T> { Data = default };
        result.SetStatus(false, message);
        return result;
    }
}
