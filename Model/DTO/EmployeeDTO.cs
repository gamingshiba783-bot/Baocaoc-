using Baibaocao.net.Enums;
using System;

namespace Baibaocao.net.Model.DTO
{
    public class EmployeeDTO
    {
        public int Ma { get; set; }
        public string Employeecode { get; set; } = "";
        public string Fullname { get; set; } = "";
        public DateTime? Dateofbirth { get; set; }
        public Gender Gender { get; set; } = Gender.Nam;
        public string Address { get; set; } = "";
        public string Password { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public int RoleId { get; set; }
        public string RoleName { get; set; } = "";
        public DateTime? HireDate { get; set; }
        public EmployeeStatus Status { get; set; } = EmployeeStatus.DangLamViec;
    }
}