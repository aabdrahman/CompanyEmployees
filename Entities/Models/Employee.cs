using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models;

public class Employee
{
    [Column("EmployeeId")]
    public Guid Id { get; set; }
    [Required(ErrorMessage = "Employee name is a required field")]
    [MaxLength(30, ErrorMessage = "Maximum length for the name is 30 characters")]
    public string? Name { get; set; }
    [Required(ErrorMessage = "Age is a required field")]
    public int Age { get; set; }
    [Required(ErrorMessage = "Position is a required field")]
    [MaxLength(20, ErrorMessage = "Maximum length for position is 20 characters")]
    public string? Position { get; set; }

    [ForeignKey(nameof(company))]
    public Guid CompanyId { get; set; }
    public Company? company { get; set; }
}
