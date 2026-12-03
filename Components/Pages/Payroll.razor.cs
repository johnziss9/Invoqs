using Microsoft.AspNetCore.Components;
using Invoqs.Models;
using Invoqs.Interfaces;

namespace Invoqs.Components.Pages
{
    public partial class Payroll : ComponentBase
    {
        [Inject] private IPayrollService PayrollService { get; set; } = default!;

        private List<PayrollRunSummaryModel> runs = new();
        private bool isLoading = true;
        private string? errorMessage;

        protected override async Task OnInitializedAsync()
        {
            await LoadRuns();
        }

        private async Task LoadRuns()
        {
            try
            {
                isLoading = true;
                errorMessage = null;

                runs = await PayrollService.GetAllRunsAsync();
            }
            catch (Exception ex)
            {
                errorMessage = $"Σφάλμα φόρτωσης μισθοδοσιών: {ex.Message}";
                runs = new List<PayrollRunSummaryModel>();
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }
    }
}
