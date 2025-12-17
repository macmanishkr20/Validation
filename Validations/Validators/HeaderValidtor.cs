using Common;
using Common.Extensions;
using DomainModels.Import;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Validations.Interfaces;

namespace Validations.Validators
{
	public class HeaderValidtor : IValidator
	{
		/// <summary>
		/// 
		/// </summary>
		public string Name => Common.Constants.Constants.Validators.HeaderValidator.Name;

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
				!parameters.ContainsKey(Common.Constants.Constants.Validators.HeaderValidator.Parameters.ExpectedColumns) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.HeaderValidator.Parameters.IgnoreCase))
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

			var expectedColumns = (List<string>)parameters[Common.Constants.Constants.Validators.HeaderValidator.Parameters.ExpectedColumns];
			var ignoreCase = parameters.ContainsKey(Common.Constants.Constants.Validators.HeaderValidator.Parameters.IgnoreCase);
			var actualColumns = (List<string>)data;

			if (expectedColumns.All(expcol => actualColumns.Any(actcol => string.Compare(expcol, actcol, ignoreCase) == 0 )))
			{
				return true;
			}

			validationResults.Add(new ValidationResult
			{
				SeverityLevel = Common.Enumerations.Common.SeverityLevels.Error,
				ValidationCode = Common.Constants.Constants.ValidationResultTemplate.HeaderMismatch.ValidationCode,
				ValidationCategory = Common.Constants.Constants.ValidationResultTemplate.HeaderMismatch.ValidationCategory,
				GeneralDescription = Common.Constants.Constants.ValidationResultTemplate.HeaderMismatch.GeneralDescription,
				DetailDescription = StringExtensions.Sanitize(string.Format(Common.Constants.Constants.ValidationResultTemplate.HeaderMismatch.DetailDescriptionTemplate,
															 string.Join(Common.Constants.Constants.Characters.Comma, expectedColumns),
															 string.Join(Common.Constants.Constants.Characters.Comma, actualColumns)))
			});
			return false;
		}
	}
}
