using Baibaocao.net.Converter;
using Baibaocao.net.Model.DTO;
using Baibaocao.net.Model.Entity;
using Baibaocao.net.Model.SearchBuilder;
using Baibaocao.net.Repository;
using Baibaocao.net.Repository.Interface;
using Baibaocao.net.Service.InterfaceService;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Baibaocao.net.Service
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public List<EmployeeDTO> findAll(EmployeeSearchBuilder builder)
        {
            return EmployeeConverter.ToDTOs(_employeeRepository.findAll(builder));
        }

        public void Add(EmployeeDTO employeeDTO)
        {
            Validate(employeeDTO);
            if (string.IsNullOrWhiteSpace(employeeDTO.Password))
                throw new Exception("Mật khẩu không được để trống");
            if (employeeDTO.Password.Length < 6)
                throw new Exception("Mật khẩu phải có ít nhất 6 ký tự");
            _employeeRepository.Add(EmployeeConverter.ToEntity(employeeDTO));
        }

        public void Update(EmployeeDTO employeeDTO)
        {
            if (employeeDTO.Ma <= 0) throw new Exception("Hãy chọn nhân viên cần sửa");
            Validate(employeeDTO);
            // Mật khẩu để trống = giữ nguyên mật khẩu cũ (repository đã xử lý)
            if (!string.IsNullOrWhiteSpace(employeeDTO.Password) && employeeDTO.Password.Length < 6)
                throw new Exception("Mật khẩu phải có ít nhất 6 ký tự");
            _employeeRepository.Update(EmployeeConverter.ToEntity(employeeDTO));
        }

        public void Delete(int id)
        {
            if (id <= 0) throw new Exception("Hãy chọn nhân viên cần xóa");
            _employeeRepository.Delete(id);
        }

        private void Validate(EmployeeDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Employeecode))
                throw new Exception("Mã nhân viên không được để trống");
            if (string.IsNullOrWhiteSpace(dto.Fullname))
                throw new Exception("Họ tên không được để trống");
            if (dto.Dateofbirth.HasValue && dto.Dateofbirth.Value.Date >= DateTime.Today)
                throw new Exception("Ngày sinh không hợp lệ");
            if (string.IsNullOrWhiteSpace(dto.Phone))
                throw new Exception("Số điện thoại không được để trống");
            if (!dto.Phone.All(char.IsDigit) || dto.Phone.Length < 9 || dto.Phone.Length > 11)
                throw new Exception("Số điện thoại phải gồm 9-11 chữ số");
            if (!string.IsNullOrWhiteSpace(dto.Email) && !IsValidEmail(dto.Email))
                throw new Exception("Email không hợp lệ");
            if (dto.RoleId <= 0)
                throw new Exception("Hãy chọn vai trò");
            if (dto.HireDate.HasValue && dto.HireDate.Value.Date > DateTime.Today)
                throw new Exception("Ngày vào làm không được ở tương lai");
            if (dto.Dateofbirth.HasValue && dto.HireDate.HasValue
                && dto.HireDate.Value.Date <= dto.Dateofbirth.Value.Date)
                throw new Exception("Ngày vào làm phải sau ngày sinh");
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email.Trim();
            }
            catch
            {
                return false;
            }
        }
        public List<Role> findAllRole()
        {
            return _employeeRepository.findAllRole();
        }
    }
}