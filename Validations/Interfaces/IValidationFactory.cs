namespace Validations.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IValidationFactory
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="validatorType"></param>
        /// <returns></returns>
        IEnumerable<IValidator> GetValidatorsByCategory(Common.Enumerations.Validations.ValidationCategories validationCategory);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="validatorName"></param>
        /// <returns></returns>
        IValidator GetValidatorByName(string validatorName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        IEnumerable<IValidator> GetValidators(Func<IValidator, bool> filter);
    }
}
