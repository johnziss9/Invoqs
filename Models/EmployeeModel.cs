using System.ComponentModel.DataAnnotations;

namespace Invoqs.Models;

/// <summary>
/// Mirrors EmployeeDTO on the API.
/// </summary>
public class EmployeeModel
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string IdCardNumber { get; set; } = string.Empty;
    public string SocialInsuranceNumber { get; set; } = string.Empty;
    public decimal BasicSalary { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }

    public int TotalPayslips { get; set; }
    public int PayslipsThisYear { get; set; }
    public decimal YtdGross { get; set; }
    public decimal YtdDeductions { get; set; }
    public decimal YtdNet { get; set; }
    public decimal YtdEmployerCost { get; set; }

    public string StatusBadgeClass => IsActive ? "bg-success" : "bg-secondary";
    public string StatusDisplayName => IsActive ? "Ενεργός" : "Ανενεργός";

    public string Initials
    {
        get
        {
            var first = string.IsNullOrWhiteSpace(FirstName) ? "" : FirstName.Trim()[..1];
            var last = string.IsNullOrWhiteSpace(LastName) ? "" : LastName.Trim()[..1];
            var initials = $"{first}{last}".ToUpperInvariant();
            return string.IsNullOrEmpty(initials) ? "?" : initials;
        }
    }
}

public class EmployeeSummaryModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public decimal BasicSalary { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// Create form model. Nullable where the input should start empty.
/// </summary>
public class CreateEmployeeModel
{
    [Required(ErrorMessage = "Το όνομα είναι υποχρεωτικό")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Το όνομα πρέπει να είναι μεταξύ 2 και 100 χαρακτήρων")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Το επώνυμο είναι υποχρεωτικό")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Το επώνυμο πρέπει να είναι μεταξύ 2 και 100 χαρακτήρων")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ο αριθμός ταυτότητας είναι υποχρεωτικός")]
    [StringLength(50)]
    public string IdCardNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ο Α.Κ.Α. είναι υποχρεωτικός")]
    [StringLength(50)]
    public string SocialInsuranceNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ο μικτός μισθός είναι υποχρεωτικός")]
    [Range(0.01, 1000000, ErrorMessage = "Ο μικτός μισθός πρέπει να είναι μεγαλύτερος από μηδέν")]
    public decimal? BasicSalary { get; set; }

    [EmailAddress(ErrorMessage = "Παρακαλώ εισάγετε έγκυρο email")]
    [StringLength(255)]
    public string? Email { get; set; }

    [StringLength(50)]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Η ημερομηνία έναρξης είναι υποχρεωτική")]
    public DateTime? StartDate { get; set; } = DateTime.Today;

    public DateTime? EndDate { get; set; }

    public bool IsActive { get; set; } = true;

    public string? Notes { get; set; }
}

public class UpdateEmployeeModel
{
    [Required(ErrorMessage = "Το όνομα είναι υποχρεωτικό")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Το όνομα πρέπει να είναι μεταξύ 2 και 100 χαρακτήρων")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Το επώνυμο είναι υποχρεωτικό")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Το επώνυμο πρέπει να είναι μεταξύ 2 και 100 χαρακτήρων")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ο αριθμός ταυτότητας είναι υποχρεωτικός")]
    [StringLength(50)]
    public string IdCardNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ο Α.Κ.Α. είναι υποχρεωτικός")]
    [StringLength(50)]
    public string SocialInsuranceNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ο μικτός μισθός είναι υποχρεωτικός")]
    [Range(0.01, 1000000, ErrorMessage = "Ο μικτός μισθός πρέπει να είναι μεγαλύτερος από μηδέν")]
    public decimal? BasicSalary { get; set; }

    [EmailAddress(ErrorMessage = "Παρακαλώ εισάγετε έγκυρο email")]
    [StringLength(255)]
    public string? Email { get; set; }

    [StringLength(50)]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Η ημερομηνία έναρξης είναι υποχρεωτική")]
    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public bool IsActive { get; set; } = true;

    public string? Notes { get; set; }
}
