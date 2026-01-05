namespace BazarAPI.Model
{
    public class CustomerWithAmountDto
    {
        public int UserId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? Address { get; set; }
        public string? Pincode { get; set; }
        public bool IsRegistered { get; set; }
        public DateTime RegistrationDate { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
        public bool IsActive { get; set; }

        public int? AmountId { get; set; }
        public int? TotalAmount { get; set; }
        public int? PaidAmount { get; set; }
        public int? RemainingAmount { get; set; }
        public DateTime? AmountCreatedDate { get; set; }
    }
}
