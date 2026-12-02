using Baibaocao.net.Enums;
using Baibaocao.net.Model.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Baibaocao.net.Model.SearchBuilder
{
    public class EmployeeSearchBuilder
    {
        public string?Employeecode { get; set; }
        public string?Fullname { get; set; }
        public DateTime? Dateofbirth { get; set; }
        public string?Adress { get; set; }
        public string?Password { get; set; }
        public string?Phone { get; set; }
        public string?Email { get; set; }
        public int?roleid { get; set; }
        public DateTime? Hiredate { get; set; }
    }
}
