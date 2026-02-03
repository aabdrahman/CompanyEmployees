using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObjects;

public record CompanyForCreationDto
{
    [Required(ErrorMessage = "Name is a required field.")]
    [MaxLength(60, ErrorMessage = "Maximum length for Name is 60 characters.")]
    public string? Name { get; init; }
    [Required(ErrorMessage = "Address is a required field.")]
    [MaxLength(60, ErrorMessage = "Maximum length for Address is 60 characters")]
    public string? Address { get; init; }
    [Required(ErrorMessage = "Country is a required field.")]
    [MaxLength(20, ErrorMessage = "Maximum lebgth for country is 20 characters")]
    public string? Country { get; init; }
}
