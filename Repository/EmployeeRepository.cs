
using Baibaocao.net.DataAccess;
using Baibaocao.net.Model.Entity;
using Baibaocao.net.Model.SearchBuilder;
using Baibaocao.net.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Baibaocao.net.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        public List<Employee> findAll(EmployeeSearchBuilder b)
        {
            using (var db = new LibraryContext())
            {
                var query = db.Employees
                    .Include(x => x.Role)
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(b.Employeecode))
                    query = query.Where(x =>
                        x.Employeecode.Contains(b.Employeecode));

                if (!string.IsNullOrWhiteSpace(b.Fullname))
                    query = query.Where(x =>
                        x.Fullname.Contains(b.Fullname));

                if (b.Dateofbirth.HasValue)
                    query = query.Where(x =>
                        x.Dateofbirth.HasValue &&
                        x.Dateofbirth.Value.Date == b.Dateofbirth.Value.Date);

                if (!string.IsNullOrWhiteSpace(b.Adress))
                    query = query.Where(x =>
                        x.Address.Contains(b.Adress));

                if (!string.IsNullOrWhiteSpace(b.Phone))
                    query = query.Where(x =>
                        x.Phone.Contains(b.Phone));

                if (!string.IsNullOrWhiteSpace(b.Email))
                    query = query.Where(x =>
                        x.Email.Contains(b.Email));

                if (b.roleid.HasValue)
                    query = query.Where(x =>
                        x.RoleID == b.roleid.Value);

                if (b.Hiredate.HasValue)
                    query = query.Where(x =>
                        x.HireDate.HasValue &&
                        x.HireDate.Value.Date == b.Hiredate.Value.Date);

                return query.OrderBy(x => x.Id).ToList();
            }
        }
        public void Add(Employee employee)
        {
            using (var db = new LibraryContext())
            {
                db.Employees.Add(employee);
                db.SaveChanges();
            }
        }
        public void Update(Employee employee)
        {
            using (var db = new LibraryContext())
            {
                var old = db.Employees
                    .FirstOrDefault(x => x.Id == employee.Id);

                if (old == null) return;

                old.Employeecode = employee.Employeecode;
                old.Fullname = employee.Fullname;
                old.Dateofbirth = employee.Dateofbirth;
                old.Gender = employee.Gender;
                old.Address = employee.Address;
                old.Phone = employee.Phone;
                old.Email = employee.Email;
                old.RoleID = employee.RoleID;
                old.HireDate = employee.HireDate;
                old.Status = employee.Status;

                if (!string.IsNullOrWhiteSpace(employee.Password))
                    old.Password = employee.Password;

                db.SaveChanges();
            }
        }
        public void Delete(int id)
        {
            using (var db = new LibraryContext())
            {
                var employee = db.Employees
                    .FirstOrDefault(x => x.Id == id);

                if (employee == null) return;

                db.Employees.Remove(employee);
                db.SaveChanges();
            }
        }
        public List<Role> findAllRole()
        {
            using (var db = new LibraryContext())
            {
                return db.Roles
                    .AsNoTracking()
                    .OrderBy(x => x.Id)
                    .ToList();
            }
        }
        public Employee? FindByCode(string code)
        {
            using (var db = new LibraryContext())
            {
                return db.Employees
                    .Include(x => x.Role)
                    .AsNoTracking()
                    .FirstOrDefault(x => x.Employeecode == code || x.Fullname == code);
            }
        }
    }
}
