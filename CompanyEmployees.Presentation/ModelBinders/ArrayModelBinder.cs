using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEmployees.Presentation.ModelBinders;

public class ArrayModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        if(!bindingContext.ModelMetadata.IsEnumerableType)
        {
            bindingContext.Result = ModelBindingResult.Failed();
            return Task.CompletedTask;
        }

        var providedValue = bindingContext.ValueProvider.GetValue(bindingContext.ModelName).ToString();
        providedValue = providedValue.Trim('(', ')');

        if (string.IsNullOrEmpty(providedValue))
        {
            bindingContext.Result = ModelBindingResult.Success(null);
            return Task.CompletedTask;
        }

        //var genericType = bindingContext.ModelType.GetType().GenericTypeArguments[0];

        //var genericType = bindingContext.ModelType.GetInterfaces().GetType().GenericTypeArguments[0];

       // var genericType = bindingContext.ModelType.GetGenericTypeDefinition().GetGenericArguments()[0];

        //var genericType = bindingContext.ModelType.GetInterfaces()
        //.FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>))
        //?.GetGenericArguments()[0];

        //var converter = TypeDescriptor.GetConverter(genericType);

        //var objectArray = providedValue.Split(new[] {','}, StringSplitOptions.RemoveEmptyEntries).Select(x => converter.ConvertFromString(x.Trim())).ToArray();

        var objectArray = providedValue.Split(new[] {','}, StringSplitOptions.RemoveEmptyEntries).Select(x => Guid.Parse(x)).ToArray();

        //var guidArray = Array.CreateInstance(genericType, objectArray.Length);

        //var guidArray = Array.CreateInstance(Guid, objectArray.Length);

        //objectArray.CopyTo(guidArray, 0);
        //bindingContext.Model = guidArray;

        bindingContext.Model = objectArray;

        bindingContext.Result = ModelBindingResult.Success(bindingContext.Model);

        return Task.CompletedTask;
    }
}
