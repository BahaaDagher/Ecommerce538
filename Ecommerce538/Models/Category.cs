using Ecommerce538.CustomValidations;
using System.ComponentModel.DataAnnotations;

namespace Ecommerce538.Models
{
    public class Category
    {
        public int Id { get; set; }
        //[Required]
        //[MinLength(3)]
        //[MaxLength(30)]
        [MinMaxCustom(4,40)]
        public string Name  { get; set; } 
        public string? Description   { get; set; } 
        public bool Status   { get; set; } 
    }
}
