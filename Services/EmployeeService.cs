using Invoqs.Interfaces;
using Invoqs.Models;
using System.Text.Json;

namespace Invoqs.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;
        private readonly JsonSerializerOptions _jsonOptions;

        public EmployeeService(HttpClient httpClient, IAuthService authService)
        {
            _httpClient = httpClient;
            _authService = authService;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<List<EmployeeModel>> GetAllEmployeesAsync()
        {
            try
            {
                var token = await _authService.GetTokenAsync();
                _authService.AddAuthorizationHeader(_httpClient, token);

                var response = await _httpClient.GetAsync("employees");

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await _authService.LogoutAsync();
                    return new List<EmployeeModel>();
                }

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<EmployeeModel>>(_jsonOptions)
                    ?? new List<EmployeeModel>();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error fetching employees: {ex.Message}");
                return new List<EmployeeModel>();
            }
        }

        public async Task<EmployeeModel?> GetEmployeeByIdAsync(int id)
        {
            try
            {
                var token = await _authService.GetTokenAsync();
                _authService.AddAuthorizationHeader(_httpClient, token);

                var response = await _httpClient.GetAsync($"employees/{id}");

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await _authService.LogoutAsync();
                    return null;
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return null;

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<EmployeeModel>(_jsonOptions);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error fetching employee {id}: {ex.Message}");
                return null;
            }
        }

        public async Task<List<EmployeeSummaryModel>> GetActiveEmployeeSummariesAsync()
        {
            try
            {
                var token = await _authService.GetTokenAsync();
                _authService.AddAuthorizationHeader(_httpClient, token);

                var response = await _httpClient.GetAsync("employees/summaries");

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await _authService.LogoutAsync();
                    return new List<EmployeeSummaryModel>();
                }

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<EmployeeSummaryModel>>(_jsonOptions)
                    ?? new List<EmployeeSummaryModel>();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error fetching employee summaries: {ex.Message}");
                return new List<EmployeeSummaryModel>();
            }
        }

        public async Task<List<PayslipModel>> GetEmployeePayslipsAsync(int employeeId)
        {
            try
            {
                var token = await _authService.GetTokenAsync();
                _authService.AddAuthorizationHeader(_httpClient, token);

                var response = await _httpClient.GetAsync($"employees/{employeeId}/payslips");

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await _authService.LogoutAsync();
                    return new List<PayslipModel>();
                }

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<PayslipModel>>(_jsonOptions)
                    ?? new List<PayslipModel>();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error fetching payslips for employee {employeeId}: {ex.Message}");
                return new List<PayslipModel>();
            }
        }

        public async Task<(EmployeeModel? Employee, ApiValidationError? ValidationErrors)> CreateEmployeeAsync(CreateEmployeeModel model)
        {
            try
            {
                var token = await _authService.GetTokenAsync();
                _authService.AddAuthorizationHeader(_httpClient, token);

                var response = await _httpClient.PostAsJsonAsync("employees", ToRequestBody(model));

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await _authService.LogoutAsync();
                    throw new UnauthorizedAccessException("Authentication required");
                }

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    var validationErrors = JsonSerializer.Deserialize<ApiValidationError>(errorContent, _jsonOptions);
                    return (null, validationErrors);
                }

                response.EnsureSuccessStatusCode();
                var created = await response.Content.ReadFromJsonAsync<EmployeeModel>(_jsonOptions);
                return (created, null);
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Error creating employee: {ex.Message}");
            }
        }

        public async Task<(EmployeeModel? Employee, ApiValidationError? ValidationErrors)> UpdateEmployeeAsync(int id, UpdateEmployeeModel model)
        {
            try
            {
                var token = await _authService.GetTokenAsync();
                _authService.AddAuthorizationHeader(_httpClient, token);

                var response = await _httpClient.PutAsJsonAsync($"employees/{id}", ToRequestBody(model));

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await _authService.LogoutAsync();
                    throw new UnauthorizedAccessException("Authentication required");
                }

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    var validationErrors = JsonSerializer.Deserialize<ApiValidationError>(errorContent, _jsonOptions);
                    return (null, validationErrors);
                }

                response.EnsureSuccessStatusCode();
                var updated = await response.Content.ReadFromJsonAsync<EmployeeModel>(_jsonOptions);
                return (updated, null);
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Error updating employee: {ex.Message}");
            }
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            try
            {
                var token = await _authService.GetTokenAsync();
                _authService.AddAuthorizationHeader(_httpClient, token);

                var response = await _httpClient.DeleteAsync($"employees/{id}");

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await _authService.LogoutAsync();
                    return false;
                }

                // The API refuses to delete an employee who has payslips and returns its own
                // Greek explanation; surface that rather than a generic failure.
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new InvalidOperationException(ApiError.Extract(errorContent));
                }

                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error deleting employee {id}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// The create and update forms hold nullable inputs so they can start empty. The API
        /// expects concrete values, so they are unwrapped here.
        /// </summary>
        private static object ToRequestBody(CreateEmployeeModel model) => new
        {
            firstName = model.FirstName,
            lastName = model.LastName,
            idCardNumber = model.IdCardNumber,
            socialInsuranceNumber = model.SocialInsuranceNumber,
            basicSalary = model.BasicSalary ?? 0m,
            email = model.Email,
            phone = model.Phone,
            startDate = model.StartDate ?? DateTime.Today,
            endDate = model.EndDate,
            isActive = model.IsActive,
            notes = model.Notes
        };

        private static object ToRequestBody(UpdateEmployeeModel model) => new
        {
            firstName = model.FirstName,
            lastName = model.LastName,
            idCardNumber = model.IdCardNumber,
            socialInsuranceNumber = model.SocialInsuranceNumber,
            basicSalary = model.BasicSalary ?? 0m,
            email = model.Email,
            phone = model.Phone,
            startDate = model.StartDate ?? DateTime.Today,
            endDate = model.EndDate,
            isActive = model.IsActive,
            notes = model.Notes
        };
    }
}
