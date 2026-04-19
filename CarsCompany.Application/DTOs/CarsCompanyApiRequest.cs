namespace CarsCompany.Application.DTOs;

public class CarsCompanyApiRequest
{
    public class ValueContainer
    {
        public string C_MODEL { get; set; }
        public int C_YEAR { get; set; }
        public string C_COLOR { get; set; }
        public string C_TYPE { get; set; }
    }

    public ValueContainer Value { get; set; }
}