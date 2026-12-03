using Microsoft.AspNetCore.Components;
using Invoqs.Models;

namespace Invoqs.Components.UI
{
    public partial class EmployeeCard : ComponentBase
    {
        [Parameter] public EmployeeModel Employee { get; set; } = new();
        [Parameter] public EventCallback<EmployeeModel> OnViewPayslips { get; set; }
        [Parameter] public EventCallback<EmployeeModel> OnDelete { get; set; }

        [Inject] private NavigationManager Navigation { get; set; } = default!;

        private bool showDeleteConfirmation = false;
        private bool isDeleting = false;
        private string? errorMessage;

        private void EditEmployee(int employeeId)
        {
            var currentUrl = Navigation.Uri;
            Navigation.NavigateTo($"/employee/{employeeId}/edit?returnUrl={Uri.EscapeDataString(currentUrl)}", true);
        }

        private void ShowDeleteConfirmation()
        {
            // Payroll records have to survive, so an employee who has ever been paid cannot be
            // removed. The API refuses it too; this just saves the round trip.
            if (Employee.TotalPayslips > 0)
            {
                errorMessage = "Ο υπάλληλος έχει μισθοδοσίες και δεν μπορεί να διαγραφεί. Ορίστε τον ως ανενεργό.";
                StateHasChanged();
                return;
            }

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
            isDeleting = true;
            StateHasChanged();

            try
            {
                await OnDelete.InvokeAsync(Employee);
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
            if (Employee.TotalPayslips > 0)
                return "Δεν γίνεται διαγραφή (υπάρχουν μισθοδοσίες)";

            return "Διαγραφή Υπαλλήλου";
        }

        private string GetDeleteDisabledReason()
        {
            if (Employee.TotalPayslips > 0)
                return "Δεν γίνεται διαγραφή υπαλλήλου με μισθοδοσίες. Ορίστε τον ως ανενεργό.";

            return "";
        }
    }
}
