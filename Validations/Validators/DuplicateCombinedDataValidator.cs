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
    public class DuplicateCombinedDataValidator : IValidator
    {
        /// <summary>
		/// 
		/// </summary>
		public string Name => Common.Constants.Constants.Validators.DuplicateCombinedDataValidator.Name;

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
            int count = 0;

            validationResults = new List<ValidationResult>();

            List<string> combinedValuesList = new List<string>();

            List<LogSummary> logsummaries = new List<LogSummary>();

            foreach (var exceldata in parameters.Values)
            {
                if (data.Sheets[0].Name == "Risk Repository") {
                    foreach (var risk in exceldata)
                    {
                        string combinedValues = (risk.RiskCategory1 + "_" + risk.RiskCategoryLevel1_1 + "_" + risk.RiskCategoryLevel1_2 + "_" + risk.RiskModule + "_" + risk.RiskField + "_" + risk.Risk).Replace(" ", "").ToUpper();
                        if (combinedValuesList.Contains(combinedValues))
                        {
                            count++;
                            var logSummary = new LogSummary
                            {
                                SeverityLevel = SeverityLevels.Error,
                                Message = string.Format("{0} is duplicate of another Risk in Excel.", risk.RiskID),
                                Count = count
                            };

                            logsummaries.Add(logSummary);
                        }
                        else
                        {
                            combinedValuesList.Add(combinedValues);
                        }
                    }
                }
                else if (data.Sheets[0].Name == "DisruptiveFactor Repository") {
                    combinedValuesList = new List<string>();
                    foreach (var df in exceldata)
                    {
                        string combinedValues = (df.Macro_dimension + "_" + df.Megatrend + "_" + df.DeloitteTrendFramework + "_" + df.Disruptive_Factors).Replace(" ", "").ToUpper();
                        if (combinedValuesList.Contains(combinedValues))
                        {
                            count++;
                            var logSummary = new LogSummary
                            {
                                SeverityLevel = SeverityLevels.Error,
                                Message = string.Format("{0} is duplicate of another Disruptive Factor in Excel.", df.DFID),
                                Count = count
                            };

                            logsummaries.Add(logSummary);
                        }
                        else
                        {
                            combinedValuesList.Add(combinedValues);
                        }
                    }
                }
               
            }

            if (count > 0)
            {
                data.ValidationResults.Add(new ValidationResult
                {
                    GeneralDescription = StringExtensions.Sanitize(string.Format(Common.Constants.Constants.ValidationResultTemplate.DuplicateCombinedData.GeneralDescription,
                                                              string.Join(Common.Constants.Constants.Characters.Comma, logsummaries.Select(x => x.Message)))),
                    
                    DetailDescription = StringExtensions.Sanitize(string.Format(Common.Constants.Constants.ValidationResultTemplate.DuplicateCombinedData.DetailDescriptionTemplate,
                                                              string.Join(Common.Constants.Constants.Characters.Comma, logsummaries.Select(x => x.Message)))),
                    SeverityLevel = Common.Enumerations.Common.SeverityLevels.Error,
                    ValidationCode = Common.Constants.Constants.ValidationResultTemplate.DuplicateCombinedData.ValidationCode,
                    ValidationCategory = Common.Constants.Constants.ValidationResultTemplate.DuplicateCombinedData.ValidationCategory
                });

                return false;
            }

            return true;
        }
    }
}
