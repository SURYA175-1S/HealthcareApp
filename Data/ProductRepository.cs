
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using PerfintHealthcareApp.Models;

namespace PerfintHealthcareApp.Data
{
    public class ProductRepository
    {
        // Get products using search and status filters.
        public List<Product> GetProducts(
            string searchText,
            string statusFilter)
        {
            using (var db = App.CreateDbContext())
            {
                var query = db.Products
                    .AsNoTracking()
                    .Include(p => p.Components)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    string search = searchText.Trim();

                    query = query.Where(p =>
                        p.ProductCode.Contains(search) ||
                        p.ProductName.Contains(search));
                }

                if (statusFilter == "Active")
                {
                    query = query.Where(p => p.IsActive);
                }
                else if (statusFilter == "Inactive")
                {
                    query = query.Where(p => !p.IsActive);
                }

                return query
                    .OrderBy(p => p.ProductId)
                    .ToList();
            }
        }

        // Get all products without search or status filters.
        // Used for dashboard summary counts.
        public List<Product> GetAllProducts()
        {
            using (var db = App.CreateDbContext())
            {
                return db.Products
                    .AsNoTracking()
                    .Include(p => p.Components)
                    .OrderBy(p => p.ProductId)
                    .ToList();
            }
        }

        // Check whether a product code already exists.
        public bool ProductCodeExists(
            string code,
            int excludeProductId = 0)
        {
            using (var db = App.CreateDbContext())
            {
                return db.Products.Any(p =>
                    p.ProductCode == code &&
                    p.ProductId != excludeProductId);
            }
        }

        // Add a new product.
        public void Add(Product product)
        {
            using (var db = App.CreateDbContext())
            {
                db.Products.Add(product);
                db.SaveChanges();
            }
        }

        // Update an existing product.
        public bool Update(Product updatedProduct)
        {
            using (var db = App.CreateDbContext())
            {
                var product = db.Products.Find(
                    updatedProduct.ProductId);

                if (product == null)
                    return false;

                product.ProductCode = updatedProduct.ProductCode;
                product.ProductName = updatedProduct.ProductName;
                product.Description = updatedProduct.Description;
                product.IsActive = updatedProduct.IsActive;

                db.SaveChanges();

                return true;
            }
        }

        // Delete a product.
        public bool Delete(int productId)
        {
            using (var db = App.CreateDbContext())
            {
                var product = db.Products.Find(productId);

                if (product == null)
                    return false;

                db.Products.Remove(product);
                db.SaveChanges();

                return true;
            }
        }
    }
}
