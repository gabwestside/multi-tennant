namespace MarketMultiTenant.Application.DTOs.Common
{
    public class Result<T>
    {
        public bool Success { get; private set; }
        public T? Data { get; private set; }
        public string? ErrorMessage { get; private set; }
        public IEnumerable<string>? Errors { get; private set; }

        private Result(bool success, T? data, string? errorMessage, IEnumerable<string>? errors)
        {
            Success = success;
            Data = data;
            ErrorMessage = errorMessage;
            Errors = errors;
        }

        public static Result<T> Ok(T data) => new(true, data, null, null);

        public static Result<T> Fail(string errorMessage) => new(false, default, errorMessage, null);

        public static Result<T> Fail(IEnumerable<string> errors) => new(false, default, null, errors);
    }

    public class Result
    {
        public bool Success { get; private set; }
        public string? ErrorMessage { get; private set; }
        public IEnumerable<string>? Errors { get; private set; }

        private Result(bool success, string? errorMessage, IEnumerable<string>? errors)
        {
            Success = success;
            ErrorMessage = errorMessage;
            Errors = errors;
        }

        public static Result Ok() => new(true, null, null);

        public static Result Fail(string errorMessage) => new(false, errorMessage, null);

        public static Result Fail(IEnumerable<string> errors) => new(false, null, errors);
    }
}
