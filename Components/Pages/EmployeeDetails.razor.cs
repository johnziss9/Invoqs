using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Invoqs.Models;
using Invoqs.Interfaces;

namespace Invoqs.Components.Pages
{
    public partial class EmployeeDetails : ComponentBase
    {
        [Parameter] public int EmployeeId { get; set; }

        [Inject] private IEmployeeService EmployeeService { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;
        [Inject] private IJSRuntime JSRuntime { get; set; } = default!;

        protected EmployeeModel? employee;
        protected List<PayslipModel> recentPayslips = new();
        protected bool isLoading = true;
        protected string errorMessage = string.Empty;

        private bool showDeleteConfirmation = false;
        private bool isDeleting = false;

        protected override async Task OnInitializedAsync()
        {
            await LoadEmployeeData();
        }

        protected override async Task OnParametersSetAsync()
        {
            if (EmployeeId > 0)
            {
                await LoadEmployeeData();
            }
        }

        private async Task LoadEmployeeData()
        {
            try
            {
                isLoading = true;
                errorMessage = string.Empty;

                employee = await EmployeeService.GetEmployeeByIdAsync(EmployeeId);

                if (employee != null)
                {
                    // The API already returns these newest first; the take keeps the card short.
                    var allPayslips = await EmployeeService.GetEmployeePayslipsAsync(EmployeeId);

                    recentPayslips = allPayslips
                        .OrderByDescending(p => p.Year)
                        .ThenByDescending(p => p.Month)
                        .Take(10)
                        .ToList();

                    await JSRuntime.InvokeVoidAsync("eval", $"document.title = 'Στοιχεία Υπαλλήλου - {employee.FullName.Replace("'", "\\'")} - Invoqs'");
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Σφάλμα φόρτωσης υπαλλήλου: {ex.Message}";
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }

        private void ShowDeleteConfirmation()
        {
            showDeleteConfirmation = true;
            StateHasChanged();
        }

        private void HideDeleteConfirmation()
        {
            showDeleteConfirmation = false;
            StateHasChanged();
        }

        private async Task ConfirmDelete()
        {
            if (employee == null) return;

            try
            {
                isDeleting = true;

                var success = await EmployeeService.DeleteEmployeeAsync(employee.Id);

                if (success)
                {
                    Navigation.NavigateTo("/employees", true);
                }
                else
                {
                    errorMessage = "Η διαγραφή του υπαλλήλου απέτυχε.";
                    showDeleteConfirmation = false;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                showDeleteConfirmation = false;
            }
            finally
            {
                isDeleting = false;
                StateHasChanged();
            }
        }

        private string GetDeleteButtonText()
        {
            if (employee?.TotalPayslips > 0)
                return "Δεν γίνεται διαγραφή";

            return "Διαγραφή Υπαλλήλου";
        }

        private string GetDeleteDisabledReason()
        {
            if (employee?.TotalPayslips > 0)
                return "Δεν γίνεται διαγραφή υπαλλήλου με μισθοδοσίες. Ορίστε τον ως ανενεργό.";

            return "";
        }
    }
}
