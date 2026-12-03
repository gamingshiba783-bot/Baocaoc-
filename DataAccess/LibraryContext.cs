using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Baibaocao.net.Model.Entity;

namespace Baibaocao.net.DataAccess
{
    public class LibraryContext : DbContext
    {
        public DbSet<Book> Books {  get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category>Categories { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }
        public DbSet<BookCategory> BookCategories {  get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Account> Accounts { get; set; }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<LoanDetail> LoanDetails { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(DbConnection.connectionString, ServerVersion.AutoDetect(DbConnection.connectionString));
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().ToTable("book");
            modelBuilder.Entity<Publisher>().ToTable("publisher");
            modelBuilder.Entity<Author>().ToTable("author");
            modelBuilder.Entity<Category>().ToTable("category");
            modelBuilder.Entity<BookAuthor>().ToTable("bookauthor");
            modelBuilder.Entity<BookCategory>().ToTable("bookcategory");
            modelBuilder.Entity<Reader>().ToTable("reader");
            modelBuilder.Entity<Account>().ToTable("account");
            modelBuilder.Entity<Loan>().ToTable("loan");
            modelBuilder.Entity<LoanDetail>().ToTable("loandetail");

            modelBuilder.Entity<Book>().HasOne(b => b.Publisher).WithMany(p => p.Books).HasForeignKey(b => b.PublisherID);

            modelBuilder.Entity<BookAuthor>().HasOne(x => x.Book).WithMany(b => b.BooksAuthors).HasForeignKey(x => x.BookID);
            modelBuilder.Entity<BookAuthor>().HasOne(x => x.Author).WithMany(a => a.BookAuthors).HasForeignKey(x => x.AuthorID);

            modelBuilder.Entity<BookCategory>().HasOne(x => x.Book).WithMany(b => b.BookCategories).HasForeignKey(x => x.BookID);
            modelBuilder.Entity<BookCategory>().HasOne(x => x.Category).WithMany(c => c.bookCategories).HasForeignKey(x => x.CategoryID);
            modelBuilder.Entity<LoanDetail>(entity =>
            {
                entity.ToTable("loandetail");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Employeeid)
                      .HasColumnName("ReturnedBy");
            });
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("employee");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Gender)
                .HasColumnName("Gender")
                .HasConversion<string>();
                entity.Property(e => e.Id)
                      .HasColumnName("id");
                entity.Property(e => e.Employeecode)
                      .HasColumnName("EmployeeCode");
                entity.Property(e => e.Fullname)
                      .HasColumnName("FullName");
                entity.Property(e => e.Dateofbirth)
                      .HasColumnName("DateOfBirth");
                entity.Property(e => e.RoleID)
                      .HasColumnName("RoleID");
                entity.Property(e => e.HireDate)
                      .HasColumnName("HireDate");
                entity.HasOne(e => e.Role)
                      .WithMany(r => r.employees)
                      .HasForeignKey(e => e.RoleID);
            });
            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("role");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Id)
                      .HasColumnName("id");
                entity.Property(r => r.Rolename)
                      .HasColumnName("RoleName");
                entity.Property(r => r.Decription)
                      .HasColumnName("Description");
            });
            modelBuilder.Entity<Book>().Ignore(b => b.Bookname);
        }
    }
}
