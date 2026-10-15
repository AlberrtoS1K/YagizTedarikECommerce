using System;

namespace CafeSalvador.MVC.Models;

public class ProductListViewVmodel
{
    public ProductQueryViewModel Query { get; set; } = new ProductQueryViewModel();
    public List<ProductViewModel> Products { get; set; } = new List<ProductViewModel>();
    public List<CategoryViewModel> Categories { get; set; } = new List<CategoryViewModel>();
}
