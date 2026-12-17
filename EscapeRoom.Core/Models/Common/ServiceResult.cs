namespace EscapeRoom.Core.Models.Common
{
    public class ServiceResult<T>
    {
        public bool Succeeded { get; private set; }

        public T? Data { get; private set; }

        public List<string> Errors { get; private set; } = new();

        public static ServiceResult<T> Success(T data)
        {
            return new ServiceResult<T>
            {
                Succeeded = true,
                Data = data
            };
        }

        public static ServiceResult<T> Failure(params string[] errors)
        {
            return new ServiceResult<T>
            {
                Succeeded = false,
                Errors = errors.ToList()
            };
        }
    }
}
