using Common.Extensions;
using Validations.Interfaces;
using DomainModels.Import;

namespace Validations.Validators
{
    /// <summary>
    /// 
    /// </summary>
    public class RequiredPropertyValidator : IValidator
	{
		/// <summary>
		/// 
		/// </summary>
		public string Name => Common.Constants.Constants.Validators.RequiredPropertyValidator.Name;

		/// <summary>
		/// 
		/// </summary>
		public Common.Enumerations.Validations.ValidationCategories ValidationCategory => Common.Enumerations.Validations.ValidationCategories.Required;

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
				!parameters.ContainsKey(Common.Constants.Constants.Validators.RequiredPropertyValidator.Parameters.PropertyName))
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

			if(!string.IsNullOrWhiteSpace(data.Value))
			{
				return true;
			}

			data.ValidationResults.Add(new ValidationResult
			{
				GeneralDescription = Common.Constants.Constants.ValidationResultTemplate.RequiredProperty.GeneralDescription,
				DetailDescription = StringExtensions.Sanitize(string.Format(Common.Constants.Constants.ValidationResultTemplate.RequiredProperty.DetailDescriptionTemplate, 
															  parameters[Common.Constants.Constants.Validators.RequiredPropertyValidator.Parameters.PropertyName])),
				SeverityLevel = Common.Enumerations.Common.SeverityLevels.Error,
				ValidationCode = Common.Constants.Constants.ValidationResultTemplate.RequiredProperty.ValidationCode,
				ValidationCategory = Common.Constants.Constants.ValidationResultTemplate.RequiredProperty.ValidationCategory
			});
			return false;
		}
	}
}
