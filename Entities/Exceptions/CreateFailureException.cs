using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Entities.Exceptions;

public abstract class CreateFailureException : Exception
{
    protected CreateFailureException(Object failedObject) 
        : base($"Failed to create object of type: {failedObject.GetType()}. Object: {JsonSerializer.Serialize(failedObject)}") 
    {
        
    }
}
