using Common.Extensions;
using Validations.Interfaces;
using DomainModels.Import;
using System.Text;
using MetadataStore.Model;

namespace Validations.Validators
{
    public class DuplicateDataValidator : IValidator
	{
		/// <summary>
		/// 
		/// </summary>
		public string Name => Common.Constants.Constants.Validators.DuplicateDataValidator.Name;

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
				!parameters.ContainsKey(Common.Constants.Constants.Validators.DuplicateDataValidator.Parameters.GroupType) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.DuplicateDataValidator.Parameters.SheetName) ||
				!parameters.ContainsKey(Common.Constants.Constants.Validators.DuplicateDataValidator.Parameters.GroupsMetadata))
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

			if(!propertyGroups.IsValid)
			{
				return false;
			}

			(List<string> KeyProperties, Dictionary<dynamic, IEnumerable<dynamic>> DuplicateReferences) result = FindDuplicateValues(propertyGroups,
																																	(Common.Enumerations.Metadata.GroupTypes)parameters[Common.Constants.Constants.Validators.GroupCountValidator.Parameters.GroupType],
																																	parameters[Common.Constants.Constants.Validators.DuplicateDataValidator.Parameters.GroupsMetadata]);

			if(result == default)
			{
				return false;
			}

			if (!result.DuplicateReferences.Any())
			{
				return true;
			}

			var duplicateReferences = string.Join(Common.Constants.Constants.Characters.SemiColon, result.DuplicateReferences.Select(x => string.Join(Common.Constants.Constants.Characters.Comma, x.Value)));

			data.ValidationResults.Add(new ValidationResult
			{
				GeneralDescription = Common.Constants.Constants.ValidationResultTemplate.DuplicateData.GeneralDescription,
				DetailDescription = StringExtensions.Sanitize(string.Format(Common.Constants.Constants.ValidationResultTemplate.DuplicateData.DetailDescriptionTemplate,
															  string.Join(Common.Constants.Constants.Characters.Comma, result.KeyProperties),
															  duplicateReferences)),
				SeverityLevel = Common.Enumerations.Common.SeverityLevels.Error,
				ValidationCode = Common.Constants.Constants.ValidationResultTemplate.DuplicateData.ValidationCode,
				ValidationCategory = Common.Constants.Constants.ValidationResultTemplate.DuplicateData.ValidationCategory
			});

			return false;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="propertyGroups"></param>
		/// <param name="groupType"></param>
		/// <param name="propertyGroupsMetadata"></param>
		/// <returns></returns>
		private (List<string> KeyProperties, Dictionary<dynamic, IEnumerable<dynamic>> DuplicateReferences) FindDuplicateValues(PropertyGroups propertyGroups, Common.Enumerations.Metadata.GroupTypes groupType, PropertyGroupsMetadata propertyGroupsMetadata)
		{
			switch (groupType)
			{
				case Common.Enumerations.Metadata.GroupTypes.Metadata:
					return FindDuplicateValues(propertyGroups.MetadataGroup, propertyGroupsMetadata.MetadataGroup);

				case Common.Enumerations.Metadata.GroupTypes.Standard:
					return FindDuplicateValues(propertyGroups.StandardGroup, propertyGroupsMetadata.StandardGroup);

				default:
					return default;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="propertyGroups"></param>
		/// <param name="groupType"></param>
		/// <param name="propertyGroupsMetadata"></param>
		/// <returns></returns>
		private (List<string> KeyProperties, Dictionary<dynamic, IEnumerable<dynamic>> DuplicateReferences) FindDuplicateValues(PropertyGroup propertyGroup, PropertyGroupMetadata propertyGroupMetadata)
		{
			var keyProperties = propertyGroupMetadata.KeyProperties.ToList();

			var rowStringWithReferrence = propertyGroup.Properties.Select(propertyBag => new
			{
				ReferenceId = propertyBag.ReferenceId,
				UniqueKey = GetUniqueKey(propertyBag.Properties, propertyBag.ReferenceId, keyProperties, propertyGroup.Properties)
			});

			var duplicateRows = rowStringWithReferrence.GroupBy(x => x.UniqueKey).Where(x => x.Count() > 1);

			return (keyProperties, duplicateRows.ToDictionary(x => x.Key, x => x.Select(dupicateRow => dupicateRow.ReferenceId + 1)));
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="properties"></param>
		/// <param name="referenceId"></param>
		/// <param name="keyProperties"></param>
		/// <param name="propertyBags"></param>
		/// <returns></returns>
		private string GetUniqueKey(Dictionary<string, Property> properties, dynamic referenceId, List<string> keyProperties, List<PropertyBag> propertyBags)
		{
			StringBuilder stringBuilder = new StringBuilder();

			foreach (var keyProperty in keyProperties)
			{
				Property property = properties[keyProperty];
				Property mergedproperty = null;

				if (property.IsMergedProperty && property.MergedPropertyStartIndex != referenceId)
				{
					mergedproperty = propertyBags.First(x => x.ReferenceId == property.MergedPropertyStartIndex).Properties[keyProperty];
				}

				stringBuilder.Append(Convert.ToString((mergedproperty ?? property).Value));
				stringBuilder.Append(Common.Constants.Constants.Characters.Hiphen);
			}


			return stringBuilder.ToString().ToLower();
		}
	}
}
