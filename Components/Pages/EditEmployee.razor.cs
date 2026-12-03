using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Invoqs.Models;
using Invoqs.Interfaces;

namespace Invoqs.Components.Pages
{
    public partial class EditEmployee : ComponentBase
    {
        [Parameter] public int EmployeeId { get; set; }

        [Inject] private IEmployeeService EmployeeService { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;
        [Inject] private IJSRuntime JSRuntime { get; set; } = default!;

        [SupplyParameterFromQuery] public string? ReturnUrl { get; set; }

        protected EmployeeModel? employee;
        protected UpdateEmployeeModel editEmployee = new();
        protected bool isLoading = true;
        protected bool isSaving = false;
        protected bool isDeleting = false;
        protected bool showDeleteConfirmation = false;
        protected string errorMessage = "";
        protected string successMessage = "";

        private ApiValidationError? validationErrors;

        protected override async Task OnInitializedAsync()
        {
            await LoadEmployee();
        }

        protected override async Task OnParametersSetAsync()
        {
            if (EmployeeId > 0)
            {
                await LoadEmployee();
            }
        }

        private string GetReturnUrl()
        {
            return !string.IsNullOrEmpty(ReturnUrl) ? ReturnUrl : "/employees";
        }

        private async Task LoadEmployee()
        {
            try
            {
                isLoading = true;
                errorMessage = "";

                employee = await EmployeeService.GetEmployeeByIdAsync(EmployeeId);

                if (employee == null)
                {
                    errorMessage = "Ο υπάλληλος δεν βρέθηκε.";
                }
                else
                {
                    editEmployee = new UpdateEmployeeModel
                    {
                        FirstName = employee.FirstName,
                        LastName = employee.LastName,
                        IdCardNumber = employee.IdCardNumber,
                        SocialInsuranceNumber = employee.SocialInsuranceNumber,
                        BasicSalary = employee.BasicSalary,
                        Email = employee.Email,
                        Phone = employee.Phone,
                        StartDate = employee.StartDate,
                        EndDate = employee.EndDate,
                        IsActive = employee.IsActive,
                        Notes = employee.Notes
                    };

                    await JSRuntime.InvokeVoidAsync("eval", $"document.title = 'Επεξεργασία Υπαλλήλου - {employee.FullName.Replace("'", "\\'")} - Invoqs'");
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

        private async Task HandleValidSubmit()
        {
            if (employee == null) return;

            try
            {
                isSaving = true;
                errorMessage = "";
                successMessage = "";
                validationErrors = null;

                var (updatedEmployee, errors) = await EmployeeService.UpdateEmployeeAsync(employee.Id, editEmployee);

                if (updatedEmployee != null)
                {
                    employee = updatedEmployee;

                    successMessage = "Ο υπάλληλος ενημερώθηκε με επιτυχία!";
                    StateHasChanged();

                    await Task.Delay(1500);
                    Navigation.NavigateTo($"/employee/{employee.Id}", forceLoad: true);
                }
                else if (errors != null)
                {
                    validationErrors = errors;
                    errorMessage = "Παρακαλώ διορθώστε τα σφάλματα πιο κάτω.";
                }
                else
                {
                    errorMessage = "Η ενημέρωση του υπαλλήλου απέτυχε.";
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Σφάλμα αποθήκευσης υπαλλήλου: {ex.Message}";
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

        private string GetFieldErrorClass(string fieldName)
        {
            if (validationErrors?.GetFieldErrors(fieldName).Any() == true)
                return "form-control is-invalid";
            return "form-control";
        }
    }
}
