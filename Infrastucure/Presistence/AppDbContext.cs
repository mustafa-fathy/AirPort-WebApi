using Application.Interfaces;
using Domain.Entities;
using Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Infrastructure.Presistence
{
    public class AppDbContext : DbContext, IAppDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        #region Auth
        public DbSet<AppUser> AppUsers { get; set; }

        #endregion

        #region Side-Proj Entites
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<CityTrip> CityTrips { get; set; }
        public DbSet<TripRegistration> TripRegistrations { get; set; }
        public DbSet<TripRegistrationEditing> TripRegistrationsEditing { get; set; }
        public DbSet<TripRegistrationDeleting> TripRegistrationsDeleting { get; set; }
        public DbSet<Adult> Adults { get; set; }
        public DbSet<AdultEditing> AdultsEditing { get; set; }
        public DbSet<Child> Children { get; set; }
        public DbSet<ChildEditing> ChildrenEditing { get; set; }
        public DbSet<WhyVisit> WhyVisits { get; set; }
        public DbSet<WhatIsIncluded> WhatAreIncluded { get; set; }
        public DbSet<Accessibility> Accessibilities { get; set; }
        public DbSet<Restriction> Restrictions { get; set; }
        public DbSet<Package> Packages { get; set; }
        public DbSet<PackagePlan> PackagePlans { get; set; }
        public DbSet<PackageRegistration> PackageRegistrations { get; set; }
        public DbSet<PackageRegistrationEditing> PackageRegistrationsEditing { get; set; }
        public DbSet<PackageRegistrationDeleting> PackageRegistrationsDeleting { get; set; }
        public DbSet<PaymentOption> PaymentOptions { get; set; }
        public DbSet<PaymentOptionTrip> PaymentOptionTrips { get; set; }
        public DbSet<PaymentOptionPackage> PaymentOptionPackages { get; set; }
        public DbSet<PaymentOptionEmployee> paymentOptionEmployee { get; set; }
        public DbSet<CityPackage> CityPackages { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Chat> Chats { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<DailyGoal> DailyGoals { get; set; }
        public DbSet<Balance> Balances { get; set; }
        public DbSet<AdminDetails> AdminDetails { get; set; }
        public DbSet<Statement> Statements { get; set; }
        public DbSet<Airport> Airports { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);




           builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}


