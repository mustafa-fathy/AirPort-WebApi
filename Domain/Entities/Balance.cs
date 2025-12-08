using Domain.Entities.Auth;

namespace Domain.Entities
{
    
    public class Balance :BaseEntity1
    {
        public int Id { get; set; }
        public decimal TransactionAmount { get; set; }
        public decimal BalanceAmount { get; set; }
        public string? AppUserId { get; set; }
        public virtual AppUser AppUser { get; set; }
    }
}
