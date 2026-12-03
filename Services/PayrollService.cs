using Invoqs.Interfaces;
using Invoqs.Models;
using System.Text.Json;

namespace Invoqs.Services
{
    public class PayrollService : IPayrollService
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;
        private readonly JsonSerializerOptions _jsonOptions;

        public PayrollService(HttpClient httpClient, IAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        // ---------- Runs ----------

        public async Task<List<PayrollRunSummaryModel>> GetAllRunsAsync()
        {
            try
            {
                var token = await _authService.GetTokenAsync();
                _authService.AddAuthorizationHeader(_httpClient, token);

                var response = await _httpClient.GetAsync("payroll/runs");

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await _authService.LogoutAsync();
                    return new List<PayrollRunSummaryModel>();
                }

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<PayrollRunSummaryModel>>(_jsonOptions)
                    ?? new List<PayrollRunSummaryModel>();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error fetching payroll runs: {ex.Message}");
                return new List<PayrollRunSummaryModel>();
            }
        }

        public async Task<PayrollRunModel?> GetRunByIdAsync(int id)
        {
            try
            {
                var token = await _authService.GetTokenAsync();
                _authService.AddAuthorizationHeader(_httpClient, token);

                var response = await _httpClient.GetAsync($"payroll/runs/{id}");

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await _authService.LogoutAsync();
                    return null;
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return null;

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<PayrollRunModel>(_jsonOptions);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error fetching payroll run {id}: {ex.Message}");
                return null;
            }
        }

        public async Task<PayrollRunModel?> CreateRunAsync(CreatePayrollRunModel model)
        {
            try
            {
                var token = await _authService.GetTokenAsync();
                _authService.AddAuthorizationHeader(_httpClient, token);

                var requestBody = new
                {
                    year = model.Year,
                    month = model.Month,
                    notes = model.Notes
                };

                var response = await _httpClient.PostAsJsonAsync("payroll/runs", requestBody);
                await ThrowIfRefusedAsync(response);

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<PayrollRunModel>(_jsonOptions);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error creating payroll run: {ex.Message}");
                throw new InvalidOperationException("Δεν ήταν δυνατή η σύνδεση με τον διακομιστή.");
            }
        }

        public async Task<bool> DeleteRunAsync(int id)
        {
            try
            {
                var token = await _authService.GetTokenAsync();
                _authService.AddAuthorizationHeader(_httpClient, token);

                var response = await _httpClient.DeleteAsync($"payroll/runs/{id}");

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await _authService.LogoutAsync();
                    return false;
                }

                await ThrowIfRefusedAsync(response);
                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error deleting payroll run {id}: {ex.Message}");
                throw;
            }
        }

        // ---------- Payslips ----------

        public async Task<PayslipModel?> GetPayslipByIdAsync(int id)
        {
            try
            {
                var token = await _authService.GetTokenAsync();
                _authService.AddAuthorizationHeader(_httpClient, token);

                var response = await _httpClient.GetAsync($"payroll/payslips/{id}");

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await _authService.LogoutAsync();
                    return null;
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return null;

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<PayslipModel>(_jsonOptions);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error fetching payslip {id}: {ex.Message}");
                return null;
            }
        }

        public async Task<PayslipModel?> UpdatePayslipAsync(int id, UpdatePayslipModel model)
        {
            var requestBody = new
            {
                basicSalary = model.BasicSalary ?? 0m,
                daysAbsent = model.DaysAbsent,
                travelAllowance = model.TravelAllowance
            };

            return await SendPayslipCommandAsync(
                () => _httpClient.PutAsJsonAsync($"payroll/payslips/{id}", requestBody),
                $"updating payslip {id}");
        }

        public async Task<PayslipModel?> IssuePayslipAsync(int id) =>
            await SendPayslipCommandAsync(
                () => _httpClient.PostAsync($"payroll/payslips/{id}/issue", null),
                $"issuing payslip {id}");

        public async Task<PayslipModel?> CancelPayslipAsync(int id, CancelPayslipModel model)
        {
            var content = JsonContent.Create(new
            {
                CancellationReason = model.CancellationReason,
                CancellationNotes = model.CancellationNotes
            });

            return await SendPayslipCommandAsync(
                () => _httpClient.PostAsync($"payroll/payslips/{id}/cancel", content),
                $"cancelling payslip {id}");
        }

        public async Task<PayslipModel?> RegeneratePayslipAsync(int id) =>
            await SendPayslipCommandAsync(
                () => _httpClient.PostAsync($"payroll/payslips/{id}/regenerate", null),
                $"regenerating payslip {id}");

        public async Task<bool> SendPayslipAsync(int id, List<string> recipientEmails)
        {
            try
            {
                var token = await _authService.GetTokenAsync();
                _authService.AddAuthorizationHeader(_httpClient, token);

                var content = JsonContent.Create(new { RecipientEmails = recipientEmails });
                var response = await _httpClient.PostAsync($"payroll/payslips/{id}/send", content);

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await _authService.LogoutAsync();
                    return false;
                }

                await ThrowIfRefusedAsync(response);
                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error sending payslip {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<byte[]?> DownloadPayslipPdfAsync(int id)
        {
            try
            {
                var token = await _authService.GetTokenAsync();
                _authService.AddAuthorizationHeader(_httpClient, token);

                var response = await _httpClient.GetAsync($"payroll/payslips/{id}/pdf");

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await _authService.LogoutAsync();
                    return null;
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return null;

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsByteArrayAsync();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error downloading payslip PDF {id}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// The payslip lifecycle commands all behave the same way: authorise, call, surface the
        /// API's refusal if there is one, deserialize the updated payslip.
        /// </summary>
        private async Task<PayslipModel?> SendPayslipCommandAsync(
            Func<Task<HttpResponseMessage>> call, string operation)
        {
            try
            {
                var token = await _authService.GetTokenAsync();
                _authService.AddAuthorizationHeader(_httpClient, token);

                var response = await call();

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await _authService.LogoutAsync();
                    return null;
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return null;

                await ThrowIfRefusedAsync(response);

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<PayslipModel>(_jsonOptions);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error {operation}: {ex.Message}");
                throw new InvalidOperationException("Δεν ήταν δυνατή η σύνδεση με τον διακομιστή.");
            }
        }

        /// <summary>
        /// Payroll rules live on the server, so a 400 here means a deliberate refusal with a
        /// Greek explanation attached, not a malformed request.
        /// </summary>
        private static async Task ThrowIfRefusedAsync(HttpResponseMessage response)
        {
            if (response.StatusCode != System.Net.HttpStatusCode.BadRequest)
                return;

            var errorContent = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(ApiError.Extract(errorContent));
        }
    }
}
