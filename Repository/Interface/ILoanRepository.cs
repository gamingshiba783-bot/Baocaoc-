using Baibaocao.net.Model.DTO;
using Baibaocao.net.Model.Entity;
using Baibaocao.net.Model.SearchBuilder;
using System;
using System.Collections.Generic;

namespace Baibaocao.net.Repository.Interface
{
    public interface ILoanRepository
    {
        List<Loan> findAll(LoanSearchBuilder builder);
        void Add(Loan loan);
        void Update(Loan loan);
        void Delete(int id);
        void ReturnBook(int loanId, int? bookId, DateTime actualReturnDate, string returnCondition, int employeeId);
        List<Employee> findAllEmployee();
        List<Reader> findAllReader();
        List<Book> findAllBook();
        int CountBorrowing();
        int CountReturned();
        int SumFine();
        int CountOverdue();
        List<LoanDTO> GetRecent(int top);
    }
}
