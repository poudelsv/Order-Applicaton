namespace OrderDetailsMaintenance
{
    public partial class Customer
    {
        public string CustomerId { get; set; } = null!;

        public string? ContactName { get; set; }

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? Country { get; set; }
    }
}