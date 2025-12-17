using Common.Extensions;
using Validations.Interfaces;
using DomainModels.Import;

namespace Validations.Validators
{
    public class TextlengthValidator : IValidator
	{
		/// <summary>
		/// 
		/// </summary>
		public string Name => Common.Constants.Constants.Validators.TextLengthValidator.Name;

		/// <summary>
		/// 
		/// </summary>
		public Common.Enumerations.Validations.ValidationCategories ValidationCategory => Common.Enumerations.Validations.ValidationCategories.Range;

		/// <summary>
		/// 
		/// </summary>
		/// <param name="data"></param>
		/// <param name="parameters"></param>
		/// <param name="validationResult"></param>
		/// <returns></returns>
		public bool TryValidate(dynamic data, Dictionary<string, dynamic> parameters, out List<ValidationResult> validationResults)
		{
			validationResults = new List<ValidationResult>();

			if (!(data is Property) ||
				parameters == null ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.TextLengthValidator.Parameters.PropertyName) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.TextLengthValidator.Parameters.MinimumLength) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.TextLengthValidator.Parameters.MaximumLength))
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

			int minimumLength = (int)parameters[Common.Constants.Constants.Validators.TextLengthValidator.Parameters.MinimumLength];
			int maximumLength = (int)parameters[Common.Constants.Constants.Validators.TextLengthValidator.Parameters.MaximumLength];

			if (!data.IsValid || (data.Value.Length >= minimumLength && data.Value.Length <= maximumLength))
			{
				return true;
			}

			data.ValidationResults.Add(new ValidationResult
			{
				GeneralDescription = Common.Constants.Constants.ValidationResultTemplate.TextLength.GeneralDescription,
				DetailDescription = StringExtensions.Sanitize(string.Format(Common.Constants.Constants.ValidationResultTemplate.TextLength.DetailDescriptionTemplate,
															  parameters[Common.Constants.Constants.Validators.TextLengthValidator.Parameters.PropertyName],
															  minimumLength,
															  maximumLength,
															  data.Value,
															  string.IsNullOrWhiteSpace(data.Value) ? 0 : data.Value.Length)),
				SeverityLevel = Common.Enumerations.Common.SeverityLevels.Error,
				ValidationCode = Common.Constants.Constants.ValidationResultTemplate.TextLength.ValidationCode,
				ValidationCategory = Common.Constants.Constants.ValidationResultTemplate.TextLength.ValidationCategory
			});
			return false;
		}
	}
}
