using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Invoqs.Models;
using Invoqs.Interfaces;

namespace Invoqs.Components.Pages
{
    public partial class PayslipDetails : ComponentBase
    {
        [Parameter] public int PayslipId { get; set; }

        [Inject] private IPayrollService PayrollService { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;
        [Inject] private IJSRuntime JSRuntime { get; set; } = default!;

        private PayslipModel? payslip;
        private bool isLoading = true;
        private string? errorMessage;
        private string? successMessage;

        private bool showEditModal = false;
        private bool showIssueConfirmation = false;
        private bool showEmailModal = false;
        private bool showCancelModal = false;
        private bool showRegenerateConfirmation = false;

        private UpdatePayslipModel editModel = new();
        private CancelPayslipModel cancelModel = new();

        private string emailRecipient = string.Empty;
        private string? emailError;
        private string? editError;
        private string? cancelError;

        private bool isSending = false;
        private bool isDownloading = false;
        private bool isProcessing = false;
        private bool isSaving = false;

        protected override async Task OnInitializedAsync()
        {
            await LoadPayslip();
        }

        private async Task LoadPayslip()
        {
            try
            {
                isLoading = true;
                payslip = await PayrollService.GetPayslipByIdAsync(PayslipId);

                if (payslip != null && !string.IsNullOrWhiteSpace(payslip.EmployeeEmail))
                {
                    emailRecipient = payslip.EmployeeEmail;
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Σφάλμα φόρτωσης: {ex.Message}";
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }

        // ---------- Edit ----------

        private void ShowEditModal()
        {
            if (payslip == null) return;

            editError = null;
            editModel = new UpdatePayslipModel
            {
                BasicSalary = payslip.BasicSalary,
                DaysAbsent = payslip.DaysAbsent,
                TravelAllowance = payslip.TravelAllowance
            };
            showEditModal = true;
            StateHasChanged();
        }

        private void HideEditModal()
        {
            showEditModal = false;
            StateHasChanged();
        }

        private async Task SaveEdit()
        {
            try
            {
                isSaving = true;
                editError = null;
                StateHasChanged();

                var result = await PayrollService.UpdatePayslipAsync(PayslipId, editModel);

                if (result != null)
                {
                    payslip = result;
                    showEditModal = false;
                    successMessage = "Τα ποσά ενημερώθηκαν και υπολογίστηκαν ξανά.";
                }
                else
                {
                    editError = "Η ενημέρωση απέτυχε.";
                }
            }
            catch (InvalidOperationException ex)
            {
                editError = ex.Message;
            }
            catch (Exception ex)
            {
                editError = $"Σφάλμα: {ex.Message}";
            }
            finally
            {
                isSaving = false;
                StateHasChanged();
            }
        }

        // ---------- Issue ----------

        private void ShowIssueConfirmation()
        {
            showIssueConfirmation = true;
            StateHasChanged();
        }

        private void HideIssueConfirmation()
        {
            showIssueConfirmation = false;
            StateHasChanged();
        }

        private async Task ConfirmIssue()
        {
            try
            {
                isProcessing = true;
                errorMessage = null;
                StateHasChanged();

                var result = await PayrollService.IssuePayslipAsync(PayslipId);

                showIssueConfirmation = false;

                if (result != null)
                {
                    payslip = result;
                    successMessage = "Η μισθοδοσία εκδόθηκε.";
                }
                else
                {
                    errorMessage = "Η έκδοση απέτυχε.";
                }
            }
            catch (InvalidOperationException ex)
            {
                errorMessage = ex.Message;
                showIssueConfirmation = false;
            }
            catch (Exception ex)
            {
                errorMessage = $"Σφάλμα: {ex.Message}";
                showIssueConfirmation = false;
            }
            finally
            {
                isProcessing = false;
                StateHasChanged();
            }
        }

        // ---------- PDF ----------

        private async Task DownloadPdf()
        {
            try
            {
                isDownloading = true;
                StateHasChanged();

                var pdfBytes = await PayrollService.DownloadPayslipPdfAsync(PayslipId);

                if (pdfBytes != null && pdfBytes.Length > 0)
                {
                    var fileName = $"{payslip?.PayslipNumber ?? $"PS-{PayslipId}"}.pdf";
                    await JSRuntime.InvokeVoidAsync("downloadFile", fileName, "application/pdf", pdfBytes);
                }
                else
                {
                    errorMessage = "Σφάλμα δημιουργίας PDF.";
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Σφάλμα: {ex.Message}";
            }
            finally
            {
                isDownloading = false;
                StateHasChanged();
            }
        }

        // ---------- Email ----------

        private void ShowEmailModal()
        {
            emailError = null;
            showEmailModal = true;
            StateHasChanged();
        }

        private void HideEmailModal()
        {
            showEmailModal = false;
            StateHasChanged();
        }

        private async Task SendEmail()
        {
            if (string.IsNullOrWhiteSpace(emailRecipient))
            {
                emailError = "Παρακαλώ εισάγετε email παραλήπτη.";
                return;
            }

            try
            {
                isSending = true;
                emailError = null;
                StateHasChanged();

                var result = await PayrollService.SendPayslipAsync(PayslipId, new List<string> { emailRecipient });

                if (result)
                {
                    showEmailModal = false;
                    successMessage = "Η μισθοδοσία απεστάλη.";
                    await LoadPayslip();
                }
                else
                {
                    emailError = "Η αποστολή απέτυχε. Παρακαλώ δοκιμάστε ξανά.";
                }
            }
            catch (InvalidOperationException ex)
            {
                emailError = ex.Message;
            }
            catch (Exception ex)
            {
                emailError = $"Σφάλμα: {ex.Message}";
            }
            finally
            {
                isSending = false;
                StateHasChanged();
            }
        }

        // ---------- Cancel ----------

        private void ShowCancelModal()
        {
            cancelError = null;
            cancelModel = new CancelPayslipModel();
            showCancelModal = true;
            StateHasChanged();
        }

        private void HideCancelModal()
        {
            showCancelModal = false;
            StateHasChanged();
        }

        private async Task ConfirmCancel()
        {
            try
            {
                isProcessing = true;
                cancelError = null;
                StateHasChanged();

                var result = await PayrollService.CancelPayslipAsync(PayslipId, cancelModel);

                if (result != null)
                {
                    payslip = result;
                    showCancelModal = false;
                    successMessage = "Η μισθοδοσία ακυρώθηκε.";
                }
                else
                {
                    cancelError = "Η ακύρωση απέτυχε.";
                }
            }
            catch (InvalidOperationException ex)
            {
                cancelError = ex.Message;
            }
            catch (Exception ex)
            {
                cancelError = $"Σφάλμα: {ex.Message}";
            }
            finally
            {
                isProcessing = false;
                StateHasChanged();
            }
        }

        // ---------- Regenerate ----------

        private void ShowRegenerateConfirmation()
        {
            showRegenerateConfirmation = true;
            StateHasChanged();
        }

        private void HideRegenerateConfirmation()
        {
            showRegenerateConfirmation = false;
            StateHasChanged();
        }

        private async Task ConfirmRegenerate()
        {
            try
            {
                isProcessing = true;
                errorMessage = null;
                StateHasChanged();

                var result = await PayrollService.RegeneratePayslipAsync(PayslipId);

                showRegenerateConfirmation = false;

                if (result != null)
                {
                    // The replacement is a new payslip, so send the user to it.
                    Navigation.NavigateTo($"/payslip/{result.Id}", forceLoad: true);
                }
                else
                {
                    errorMessage = "Η δημιουργία διορθωμένης μισθοδοσίας απέτυχε.";
                }
            }
            catch (InvalidOperationException ex)
            {
                errorMessage = ex.Message;
                showRegenerateConfirmation = false;
            }
            catch (Exception ex)
            {
                errorMessage = $"Σφάλμα: {ex.Message}";
                showRegenerateConfirmation = false;
            }
            finally
            {
                isProcessing = false;
                StateHasChanged();
            }
        }
    }
}
