using Common.Extensions;
using Validations.Interfaces;
using DomainModels.Import;

namespace Validations.Validators
{
    public class MissingPropertyValidator : IValidator
	{
		/// <summary>
		/// 
		/// </summary>
		public string Name => Common.Constants.Constants.Validators.MissingPropertiesValidator.Name;

		/// <summary>
		/// 
		/// </summary>
		public Common.Enumerations.Validations.ValidationCategories ValidationCategory => Common.Enumerations.Validations.ValidationCategories.Template;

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

			if (!(data is List<string>) ||
				parameters == null ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.MissingPropertiesValidator.Parameters.ExpectedColumns) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.MissingPropertiesValidator.Parameters.RowNumber) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.MissingPropertiesValidator.Parameters.ExpectedColumnsMinimumIndex) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.MissingPropertiesValidator.Parameters.ExpectedColumnsMaximumIndex) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.MissingPropertiesValidator.Parameters.ReceivedColumnsMinimumIndex) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.MissingPropertiesValidator.Parameters.ReceivedColumnsMaximumIndex))
			{
				validationResults.Add(new ValidationResult
				{
					SeverityLevel = Common.Enumerations.Common.SeverityLevels.Error,
					ValidationCode = Common.Constants.Constants.ValidationResultTemplate.InvalidInput.ValidationCode,
					ValidationCategory = Common.Constants.Constants.ValidationResultTemplate.InvalidInput.ValidationCategory,
					GeneralDescription = Common.Constants.Constants.ValidationResultTemplate.InvalidInput.GeneralDescription,
					DetailDescription = Common.Constants.Constants.ValidationResultTemplate.InvalidInput.DetailDescriptionTemplate
				});
				return false;
			}

			var expectedColumns = (List<string>)parameters[Common.Constants.Constants.Validators.MissingPropertiesValidator.Parameters.ExpectedColumns];
			var rowNumber = (int)parameters[Common.Constants.Constants.Validators.MissingPropertiesValidator.Parameters.RowNumber];
			var expectedColumnsMinimumIndex = (int)parameters[Common.Constants.Constants.Validators.MissingPropertiesValidator.Parameters.ExpectedColumnsMinimumIndex];
			var expectedColumnsMaximumIndex = (int)parameters[Common.Constants.Constants.Validators.MissingPropertiesValidator.Parameters.ExpectedColumnsMaximumIndex];
			var receivedColumnsMinimumIndex = (int)parameters[Common.Constants.Constants.Validators.MissingPropertiesValidator.Parameters.ReceivedColumnsMinimumIndex];
			var receivedColumnsMaximumIndex = (int)parameters[Common.Constants.Constants.Validators.MissingPropertiesValidator.Parameters.ReceivedColumnsMaximumIndex];
			var receiveRowContent = (List<string>)data;

			if (expectedColumns.Count == receiveRowContent.Count ||
				(expectedColumnsMinimumIndex >= receivedColumnsMinimumIndex &&
				 expectedColumnsMaximumIndex <= receivedColumnsMaximumIndex))
			{
				return true;
			}

			validationResults.Add(new ValidationResult
			{
				SeverityLevel = Common.Enumerations.Common.SeverityLevels.Error,
				ValidationCode = Common.Constants.Constants.ValidationResultTemplate.MissingProperties.ValidationCode,
				ValidationCategory = Common.Constants.Constants.ValidationResultTemplate.MissingProperties.ValidationCategory,
				GeneralDescription = Common.Constants.Constants.ValidationResultTemplate.MissingProperties.GeneralDescription,
				DetailDescription = StringExtensions.Sanitize(string.Format(Common.Constants.Constants.ValidationResultTemplate.MissingProperties.DetailDescriptionTemplate,
															 rowNumber,
															 string.Join(Common.Constants.Constants.Characters.Comma, expectedColumns),
															 string.Join(Common.Constants.Constants.Characters.Comma, receiveRowContent)))
			});
			return false;
		}
	}
}
