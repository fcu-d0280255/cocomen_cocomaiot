
namespace Cocoma.ClawApp.Services.Common
{
    /// <summary>
    /// 所有的資料異動，包括新增修改刪除等，都必須回傳此類別
    /// </summary>
    /// <typeparam name="T">Model</typeparam>
    public class Result<T> : IResult<T>
         where T : class
    {
        /// <summary>
        /// Constructor Success=false
        /// </summary>
        public Result()
            : this(false)
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="success">success</param>
        public Result(bool success)
        {
            Id = string.Empty;
            Success = success;
            Data = null;
        }

        /// <summary>
        /// Constructor with error message.
        /// </summary>
        /// <param name="message">Error Message</param>
        public Result(string message)
        {
            Id = string.Empty;
            Success = false;
            Message = message;
        }

        /// <summary>
        /// 操作的資料
        /// </summary>
        public T Data
        {
            get;
            set;
        }

        #region IResult 成員

        /// <summary>
        /// 唯一編碼
        /// </summary>
        public string Id
        {
            get;
            set;
            //private set;
        }

        /// <summary>
        /// 操作失敗訊息
        /// </summary>
        public string Message
        {
            get;
            set;
        }

        /// <summary>
        /// 操作狀態
        /// </summary>
        public bool Success
        {
            get;
            set;
        }

        #endregion IResult 成員
    }

    /// <summary>
    /// 所有的資料異動，包括新增修改刪除等，都必須回傳此類別
    /// </summary>
    /// <typeparam name="T">model</typeparam>
    public interface IResult<T> where T : class
    {
        /// <summary>
        /// 操作的資料
        /// </summary>
        T Data { get; set; }

        /// <summary>
        /// 唯一編碼
        /// </summary>
        string Id { get; }

        /// <summary>
        /// 操作失敗訊息
        /// </summary>
        string Message { get; set; }

        /// <summary>
        /// 操作狀態
        /// </summary>
        bool Success { get; set; }
    }
}
