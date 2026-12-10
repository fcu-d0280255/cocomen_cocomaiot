namespace Binodata.Libary.Utility
{
    public class VOptional<T>
    {
        private bool Valid { get; set; }
        public T Value { get; set; }
        public string ErrorMessage { get; set; }
        public int ErrorCode { get; set; }

        public static VOptional<T> Ok(T value)
        {
            return new VOptional<T> { Valid = true, Value = value, ErrorMessage = string.Empty, ErrorCode = -9999 };
        }

        public static VOptional<T> Error(string errorMessage, int ErrorCode=-9999)
        {
            return new VOptional<T> { Valid = false, Value = default(T), ErrorMessage = errorMessage , ErrorCode = ErrorCode};
        }

        public static implicit operator bool(VOptional<T> other)
        {
            return other.Valid;
        }

        public bool HasErrorCode()
        {
            return ErrorCode >= 0;
        }
    }

    public static class OptionalT
    {
        public static VOptional<T> Ok<T>(T value)
        {
            return VOptional<T>.Ok(value);
        }
    }
}
