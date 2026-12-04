using Baibaocao.net.Model.Entity;
using Baibaocao.net.Model.SearchBuilder;
using System;
using System.Collections.Generic;
using System.Text;

namespace Baibaocao.net.Repository.Interface
{
    public interface IEmployeeRepository
    {
        List<Employee> findAll(EmployeeSearchBuilder builder);
        void Add(Employee employee);
        void Update(Employee employee);
        void Delete(int id);
        List<Role> findAllRole();
        Employee? FindByCode(string code);
    }
}
