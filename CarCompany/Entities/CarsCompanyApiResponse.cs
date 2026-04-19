

namespace CarsCompany.Domain.Entities
{
    public class CarsCompanyApiResponse
    {
        public class Response<T>
        {
            public T Data { get; set; }
            public ResultStatus Result { get; set; }
        }

        public class ResultStatus
        {
            public int ErrNo { get; set; } 
            public string ErrMsg { get; set; } 
        }
    }
}