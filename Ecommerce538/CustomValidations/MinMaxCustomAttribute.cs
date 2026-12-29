using System.ComponentModel.DataAnnotations;

namespace Ecommerce538.CustomValidations
{
    public class MinMaxCustomAttribute : ValidationAttribute
    {
        private readonly int _minLength ;
        private readonly int _maxLength ;
        public MinMaxCustomAttribute(int minLength  , int maxLength)
        {
            _minLength = minLength; 
            _maxLength = maxLength; 
        }
        public override string FormatErrorMessage(string name)
        {
            return $"the Length of {name} must be between [{_minLength} , {_maxLength}]"; 
        }
        public override bool IsValid(object? value)
        {
            if(value is string name)
            {
                if(name.Length>= _minLength && name.Length <= _maxLength)
                {
                    return true; 
                }
            }
            return false; 
        }
    }
}
