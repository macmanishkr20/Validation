using Common.Extensions;
using Validations.Interfaces;
using DomainModels.Import;

namespace Validations.Validators
{
    public class PropertyCompareValidator : CompareValidator, IValidator
	{
		/// <summary>
		/// 
		/// </summary>
		public override string Name => Common.Constants.Constants.Validators.PropertyCompareValidator.Name;

		/// <summary>
		/// 
		/// </summary>
		public override Common.Enumerations.Validations.ValidationCategories ValidationCategory => Common.Enumerations.Validations.ValidationCategories.Compare;

		/// <summary>
		/// 
		/// </summary>
		/// <param name="data"></param>
		/// <param name="parameters"></param>
		/// <param name="validationResults"></param>
		/// <returns></returns>
		public override bool TryValidate(dynamic data, Dictionary<string, dynamic> parameters, out List<ValidationResult> validationResults)
		{
			validationResults = new List<ValidationResult>();

			if (!(data is PropertyBag) ||
				parameters == null ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.PropertyCompareValidator.Parameters.PropertyName) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.PropertyCompareValidator.Parameters.PropertyNameToCompare) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.PropertyCompareValidator.Parameters.ComparisonType) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.PropertyCompareValidator.Parameters.PropertyType))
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

			var bag = (PropertyBag)data;

			var sourceProperty = bag.Properties[parameters[Common.Constants.Constants.Validators.PropertyCompareValidator.Parameters.PropertyName]];
			var targetProperty = bag.Properties[parameters[Common.Constants.Constants.Validators.PropertyCompareValidator.Parameters.PropertyNameToCompare]];

			if(!sourceProperty.IsValid || !targetProperty.IsValid)
			{
				return false;
			}

			var validationParameters = new Dictionary<string, dynamic>
			{
				{ Common.Constants.Constants.Validators.CompareValidator.Parameters.PropertyName,  parameters[Common.Constants.Constants.Validators.PropertyCompareValidator.Parameters.PropertyName] },
				{ Common.Constants.Constants.Validators.CompareValidator.Parameters.ValueToCompare, targetProperty.Value },
				{ Common.Constants.Constants.Validators.CompareValidator.Parameters.PropertyType,  parameters[Common.Constants.Constants.Validators.PropertyCompareValidator.Parameters.PropertyType] },
				{ Common.Constants.Constants.Validators.CompareValidator.Parameters.ComparisonType,  parameters[Common.Constants.Constants.Validators.PropertyCompareValidator.Parameters.ComparisonType] },
				{ Common.Constants.Constants.Validators.CompareValidator.Parameters.IgnoreCase,  parameters.ContainsKey(Common.Constants.Constants.Validators.PropertyCompareValidator.Parameters.IgnoreCase) ?
																				parameters[Common.Constants.Constants.Validators.PropertyCompareValidator.Parameters.IgnoreCase] : false }
			};

			if (base.TryValidate((object)sourceProperty, validationParameters, out List<ValidationResult> valResult))
			{
				return true;
			}

			data.ValidationResults.Add(new ValidationResult
			{
				GeneralDescription = Common.Constants.Constants.ValidationResultTemplate.PropertyCompare.GeneralDescription,
				DetailDescription = StringExtensions.Sanitize(string.Format(Common.Constants.Constants.ValidationResultTemplate.PropertyCompare.DetailDescriptionTemplate,
															  parameters[Common.Constants.Constants.Validators.TextLengthValidator.Parameters.PropertyName],
															  parameters[Common.Constants.Constants.Validators.PropertyCompareValidator.Parameters.ComparisonType],
															  parameters[Common.Constants.Constants.Validators.PropertyCompareValidator.Parameters.PropertyNameToCompare],
															  sourceProperty.Value,
															  targetProperty.Value)),
				SeverityLevel = Common.Enumerations.Common.SeverityLevels.Error,
				ValidationCode = Common.Constants.Constants.ValidationResultTemplate.PropertyCompare.ValidationCode,
				ValidationCategory = Common.Constants.Constants.ValidationResultTemplate.PropertyCompare.ValidationCategory
			});

			return false;
		}
	}
}
