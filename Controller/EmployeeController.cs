using System.Collections.Generic;
using Baibaocao.net.Model.SearchBuilder;
using Baibaocao.net.Model.DTO;
using Baibaocao.net.Model.Entity;
using Baibaocao.net.Repository;
using Baibaocao.net.Service;
using Baibaocao.net.Service.InterfaceService;

namespace Baibaocao.net.Controller
{
    public class EmployeeController
    {
        private readonly IEmployeeService service = new EmployeeService(new EmployeeRepository());

        public List<EmployeeDTO> findAll(EmployeeSearchBuilder builder)
        {
            return service.findAll(builder);
        }

        public void Add(EmployeeDTO employee)
        {
            service.Add(employee);
        }

        public void Update(EmployeeDTO employee)
        {
            service.Update(employee);
        }

        public void Delete(int id)
        {
            service.Delete(id);
        }

        public List<Role> GetRoles()
        {
            return service.findAllRole();
        }
        public EmployeeDTO Login(string code, string password)
        {
            return service.Login(code, password);
        }
    }
}