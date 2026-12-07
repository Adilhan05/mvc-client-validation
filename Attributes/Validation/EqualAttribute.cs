using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace MVCDemo.Attributes.Validation
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public class EqualAttribute : ValidationAttribute, IClientValidatable
    {
        private readonly object _valueToCompare;

        public EqualAttribute(object valueToCompare)
        {
            _valueToCompare = valueToCompare;
        }

        public override bool IsValid(object value)
        {
            if (value == null) return _valueToCompare == null;
            return value.ToString() == _valueToCompare.ToString();
        }

        // --- Вот эта часть нужна для клиентской валидации ---
        public IEnumerable<ModelClientValidationRule> GetClientValidationRules(
            ModelMetadata metadata, ControllerContext context)
        {
            var rule = new ModelClientValidationRule()
            {
                ErrorMessage = this.FormatErrorMessage(metadata.DisplayName),
                ValidationType = "equal" // Имя правила для JS
            };

            rule.ValidationParameters.Add("valuetocompare", this._valueToCompare);

            yield return rule;
        }
    }
}
