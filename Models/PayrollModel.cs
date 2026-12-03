using System.ComponentModel.DataAnnotations;

namespace Invoqs.Models;

public enum PayslipStatus
{
    Draft = 0,
    Issued = 1,
    Cancelled = 2
}

/// <summary>
/// Mirrors PayrollRunDTO on the API.
/// </summary>
public class PayrollRunModel
{
    public int Id { get; set; }
    public string RunNumber { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Month { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }

    public List<PayslipModel> Payslips { get; set; } = new();

    public int PayslipCount { get; set; }
    public decimal TotalGross { get; set; }
    public decimal TotalEmployeeDeductions { get; set; }
    public decimal TotalNet { get; set; }
    public decimal TotalEmployerCost { get; set; }

    public string PeriodDisplayName => $"{GreekMonths.Name(Month)} {Year}";
}

/// <summary>
/// Mirrors PayrollRunSummaryDTO on the API.
/// </summary>
public class PayrollRunSummaryModel
{
    public int Id { get; set; }
    public string RunNumber { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Month { get; set; }
    public DateTime CreatedDate { get; set; }
    public int PayslipCount { get; set; }
    public decimal TotalGross { get; set; }
    public decimal TotalNet { get; set; }
    public decimal TotalEmployerCost { get; set; }

    public string PeriodDisplayName => $"{GreekMonths.Name(Month)} {Year}";
}

public class CreatePayrollRunModel
{
    [Required(ErrorMessage = "Το έτος είναι υποχρεωτικό")]
    [Range(2000, 2100, ErrorMessage = "Παρακαλώ εισάγετε έγκυρο έτος")]
    public int Year { get; set; } = DateTime.Today.Year;

    [Required(ErrorMessage = "Ο μήνας είναι υποχρεωτικός")]
    [Range(1, 12, ErrorMessage = "Παρακαλώ επιλέξτε μήνα")]
    public int Month { get; set; } = DateTime.Today.Month;

    public string? Notes { get; set; }
}

/// <summary>
/// Mirrors PayslipDTO on the API. Every figure comes from the server; nothing is
/// recalculated here.
/// </summary>
public class PayslipModel
{
    public int Id { get; set; }
    public string PayslipNumber { get; set; } = string.Empty;
    public int PayrollRunId { get; set; }
    public string PayrollRunNumber { get; set; } = string.Empty;

    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeIdCardNumber { get; set; } = string.Empty;
    public string EmployeeSocialInsuranceNumber { get; set; } = string.Empty;
    public string? EmployeeEmail { get; set; }

    public int Year { get; set; }
    public int Month { get; set; }
    public PayslipStatus Status { get; set; }

    public decimal BasicSalary { get; set; }
    public int DaysAbsent { get; set; }
    public decimal TravelAllowance { get; set; }

    public decimal ContributionBase { get; set; }

    public decimal HolidayFund { get; set; }
    public decimal SocialInsuranceEmployer { get; set; }
    public decimal GhsEmployer { get; set; }
    public decimal SocialCohesion { get; set; }
    public decimal Redundancy { get; set; }
    public decimal IndustrialTraining { get; set; }
    public decimal TotalEmployerContributions { get; set; }

    public decimal SocialInsuranceEmployee { get; set; }
    public decimal GhsEmployee { get; set; }
    public decimal IncomeTax { get; set; }
    public decimal TotalEmployeeDeductions { get; set; }

    public decimal NetPay { get; set; }
    public decimal TotalPayable { get; set; }

    public decimal HolidayFundRate { get; set; }
    public decimal SocialInsuranceEmployerRate { get; set; }
    public decimal GhsEmployerRate { get; set; }
    public decimal SocialCohesionRate { get; set; }
    public decimal RedundancyRate { get; set; }
    public decimal IndustrialTrainingRate { get; set; }
    public decimal SocialInsuranceEmployeeRate { get; set; }
    public decimal GhsEmployeeRate { get; set; }

    public DateTime? IssuedDate { get; set; }
    public bool IsSent { get; set; }
    public DateTime? SentDate { get; set; }
    public DateTime? CancelledDate { get; set; }
    public string? CancellationReason { get; set; }
    public string? CancellationNotes { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }

    public string PeriodDisplayName => $"{GreekMonths.Name(Month)} {Year}";

    public bool IsEditable => Status == PayslipStatus.Draft;

    public string StatusDisplayName => Status switch
    {
        PayslipStatus.Draft => "Πρόχειρο",
        PayslipStatus.Issued => "Εκδόθηκε",
        PayslipStatus.Cancelled => "Ακυρώθηκε",
        _ => "Άγνωστο"
    };

    public string StatusBadgeClass => Status switch
    {
        PayslipStatus.Draft => "bg-secondary",
        PayslipStatus.Issued => "bg-success",
        PayslipStatus.Cancelled => "bg-danger",
        _ => "bg-secondary"
    };

    public string StatusIcon => Status switch
    {
        PayslipStatus.Draft => "bi-pencil-square",
        PayslipStatus.Issued => "bi-check-circle",
        PayslipStatus.Cancelled => "bi-x-circle",
        _ => "bi-question-circle"
    };
}

/// <summary>
/// Edit form for a draft payslip. Nullable so the inputs can be cleared.
/// </summary>
public class UpdatePayslipModel
{
    [Required(ErrorMessage = "Ο μικτός μισθός είναι υποχρεωτικός")]
    [Range(0.01, 1000000, ErrorMessage = "Ο μικτός μισθός πρέπει να είναι μεγαλύτερος από μηδέν")]
    public decimal? BasicSalary { get; set; }

    [Range(0, 31, ErrorMessage = "Οι μέρες απουσίας πρέπει να είναι μεταξύ 0 και 31")]
    public int DaysAbsent { get; set; }

    [Range(0, 1000000, ErrorMessage = "Τα οδοιπορικά δεν μπορούν να είναι αρνητικά")]
    public decimal TravelAllowance { get; set; }
}

public class CancelPayslipModel
{
    [Required(ErrorMessage = "Ο λόγος ακύρωσης είναι υποχρεωτικός")]
    [StringLength(500, MinimumLength = 3, ErrorMessage = "Ο λόγος ακύρωσης πρέπει να είναι τουλάχιστον 3 χαρακτήρες")]
    public string CancellationReason { get; set; } = string.Empty;

    public string? CancellationNotes { get; set; }
}

/// <summary>
/// Greek month names. The UI has no localization framework, so these sit inline with the
/// rest of the app's Greek strings.
/// </summary>
public static class GreekMonths
{
    private static readonly string[] Names =
    {
        "Ιανουάριος", "Φεβρουάριος", "Μάρτιος", "Απρίλιος", "Μάιος", "Ιούνιος",
        "Ιούλιος", "Αύγουστος", "Σεπτέμβριος", "Οκτώβριος", "Νοέμβριος", "Δεκέμβριος"
    };

    public static string Name(int month) =>
        month >= 1 && month <= 12 ? Names[month - 1] : "Μ/Δ";

    public static IEnumerable<(int Number, string Name)> All()
    {
        for (var i = 1; i <= 12; i++)
            yield return (i, Names[i - 1]);
    }
}
