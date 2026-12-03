using Microsoft.AspNetCore.Components;
using Invoqs.Models;
using Invoqs.Interfaces;

namespace Invoqs.Components.Pages
{
    public partial class EmployeePayslips : ComponentBase
    {
        [Parameter] public int EmployeeId { get; set; }

        [Inject] private IEmployeeService EmployeeService { get; set; } = default!;
        [Inject] public NavigationManager Navigation { get; set; } = default!;

        protected EmployeeModel? employee;
        protected List<PayslipModel> payslips = new();
        protected bool isLoading = true;
        protected string errorMessage = string.Empty;

        protected string employeeName => employee?.FullName ?? "Φόρτωση...";

        protected override async Task OnInitializedAsync()
        {
            await LoadData();
        }

        protected override async Task OnParametersSetAsync()
        {
            if (EmployeeId > 0)
            {
                await LoadData();
            }
        }

        private async Task LoadData()
        {
            try
            {
                isLoading = true;
                errorMessage = string.Empty;

                var employeeTask = EmployeeService.GetEmployeeByIdAsync(EmployeeId);
                var payslipsTask = EmployeeService.GetEmployeePayslipsAsync(EmployeeId);

                await Task.WhenAll(employeeTask, payslipsTask);

                employee = await employeeTask;
                payslips = (await payslipsTask)
                    .OrderByDescending(p => p.Year)
                    .ThenByDescending(p => p.Month)
                    .ToList();
            }
            catch (Exception ex)
            {
                errorMessage = $"Σφάλμα φόρτωσης μισθοδοσιών: {ex.Message}";
                payslips = new List<PayslipModel>();
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }

        /// <summary>
        /// Cancelled payslips stay on the list for the record but are left out of every total,
        /// because they represent pay that was superseded rather than pay that was received.
        /// </summary>
        protected IEnumerable<PayslipModel> GetCountable() =>
            payslips.Where(p => p.Status != PayslipStatus.Cancelled);
    }
}
