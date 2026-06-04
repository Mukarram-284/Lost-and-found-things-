using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;


namespace LostAndFound.Helpers.Validators;

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class ValidateComplexTypeAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            var results = new List<ValidationResult>();

            if (value is IEnumerable enumerable && !(value is string))
            {
                int index = 0;
                foreach (var item in enumerable)
                {
                    if (item != null)
                    {
                        var context = new ValidationContext(item, null, null);
                        Validator.TryValidateObject(item, context, results, validateAllProperties: true);
                    }
                    index++;
                }
            }
            else
            {
                var context = new ValidationContext(value, null, null);
                Validator.TryValidateObject(value, context, results, validateAllProperties: true);
            }

            if (results.Any())
            {
                return new ValidationResult(string.Join("; ", results.Select(r => r.ErrorMessage)));
            }

            return ValidationResult.Success;
        }
    }

