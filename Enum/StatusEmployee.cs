using Baibaocao.net.Enums;
using System;
using System.Collections.Generic;
using System.Text;
namespace Baibaocao.net.Enums
{
    public enum EmployeeStatus
    {
        NgungLamViec = 0,
        DangLamViec = 1
    }

    public static class EmployeeStatusHelper
    {
        public static EmployeeStatus FromDb(object? value)
        {
            if (value == null || value == DBNull.Value) return EmployeeStatus.DangLamViec;
            return Convert.ToInt32(value) == 0 ? EmployeeStatus.NgungLamViec : EmployeeStatus.DangLamViec;
        }

        public static string ToDisplay(this EmployeeStatus s) =>
            s == EmployeeStatus.DangLamViec ? "Đang làm việc" : "Ngừng làm việc";

        public static int ToDb(this EmployeeStatus s) => (int)s;
    }
}