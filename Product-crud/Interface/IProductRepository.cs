using System;
using Product_crud.Models;

namespace Product_crud.Interface;

public interface IProductRepository
{
   //  Task<IEnumerable<ProductModel>> GetAllAsync();

          Task<PageResult<ProductModel>> GetAllAsync(ProductFilterParams filterParams);

        Task<ProductModel?> GetByIdAsync(int id);
        Task<ProductModel> CreateAsync(ProductModel product);
        Task<ProductModel?> UpdateAsync(int id, ProductModel product);
        Task<bool> DeleteAsync(int id);
        Task<bool> ProductExistsAsync(int id);

}
