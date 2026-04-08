using ApnaPaymentGateway.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;


namespace ApnaPaymentGateway.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
    }

}