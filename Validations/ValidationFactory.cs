using Validations.Interfaces;

namespace Validations
{
    /// <summary>
    /// Factory for getting validators by name and type
    /// </summary>
    public class ValidationFactory : IValidationFactory
    {
        private readonly IEnumerable<IValidator> _validators;

        /// <summary>
        /// Constructs the factory
        /// </summary>
        /// <param name="validators">List of validators in the application</param>
        public ValidationFactory(IEnumerable<IValidator> validators)
        {
            _validators = validators;
        }

        /// <summary>
        /// Gets all the validators for the given category
        /// </summary>
        /// <param name="validationCategory">validation category</param>
        /// <returns>List of validators</returns>
        public IEnumerable<IValidator> GetValidatorsByCategory(Common.Enumerations.Validations.ValidationCategories validationCategory)
        {
            return GetValidators(x => x.ValidationCategory == validationCategory);
        }

        /// <summary>
        /// Lookup for a validator by name
        /// </summary>
        /// <param name="validatorName">Name of the validator</param>
        /// <returns cref="IValidator">Validator</returns>
        public IValidator GetValidatorByName(string validatorName)
        {
            return GetValidators(x => x.Name == validatorName).FirstOrDefault();
        }

        /// <summary>
        /// Gets all validators fullfilling the provided query
        /// </summary>
        /// <param name="filter" cref="Func{T, TResult}">Query func for getting the validators</param>
        /// <returns>List of validators</returns>
        public IEnumerable<IValidator> GetValidators(Func<IValidator, bool> filter)
        {
            if (null == filter)
            {
                return _validators;
            }
            return _validators.Where(filter);
        }
    }
}
