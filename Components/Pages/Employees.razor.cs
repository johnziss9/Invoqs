using Microsoft.AspNetCore.Components;
using Invoqs.Models;
using Invoqs.Interfaces;

namespace Invoqs.Components.Pages
{
    public partial class Employees : ComponentBase
    {
        [Inject] private IEmployeeService EmployeeService { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;

        // Component state
        protected string searchTerm = "";
        protected string sortBy = "name";
        protected string filterBy = "all";
        protected bool isLoading = true;
        protected string errorMessage = "";

        protected List<EmployeeModel> employees = new();

        protected override async Task OnInitializedAsync()
        {
            await LoadEmployees();
        }

        private async Task LoadEmployees()
        {
            try
            {
                isLoading = true;
                errorMessage = "";

                employees = await EmployeeService.GetAllEmployeesAsync();
            }
            catch (Exception ex)
            {
                errorMessage = $"Σφάλμα φόρτωσης υπαλλήλων: {ex.Message}";
                employees = new List<EmployeeModel>();
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }

        /// <summary>
        /// What one month of payroll costs at today's salaries, for active employees only.
        /// This is the agreed gross, not what any particular run produced.
        /// </summary>
        protected decimal GetMonthlyPayroll()
        {
            return employees.Where(e => e.IsActive).Sum(e => e.BasicSalary);
        }

        protected decimal GetYtdNet()
        {
            return employees.Sum(e => e.YtdNet);
        }

        protected IEnumerable<EmployeeModel> filteredEmployees
        {
            get
            {
                var filtered = employees.AsEnumerable();

                // Apply search filter
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    filtered = filtered.Where(e =>
                        e.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                        e.IdCardNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                        e.SocialInsuranceNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                        (e.Email ?? "").Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                        (e.Phone ?? "").Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
                }

                // Apply category filter
                filtered = filterBy switch
                {
                    "active" => filtered.Where(e => e.IsActive),
                    "inactive" => filtered.Where(e => !e.IsActive),
                    _ => filtered
                };

                // Apply sorting
                filtered = sortBy switch
                {
                    "created" => filtered.OrderByDescending(e => e.CreatedDate),
                    "salary" => filtered.OrderByDescending(e => e.BasicSalary),
                    "payslips" => filtered.OrderByDescending(e => e.TotalPayslips),
                    _ => filtered.OrderBy(e => e.LastName).ThenBy(e => e.FirstName)
                };

                return filtered;
            }
        }

        protected Task HandleViewPayslips(EmployeeModel employee)
        {
            Navigation.NavigateTo($"/employee/{employee.Id}/payslips");
            return Task.CompletedTask;
        }

        protected async Task HandleDeleteEmployee(EmployeeModel employee)
        {
            try
            {
                var success = await EmployeeService.DeleteEmployeeAsync(employee.Id);

                if (success)
                {
                    await LoadEmployees();
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                StateHasChanged();
            }
        }

        protected Task ShowAddEmployeeModal()
        {
            var currentUrl = Navigation.Uri;
            Navigation.NavigateTo($"/employee/new?returnUrl={Uri.EscapeDataString(currentUrl)}", true);
            return Task.CompletedTask;
        }

        // Method to refresh data (useful for testing)
        protected async Task RefreshData()
        {
            await LoadEmployees();
        }
    }
}
