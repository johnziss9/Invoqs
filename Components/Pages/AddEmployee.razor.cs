using Microsoft.AspNetCore.Components;
using Invoqs.Models;
using Invoqs.Interfaces;

namespace Invoqs.Components.Pages
{
    public partial class AddEmployee : ComponentBase
    {
        [Inject] private IEmployeeService EmployeeService { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;

        [SupplyParameterFromQuery] public string? ReturnUrl { get; set; }

        protected CreateEmployeeModel newEmployee = new();
        protected bool isSaving = false;
        protected string errorMessage = "";
        protected string successMessage = "";

        private ApiValidationError? validationErrors;

        protected override void OnInitialized()
        {
            // Initialize with default values
            newEmployee = new CreateEmployeeModel
            {
                FirstName = "",
                LastName = "",
                IdCardNumber = "",
                SocialInsuranceNumber = "",
                Email = "",
                Phone = "",
                Notes = "",
                StartDate = DateTime.Today,
                IsActive = true
            };
        }

        private async Task HandleValidSubmit()
        {
            try
            {
                isSaving = true;
                errorMessage = "";
                successMessage = "";
                validationErrors = null;

                var (createdEmployee, errors) = await EmployeeService.CreateEmployeeAsync(newEmployee);

                if (createdEmployee != null)
                {
                    successMessage = $"Ο υπάλληλος '{createdEmployee.FullName}' δημιουργήθηκε με επιτυχία!";
                    StateHasChanged();

                    // Show success message briefly, then navigate to employee details
                    await Task.Delay(1500);
                    Navigation.NavigateTo($"/employee/{createdEmployee.Id}", forceLoad: true);
                }
                else if (errors != null)
                {
                    validationErrors = errors;
                    errorMessage = "Παρακαλώ διορθώστε τα σφάλματα πιο κάτω.";
                }
                else
                {
                    errorMessage = "Η δημιουργία του υπαλλήλου απέτυχε.";
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Σφάλμα δημιουργίας υπαλλήλου: {ex.Message}";
            }
            finally
            {
                isSaving = false;
                StateHasChanged();
            }
        }

        private void HandleInvalidSubmit()
        {
            errorMessage = "Παρακαλώ ελέγξτε τη φόρμα για σφάλματα και προσπαθήστε ξανά.";
            successMessage = "";
            StateHasChanged();
        }

        private string GetFieldErrorClass(string fieldName)
        {
            if (validationErrors?.GetFieldErrors(fieldName).Any() == true)
                return "form-control is-invalid";
            return "form-control";
        }

        protected string GetReturnUrl()
        {
            return string.IsNullOrWhiteSpace(ReturnUrl) ? "/employees" : ReturnUrl;
        }

        protected string GetPreviewName()
        {
            var name = $"{newEmployee.FirstName} {newEmployee.LastName}".Trim();
            return string.IsNullOrWhiteSpace(name) ? "Όνομα Υπαλλήλου" : name;
        }

        protected string GetEmployeeInitials()
        {
            var first = string.IsNullOrWhiteSpace(newEmployee.FirstName) ? "" : newEmployee.FirstName.Trim()[..1];
            var last = string.IsNullOrWhiteSpace(newEmployee.LastName) ? "" : newEmployee.LastName.Trim()[..1];
            var initials = $"{first}{last}".ToUpperInvariant();
            return string.IsNullOrEmpty(initials) ? "?" : initials;
        }

        protected void UpdatePreview()
        {
            // This method is called after each field update to refresh the preview
            StateHasChanged();
        }
    }
}
