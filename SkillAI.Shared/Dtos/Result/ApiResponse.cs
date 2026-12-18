namespace SkillAI.Shared.Dtos.Result
{
    public record ApiResponse<TData>(bool IsSuccess, string Message)
    {
        public TData? Data { get; init; }
        public IReadOnlyDictionary<string, string[]>? Errors { get; init; }

        public static ApiResponse<TData> Success(TData data, string message = "")
        => new(true, message) { Data = data };

        public static ApiResponse<TData> Failure(string message,
            IReadOnlyDictionary<string, string[]>? errors = null)
        => new(false, message) { Errors = errors };
    }
}