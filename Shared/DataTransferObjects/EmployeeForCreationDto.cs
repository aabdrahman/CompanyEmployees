using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObjects;

public record EmployeeForCreationDto
{
    //Guid companyId,
    [Required(ErrorMessage = "Employee Name is a required field.")]
    [MaxLength(30, ErrorMessage = "Maximum Length for name is 30 characters.")]
    public string? Name { get; init; }
    [Required(ErrorMessage = "Position is a required fild")]
    [MaxLength(20, ErrorMessage = "Maximum Length for Position is 20 characters.")]
    public string? Position { get; init; }
    [Required(ErrorMessage = "Age is a required field.")]
    [Range(18, int.MaxValue, ErrorMessage = "Age is required and cannot be less than 18 years")]
    public int Age { get; init; }
}