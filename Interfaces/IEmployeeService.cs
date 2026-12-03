using Invoqs.Models;

namespace Invoqs.Interfaces
{
    public interface IEmployeeService
    {
        Task<List<EmployeeModel>> GetAllEmployeesAsync();
        Task<EmployeeModel?> GetEmployeeByIdAsync(int id);
        Task<List<EmployeeSummaryModel>> GetActiveEmployeeSummariesAsync();
        Task<List<PayslipModel>> GetEmployeePayslipsAsync(int employeeId);
        Task<(EmployeeModel? Employee, ApiValidationError? ValidationErrors)> CreateEmployeeAsync(CreateEmployeeModel model);
        Task<(EmployeeModel? Employee, ApiValidationError? ValidationErrors)> UpdateEmployeeAsync(int id, UpdateEmployeeModel model);
        Task<bool> DeleteEmployeeAsync(int id);
    }
}
