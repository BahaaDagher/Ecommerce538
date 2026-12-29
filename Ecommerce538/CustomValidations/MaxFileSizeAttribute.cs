using System.ComponentModel.DataAnnotations;

namespace Ecommerce538.CustomValidations
{
    public class MaxFileSizeAttribute : ValidationAttribute
    {
        private readonly int _maxFileSize;
        public MaxFileSizeAttribute(int mxSize)
        {
            _maxFileSize = mxSize; 
        }
        public override string FormatErrorMessage(string name)
        {
            return $"Can't Exceed {_maxFileSize} mb"; 
        }
        public override bool IsValid(object? value)
        {
            if(value is IFormFile file)
            {
                if (file.Length <= (_maxFileSize *1024 *1024 ))
                {
                    return true;
                }
            }
            return false; 
        }
    }
}
