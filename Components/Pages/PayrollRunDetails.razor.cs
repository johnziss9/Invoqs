using Microsoft.AspNetCore.Components;
using Invoqs.Models;
using Invoqs.Interfaces;

namespace Invoqs.Components.Pages
{
    public partial class PayrollRunDetails : ComponentBase
    {
        [Parameter] public int RunId { get; set; }

        [Inject] private IPayrollService PayrollService { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;

        private PayrollRunModel? run;
        private bool isLoading = true;
        private string? errorMessage;
        private string? successMessage;

        private bool showIssueAllConfirmation = false;
        private bool showDeleteModal = false;

        private bool isProcessing = false;
        private bool isDeleting = false;

        private int DraftCount => run?.Payslips.Count(p => p.Status == PayslipStatus.Draft) ?? 0;
        private int IssuedCount => run?.Payslips.Count(p => p.Status == PayslipStatus.Issued) ?? 0;
        private int CancelledCount => run?.Payslips.Count(p => p.Status == PayslipStatus.Cancelled) ?? 0;

        protected override async Task OnInitializedAsync()
        {
            await LoadRun();
        }

        private async Task LoadRun()
        {
            try
            {
                isLoading = true;
                run = await PayrollService.GetRunByIdAsync(RunId);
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

        private void ShowIssueAllConfirmation()
        {
            showIssueAllConfirmation = true;
            StateHasChanged();
        }

        private void HideIssueAllConfirmation()
        {
            showIssueAllConfirmation = false;
            StateHasChanged();
        }

        /// <summary>
        /// Issues each draft in turn. One failure does not stop the rest, so a single bad
        /// payslip cannot block a whole month's payroll; the count of failures is reported.
        /// </summary>
        private async Task ConfirmIssueAll()
        {
            if (run == null) return;

            try
            {
                isProcessing = true;
                errorMessage = null;
                successMessage = null;
                StateHasChanged();

                var drafts = run.Payslips.Where(p => p.Status == PayslipStatus.Draft).ToList();
                var issued = 0;
                var failures = new List<string>();

                foreach (var draft in drafts)
                {
                    try
                    {
                        var result = await PayrollService.IssuePayslipAsync(draft.Id);
                        if (result != null)
                            issued++;
                        else
                            failures.Add(draft.PayslipNumber);
                    }
                    catch (InvalidOperationException ex)
                    {
                        failures.Add($"{draft.PayslipNumber} ({ex.Message})");
                    }
                }

                showIssueAllConfirmation = false;

                if (issued > 0)
                    successMessage = $"Εκδόθηκαν {issued} μισθοδοσίες.";

                if (failures.Any())
                    errorMessage = $"Δεν εκδόθηκαν: {string.Join(", ", failures)}";

                await LoadRun();
            }
            catch (Exception ex)
            {
                errorMessage = $"Σφάλμα: {ex.Message}";
                showIssueAllConfirmation = false;
            }
            finally
            {
                isProcessing = false;
                StateHasChanged();
            }
        }

        private void ShowDeleteModal()
        {
            showDeleteModal = true;
            StateHasChanged();
        }

        private void HideDeleteModal()
        {
            showDeleteModal = false;
            StateHasChanged();
        }

        private async Task ConfirmDelete()
        {
            try
            {
                isDeleting = true;
                StateHasChanged();

                var result = await PayrollService.DeleteRunAsync(RunId);

                if (result)
                {
                    Navigation.NavigateTo("/payroll", forceLoad: true);
                }
                else
                {
                    errorMessage = "Σφάλμα διαγραφής.";
                    showDeleteModal = false;
                }
            }
            catch (InvalidOperationException ex)
            {
                errorMessage = ex.Message;
                showDeleteModal = false;
            }
            catch (Exception ex)
            {
                errorMessage = $"Σφάλμα: {ex.Message}";
                showDeleteModal = false;
            }
            finally
            {
                isDeleting = false;
                StateHasChanged();
            }
        }
    }
}
