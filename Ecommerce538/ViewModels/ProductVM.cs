using Ecommerce538.Models;

namespace Ecommerce538.ViewModels
{
    public class ProductVM
    {
        public Product? Product {  get; set; }
        public IEnumerable<Category>? Categories { get; set; }
        public IEnumerable<Brand>? Brands { get; set; }
        public IEnumerable<ProductColor>? ProductColors { get; set; }
        public IEnumerable<ProductSubImage>? ProductSubImages { get; set; }
    }
}
