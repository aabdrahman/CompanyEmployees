using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Exceptions;

public sealed class MaxAgeRangeBadRequestException : BadRequestException
{
    public MaxAgeRangeBadRequestException(uint maxAge, uint minAge) : base($"Oops...\nThe minimum Age: {minAge} is greater than maximum Age: {maxAge}")
    {
    }
}
