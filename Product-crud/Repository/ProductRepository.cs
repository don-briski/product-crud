using System;
using Microsoft.EntityFrameworkCore;
using Product_crud.Data;
using Product_crud.Interface;
using Product_crud.Models;

namespace Product_crud.Repository;

public class ProductRepository : IProductRepository
{

    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductModel>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task<bool> ProductExistsAsync(int id)
    {
        return await _context.Products.AnyAsync(p => p.Id == id);
    }

    public async Task<ProductModel?> GetByIdAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        return product;
    }

    public async Task<ProductModel> CreateAsync(ProductModel product)
    {
        product.createdAt = DateTime.Now;
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

        public async Task<ProductModel?> UpdateAsync(int id, ProductModel product)
    {
            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null)
                return null;

            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;

            await _context.SaveChangesAsync();
            return existingProduct;
    }


    public async Task<bool> DeleteAsync(int id)
    {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
    }

}
