using Common.Extensions;
using DomainModels.Import;
using Validations.Interfaces;

namespace Validations.Validators
{
    public class CompareValidator : IValidator
	{
		/// <summary>
		/// 
		/// </summary>
		public virtual string Name => Common.Constants.Constants.Validators.CompareValidator.Name;

		/// <summary>
		/// 
		/// </summary>
		public virtual Common.Enumerations.Validations.ValidationCategories ValidationCategory => Common.Enumerations.Validations.ValidationCategories.Compare;

		/// <summary>
		/// 
		/// </summary>
		/// <param name="data"></param>
		/// <param name="parameters"></param>
		/// <param name="validationResult"></param>
		/// <returns></returns>
		public virtual bool TryValidate(dynamic data, Dictionary<string, dynamic> parameters, out List<ValidationResult> validationResults)
		{
			validationResults = new List<ValidationResult>();

			if (!(data is Property) ||
				parameters == null ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.CompareValidator.Parameters.PropertyName) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.CompareValidator.Parameters.ValueToCompare) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.CompareValidator.Parameters.PropertyType) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.CompareValidator.Parameters.ComparisonType) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.CompareValidator.Parameters.IgnoreCase))
			{
				validationResults.Add(new ValidationResult
				{
					GeneralDescription = Common.Constants.Constants.ValidationResultTemplate.InvalidInput.GeneralDescription,
					DetailDescription = Common.Constants.Constants.ValidationResultTemplate.InvalidInput.DetailDescriptionTemplate,
					SeverityLevel = Common.Enumerations.Common.SeverityLevels.Error,
					ValidationCode = Common.Constants.Constants.ValidationResultTemplate.InvalidInput.ValidationCode,
					ValidationCategory = Common.Constants.Constants.ValidationResultTemplate.InvalidInput.ValidationCategory
				});
				return false;
			}

			dynamic valueToCompare = parameters[Common.Constants.Constants.Validators.CompareValidator.Parameters.ValueToCompare];
			string propertyType = parameters[Common.Constants.Constants.Validators.CompareValidator.Parameters.PropertyType];
			Common.Enumerations.Validations.ComparisonTypes comparisonType = (Common.Enumerations.Validations.ComparisonTypes)((int)parameters[Common.Constants.Constants.Validators.CompareValidator.Parameters.ComparisonType]);
			bool ignoreCase = parameters[Common.Constants.Constants.Validators.CompareValidator.Parameters.IgnoreCase];

			var parsedType = Type.GetType(propertyType);

			var property = (Property)data;

			if (Compare(comparisonType, parsedType, property.Value, valueToCompare, ignoreCase))
			{
				return true;
			}

			validationResults.Add(new ValidationResult
			{
				GeneralDescription = Common.Constants.Constants.ValidationResultTemplate.CompareValidator.GeneralDescription,
				DetailDescription = StringExtensions.Sanitize(string.Format(Common.Constants.Constants.ValidationResultTemplate.CompareValidator.DetailDescriptionTemplate,
															  property.Value,
															  comparisonType.ToString(),
															  valueToCompare)),
				SeverityLevel = Common.Enumerations.Common.SeverityLevels.Error,
				ValidationCode = Common.Constants.Constants.ValidationResultTemplate.CompareValidator.ValidationCode,
				ValidationCategory = Common.Constants.Constants.ValidationResultTemplate.CompareValidator.ValidationCategory
			});
			return false;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="comparisonTypes"></param>
		/// <param name="propertyType"></param>
		/// <param name="sourceValue"></param>
		/// <param name="targetValue"></param>
		/// <param name="ignoreCase"></param>
		/// <returns></returns>
		private bool Compare(Common.Enumerations.Validations.ComparisonTypes comparisonTypes, Type propertyType, dynamic sourceValue, dynamic targetValue, bool ignoreCase)
		{
			switch (comparisonTypes)
			{
				case Common.Enumerations.Validations.ComparisonTypes.EqualTo:
					return propertyType == typeof(string) ?
						   string.Compare(sourceValue, targetValue, ignoreCase) == 0 :
						   sourceValue == targetValue;

				case Common.Enumerations.Validations.ComparisonTypes.GreaterThan:
					return propertyType == typeof(string) ?
						   string.Compare(sourceValue, targetValue, ignoreCase) > 0 :
						   sourceValue > targetValue;

				case Common.Enumerations.Validations.ComparisonTypes.LessThan:
					return propertyType == typeof(string) ?
						   string.Compare(sourceValue, targetValue, ignoreCase) < 0 :
						   sourceValue < targetValue;

				case Common.Enumerations.Validations.ComparisonTypes.GreaterThanOrEqualTo:
					return propertyType == typeof(string) ?
						   string.Compare(sourceValue, targetValue, ignoreCase) >= 0 :
						   sourceValue >= targetValue;

				case Common.Enumerations.Validations.ComparisonTypes.LessThanOrEqualTo:
					return propertyType == typeof(string) ?
						   string.Compare(sourceValue, targetValue, ignoreCase) <= 0 :
						   sourceValue <= targetValue;

				default:
					return false;
			}
		}
	}
}
