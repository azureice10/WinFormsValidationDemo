using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WinFormsValidationDemo.Helpers
{
    internal class ValidationHelper
    {
        public static IList<ValidationResult> Validate(object obj)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(obj, null, null);

            Validator.TryValidateObject(obj, context, results, validateAllProperties: true);
            return results;
        }
    }
}
