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

    // public async Task<IEnumerable<ProductModel>> GetAllAsync()
    // {
    //     return await _context.Products.ToListAsync();
    // }

    public async Task<PageResult<ProductModel>> GetAllAsync(ProductFilterParams filterParams)
    {
        var query = _context.Products.AsQueryable();

        //applying filtering
        if (!string.IsNullOrWhiteSpace(filterParams.SearchTerm))
        {
            var SearchTerm = filterParams.SearchTerm.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(SearchTerm) ||
             (p.Description != null && p.Description.ToLower().Contains(SearchTerm)));
        }

        if (filterParams.MinPrice.HasValue)
        {
            query = query.Where(p => p.Price >= filterParams.MinPrice.Value);
        }

        if (filterParams.MaxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= filterParams.MaxPrice.Value);
        }

        if (filterParams.MinStock.HasValue)
        {
            query = query.Where(p => p.Stock >= filterParams.MinStock);
        }

        if (filterParams.MaxStock.HasValue)
        {
            query = query.Where(p => p.Stock <= filterParams.MaxStock);
        }

        query = filterParams.SortOrder.ToLower() switch
        {
            "name" => filterParams.SortOrder.ToLower() == "asc"
            ? query.OrderBy(p => p.Name) : query.OrderByDescending(p => p.Name),

            "price" => filterParams.SortOrder.ToLower() == "asc"
            ? query.OrderBy(p => p.Price) : query.OrderByDescending(p => p.Price),

            "stock" => filterParams.SortOrder.ToLower() == "asc"
            ? query.OrderBy(p => p.Stock) : query.OrderByDescending(p => p.Stock),

            _ => filterParams.SortOrder.ToLower() == "asc"
            ? query.OrderBy(p => p.createdAt) : query.OrderByDescending(p => p.createdAt),
        };

        var totalRecords = query.Count();

        var data = await query
            .Skip((filterParams.PageNumebr - 1) * filterParams.PageSize)
            .Take(filterParams.PageSize)
            .ToListAsync();

        return new PageResult<ProductModel>
        {
            Data = data,
            PageNumebr = filterParams.PageNumebr,
            PageSize = filterParams.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)filterParams.PageSize)
        };
        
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
