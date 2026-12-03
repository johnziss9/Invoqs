using Microsoft.AspNetCore.Components;
using Invoqs.Models;
using Invoqs.Interfaces;

namespace Invoqs.Components.Pages
{
    public partial class CreatePayrollRun : ComponentBase
    {
        [Inject] private IPayrollService PayrollService { get; set; } = default!;
        [Inject] private IEmployeeService EmployeeService { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;

        private CreatePayrollRunModel model = new();
        private List<EmployeeSummaryModel> activeEmployees = new();
        private bool isLoadingEmployees = true;
        private bool isSubmitting = false;
        private string? errorMessage;

        protected override async Task OnInitializedAsync()
        {
            // Default to the month just finished, which is the one being paid.
            var lastMonth = DateTime.Today.AddMonths(-1);
            model.Year = lastMonth.Year;
            model.Month = lastMonth.Month;

            await LoadActiveEmployees();
        }

        private async Task LoadActiveEmployees()
        {
            try
            {
                isLoadingEmployees = true;
                activeEmployees = await EmployeeService.GetActiveEmployeeSummariesAsync();
            }
            catch (Exception ex)
            {
                errorMessage = $"Σφάλμα φόρτωσης υπαλλήλων: {ex.Message}";
            }
            finally
            {
                isLoadingEmployees = false;
                StateHasChanged();
            }
        }

        private async Task HandleValidSubmit()
        {
            try
            {
                isSubmitting = true;
                errorMessage = null;
                StateHasChanged();

                var result = await PayrollService.CreateRunAsync(model);

                if (result != null)
                {
                    Navigation.NavigateTo($"/payroll/{result.Id}", forceLoad: true);
                }
                else
                {
                    errorMessage = "Η δημιουργία της μισθοδοσίας απέτυχε.";
                }
            }
            catch (InvalidOperationException ex)
            {
                // The API refuses a duplicate month or a run with no active employees, and its
                // message is already in Greek.
                errorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                errorMessage = $"Σφάλμα: {ex.Message}";
            }
            finally
            {
                isSubmitting = false;
                StateHasChanged();
            }
        }
    }
}
