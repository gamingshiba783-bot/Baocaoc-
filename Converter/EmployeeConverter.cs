using Baibaocao.net.Model.DTO;
using Baibaocao.net.Model.Entity;
using System.Collections.Generic;
using System.Linq;

namespace Baibaocao.net.Converter
{
    public static class EmployeeConverter
    {
        public static EmployeeDTO ToDTO(Employee e)
        {
            return new EmployeeDTO
            {
                Ma = e.Id,
                Employeecode = e.Employeecode,
                Fullname = e.Fullname,
                Dateofbirth = e.Dateofbirth,
                Gender = e.Gender,
                Address = e.Address,
                Password = e.Password,
                Phone = e.Phone,
                Email = e.Email,
                RoleId = e.RoleID,
                RoleName = e.Role?.Rolename ?? "",
                HireDate = e.HireDate,
                Status = e.Status
            };
        }

        public static List<EmployeeDTO> ToDTOs(List<Employee> list)
        {
            return list.Select(ToDTO).ToList();
        }

        public static Employee ToEntity(EmployeeDTO dto)
        {
            return new Employee
            {
                Id = dto.Ma,
                Employeecode = dto.Employeecode?.Trim(),
                Fullname = dto.Fullname?.Trim(),
                Dateofbirth = dto.Dateofbirth,
                Gender = dto.Gender,
                Address = dto.Address?.Trim(),
                Password = dto.Password,
                Phone = dto.Phone?.Trim(),
                Email = dto.Email?.Trim(),
                RoleID = dto.RoleId,
                HireDate = dto.HireDate,
                Status = dto.Status
            };
        }
    }
}