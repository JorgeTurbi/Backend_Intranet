namespace BackendIntranet;

public class Responsedata<T>
{

        public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    public static Responsedata<T> Fail(string message) =>
        new Responsedata<T> { Success = false, Message = message };

    public static Responsedata<T> Ok(T data, string message = "") =>
        new Responsedata<T> { Success = true, Message = message, Data = data };
}