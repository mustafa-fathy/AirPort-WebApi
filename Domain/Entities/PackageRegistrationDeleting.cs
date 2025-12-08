namespace Domain.Entities
{
    public class PackageRegistrationDeleting :BaseEntity1
    {
        public int Id { get; set; }
        public int PackageRegistrationId { get; set; }
        public virtual PackageRegistration PackageRegistration { get; set; }
    }
}
