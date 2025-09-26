using ReceivingService.Api.Constants;

namespace ReceivingService.Api.Models
{
    public class ServiceResult<T>
    {
        public ServiceResult(ServiceResultType resultType)
        {
            ResultType = resultType;
        }

        public ServiceResult(ServiceResultType resultType, T result)
        {
            ResultType = resultType;
            Result = result;
        }
        public ServiceResultType ResultType { get; set; }
        public T? Result { get; set; }
    }
}
