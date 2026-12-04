using System;
using System.Collections.Generic;
using System.Text;

namespace Baibaocao.net.Model.Entity
{
    public class Role
    {
        public int Id { get; set; }
        public string Rolename { get; set; }
        public string Decription { get; set; }
        public ICollection<Employee> employees { get; set; }
    }
}
