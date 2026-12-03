using Invoqs.Models;

namespace Invoqs.Interfaces
{
    public interface IPayrollService
    {
        Task<List<PayrollRunSummaryModel>> GetAllRunsAsync();
        Task<PayrollRunModel?> GetRunByIdAsync(int id);

        /// <summary>
        /// Creates a run and a draft payslip per active employee. Throws
        /// InvalidOperationException carrying the API's own Greek message when the month
        /// already has a run or there are no active employees.
        /// </summary>
        Task<PayrollRunModel?> CreateRunAsync(CreatePayrollRunModel model);
        Task<bool> DeleteRunAsync(int id);

        Task<PayslipModel?> GetPayslipByIdAsync(int id);
        Task<PayslipModel?> UpdatePayslipAsync(int id, UpdatePayslipModel model);
        Task<PayslipModel?> IssuePayslipAsync(int id);
        Task<PayslipModel?> CancelPayslipAsync(int id, CancelPayslipModel model);
        Task<PayslipModel?> RegeneratePayslipAsync(int id);
        Task<bool> SendPayslipAsync(int id, List<string> recipientEmails);
        Task<byte[]?> DownloadPayslipPdfAsync(int id);
    }
}
