using Baibaocao.net.Model.DTO;
using Baibaocao.net.Model.Entity;
using Baibaocao.net.Model.SearchBuilder;
using System;
using System.Collections.Generic;
using System.Text;

namespace Baibaocao.net.Service.InterfaceService
{
    public interface IEmployeeService
    {
        List<EmployeeDTO> findAll(EmployeeSearchBuilder builder);
        void Add(EmployeeDTO employeeDTO);
        void Update(EmployeeDTO employeeDTO);
        void Delete(int id);
        List<Role> findAllRole();
        EmployeeDTO Login(string code, string password);
    }
}
