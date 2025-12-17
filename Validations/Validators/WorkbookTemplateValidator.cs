using Common.Extensions;
using Validations.Interfaces;
using DomainModels.Import;
using MetadataStore.Model;

namespace Validations.Validators
{
    public class WorkbookTemplateValidator : IValidator
	{
		/// <summary>
		/// 
		/// </summary>
		public string Name => Common.Constants.Constants.Validators.WorkbookTemplateValidator.Name;

		/// <summary>
		/// 
		/// </summary>
		public Common.Enumerations.Validations.ValidationCategories ValidationCategory => Common.Enumerations.Validations.ValidationCategories.Template;

		/// <summary>
		/// 
		/// </summary>
		/// <param name="data"></param>
		/// <param name="parameters"></param>
		/// <param name="validationResults"></param>
		/// <returns></returns>
		public bool TryValidate(dynamic data, Dictionary<string, dynamic> parameters, out List<ValidationResult> validationResults)
		{
			validationResults = new List<ValidationResult>();

			if (!(data is ImportData) ||
				parameters == null ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.WorkbookTemplateValidator.Parameters.ImportMetadata))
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

			var importData = (ImportData)data;
			var importMetadata = (ImportMetadata)parameters[Common.Constants.Constants.Validators.WorkbookTemplateValidator.Parameters.ImportMetadata];

			if(importMetadata.Sheets.All(metadata => 
										 metadata.IsRepeatable ||
										 importData.Sheets.Any(x => metadata.Name == x.Name)))
			{
				return true;
			}

			data.ValidationResults.Add(new ValidationResult
			{
				GeneralDescription = Common.Constants.Constants.ValidationResultTemplate.WorkbookTemplate.GeneralDescription,
				DetailDescription = StringExtensions.Sanitize(string.Format(Common.Constants.Constants.ValidationResultTemplate.WorkbookTemplate.DetailDescriptionTemplate,
															  string.Join(Common.Constants.Constants.Characters.Comma, importMetadata.Sheets.Select(x => x.SheetType)))),
				SeverityLevel = Common.Enumerations.Common.SeverityLevels.Error,
				ValidationCode = Common.Constants.Constants.ValidationResultTemplate.WorkbookTemplate.ValidationCode,
				ValidationCategory = Common.Constants.Constants.ValidationResultTemplate.WorkbookTemplate.ValidationCategory
			});

			return false;
		}
	}
}
