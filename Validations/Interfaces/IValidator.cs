using DomainModels.Import;

namespace Validations.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IValidator
    {
        /// <summary>
        /// 
        /// </summary>
        String Name { get; }

        /// <summary>
        /// 
        /// </summary>
        Common.Enumerations.Validations.ValidationCategories ValidationCategory { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="isRequired"></param>
        /// <param name="parameters"></param>
        /// <param name="validationResults"></param>
        /// <returns></returns>
        bool TryValidate(dynamic data, Dictionary<string, dynamic> parameters, out List<ValidationResult> validationResults);
    }
}
