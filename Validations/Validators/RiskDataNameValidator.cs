using Common.Extensions;
using Validations.Interfaces;
using DomainModels.Import;

namespace Validations.Validators
{
    public class RiskDataNameValidator : CompareValidator, IValidator
	{
		/// <summary>
		/// 
		/// </summary>
		public override string Name => Common.Constants.Constants.Validators.GlobalRiskNameValidator.Name;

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

			if (!(data is Property) ||
				parameters == null ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.GlobalRiskNameValidator.Parameters.PropertyName) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.GlobalRiskNameValidator.Parameters.InputGlobalRiskName))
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

			if(!data.IsValid)
			{
				return false;
			}

			var userEnteredRiskDataName = parameters[Common.Constants.Constants.Validators.GlobalRiskNameValidator.Parameters.InputGlobalRiskName];

			var validationParameters = new Dictionary<string, dynamic>
			{
				{ Common.Constants.Constants.Validators.CompareValidator.Parameters.PropertyName,  parameters[Common.Constants.Constants.Validators.GlobalRiskNameValidator.Parameters.PropertyName] },
				{ Common.Constants.Constants.Validators.CompareValidator.Parameters.ValueToCompare, userEnteredRiskDataName },
				{ Common.Constants.Constants.Validators.CompareValidator.Parameters.PropertyType,  typeof(string).ToString() },
				{ Common.Constants.Constants.Validators.CompareValidator.Parameters.ComparisonType,  Common.Enumerations.Validations.ComparisonTypes.EqualTo },
				{ Common.Constants.Constants.Validators.CompareValidator.Parameters.IgnoreCase,  true }
			};

			if(base.TryValidate((object)data.Value, validationParameters, out List<ValidationResult> valResult))
			{
				return true;
			}	

			data.ValidationResults.Add(new ValidationResult
			{
				GeneralDescription = Common.Constants.Constants.ValidationResultTemplate.GlobalRiskNameMismatch.GeneralDescription,
				DetailDescription = StringExtensions.Sanitize(string.Format(Common.Constants.Constants.ValidationResultTemplate.GlobalRiskNameMismatch.DetailDescriptionTemplate,
															  parameters[Common.Constants.Constants.Validators.TextLengthValidator.Parameters.PropertyName],
                                                              userEnteredRiskDataName,
															  data.Value)),
				SeverityLevel = Common.Enumerations.Common.SeverityLevels.Error,
				ValidationCode = Common.Constants.Constants.ValidationResultTemplate.GlobalRiskNameMismatch.ValidationCode,
				ValidationCategory = Common.Constants.Constants.ValidationResultTemplate.GlobalRiskNameMismatch.ValidationCategory
			});

			return false;
		}
	}
}
