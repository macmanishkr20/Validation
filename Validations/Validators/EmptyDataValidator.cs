using Common.Extensions;
using DomainModels.Import;
using DomainModels.ImportSummary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Validations.Interfaces;
using static Common.Enumerations.Common;

namespace Validations.Validators
{
    public class EmptyDataValidator : IValidator
    {
        public string Name => Common.Constants.Constants.Validators.EmptyDataValidator.Name;

        public Common.Enumerations.Validations.ValidationCategories ValidationCategory => Common.Enumerations.Validations.ValidationCategories.EmptyTemplate;

        public bool TryValidate(dynamic data, Dictionary<string, dynamic> parameters, out List<ValidationResult> validationResults)
        {
            int count = 0;

            validationResults = new List<ValidationResult>();

            List<string> combinedValuesList = new List<string>();

            List<LogSummary> logsummaries = new List<LogSummary>();

            if (parameters.Values.FirstOrDefault().Count == 0) {
                var logSummary = new LogSummary
                {
                    SeverityLevel = SeverityLevels.Error,
                    Message = string.Format("No data found in the Excel file that was uploaded"),
                    Count = ++count
                };

                logsummaries.Add(logSummary);
            }
           

            if (count > 0)
            {
                data.ValidationResults.Add(new ValidationResult
                {
                    GeneralDescription = StringExtensions.Sanitize(string.Format(Common.Constants.Constants.ValidationResultTemplate.EmptyData.GeneralDescription,
                                                              string.Join(Common.Constants.Constants.Characters.Comma, logsummaries.Select(x => x.Message)))),

                    DetailDescription = StringExtensions.Sanitize(string.Format(Common.Constants.Constants.ValidationResultTemplate.EmptyData.DetailDescriptionTemplate,
                                                              string.Join(Common.Constants.Constants.Characters.Comma, logsummaries.Select(x => x.Message)))),
                    SeverityLevel = Common.Enumerations.Common.SeverityLevels.Error,
                    ValidationCode = Common.Constants.Constants.ValidationResultTemplate.EmptyData.ValidationCode,
                    ValidationCategory = Common.Constants.Constants.ValidationResultTemplate.EmptyData.ValidationCategory
                });

                return false;
            }

            return true;
        }
    }
}
