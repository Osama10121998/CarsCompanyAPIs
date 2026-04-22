namespace CarsCompany.Application.DTOs
{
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
    public class InvoiceAddRequest
    {
        public class ValueContainer
        {
            public string CustomerName { get; set; }
            public List<InvoiceDetail> Details { get; set; }
        }
        public class InvoiceDetail
        {
            public int CarId { get; set; }
            public int Quantity { get; set; }
        }
        public ValueContainer Value { get; set; }
    }
    public class InvoiceUpdateRequest
    {
        public class ValueContainer
        {
            public int Id { get; set; }
            public string CustomerName { get; set; }
            public List<InvoiceDetail> Details { get; set; }
        }
        public class InvoiceDetail
        {
            public int CarId { get; set; }
            public int Quantity { get; set; }
        }
        public ValueContainer Value { get; set; }
    }
    public class InvoiceDetailUpdateRequest
    {
        public class ValueContainer
        {
            public int Id { get; set; }
            public int CarId { get; set; }
            public int Quantity { get; set; }
        }
        public ValueContainer Value { get; set; }
    }
    public class InvoiceDetailAddRequest
    {
        public class ValueContainer
        {
            public int InvoiceId { get; set; }
            public int CarId { get; set; }
            public int Quantity { get; set; }
        }
        public ValueContainer Value { get; set; }
    }

}