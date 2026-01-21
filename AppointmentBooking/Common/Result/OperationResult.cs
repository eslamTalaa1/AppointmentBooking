namespace AppointmentBooking.Common.Result
{
    public class OperationResult
    {
        public bool IsSuccess { get; private set; }
        public string Message { get; private set; }

        public static OperationResult Success(string message = null)
            => new OperationResult { IsSuccess = true, Message = message };

        public static OperationResult Failure(string message)
            => new OperationResult { IsSuccess = false, Message = message };
    }

}
