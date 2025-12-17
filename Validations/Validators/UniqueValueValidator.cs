using Common.Extensions;
using Validations.Interfaces;
using DomainModels.Import;

namespace Validations.Validators
{
    public class UniqueValueValidator : IValidator
	{
		/// <summary>
		/// 
		/// </summary>
		public string Name => Common.Constants.Constants.Validators.UniqueValueValidator.Name;

		/// <summary>
		/// 
		/// </summary>
		public Common.Enumerations.Validations.ValidationCategories ValidationCategory => Common.Enumerations.Validations.ValidationCategories.DuplicateValues;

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

			if (!(data is PropertyGroups) ||
				parameters == null ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.UniqueValueValidator.Parameters.GroupType) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.UniqueValueValidator.Parameters.PropertyName) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.UniqueValueValidator.Parameters.AllowMultipleNulls))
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

			var propertyGroups = (PropertyGroups)data;

			if (!propertyGroups.IsValid)
			{
				return false;
			}

			var groupType = (Common.Enumerations.Metadata.GroupTypes)parameters[Common.Constants.Constants.Validators.UniqueValueValidator.Parameters.GroupType];

			var propertyGroup = GetPropertyGroup(groupType, propertyGroups);

			var propertyName = parameters[Common.Constants.Constants.Validators.UniqueValueValidator.Parameters.PropertyName];

			var properties = propertyGroup.Properties.Select(x => new { x.ReferenceId, PropertyValue = (Property)x.Properties[propertyName] });

			var allowMultipleNulls = parameters[Common.Constants.Constants.Validators.UniqueValueValidator.Parameters.AllowMultipleNulls];

			properties = properties.Where(x => x.PropertyValue.IsMergedProperty ? 
											   (x.PropertyValue.MergedPropertyStartIndex == x.ReferenceId ? true : false) : true);

			var propertyValues = properties.Select(x => x.PropertyValue.Value);

			if (allowMultipleNulls)
			{
				propertyValues = propertyValues.Where(x => x != null);
			}

			if(propertyValues.GroupBy(x => x.ToString()).Any(x => x.Count() == 1))
			{
				return true;
			}

			data.ValidationResults.Add(new ValidationResult
			{
				GeneralDescription = Common.Constants.Constants.ValidationResultTemplate.UniqueValue.GeneralDescription,
				DetailDescription = StringExtensions.Sanitize(string.Format(Common.Constants.Constants.ValidationResultTemplate.UniqueValue.DetailDescriptionTemplate,
															  parameters[Common.Constants.Constants.Validators.UniqueValueValidator.Parameters.PropertyName])),
				SeverityLevel = Common.Enumerations.Common.SeverityLevels.Error,
				ValidationCode = Common.Constants.Constants.ValidationResultTemplate.UniqueValue.ValidationCode,
				ValidationCategory = Common.Constants.Constants.ValidationResultTemplate.UniqueValue.ValidationCategory
			});

			return false;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="groupType"></param>
		/// <param name="propertyGroups"></param>
		/// <returns></returns>
		private PropertyGroup GetPropertyGroup(Common.Enumerations.Metadata.GroupTypes groupType, PropertyGroups propertyGroups)
		{
			switch (groupType)
			{
				case Common.Enumerations.Metadata.GroupTypes.Metadata:
					return propertyGroups.MetadataGroup;

				case Common.Enumerations.Metadata.GroupTypes.SpecilizedProperty:
					return default;

				case Common.Enumerations.Metadata.GroupTypes.Standard:
					return propertyGroups.StandardGroup;

				default:
					return default;
			}
		}
	}
}
