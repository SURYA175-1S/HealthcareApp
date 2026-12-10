
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using PerfintHealthcareApp.Models;

namespace PerfintHealthcareApp.Data
{
    public class ComponentRepository
    {
        // Get all components belonging to a product
        public List<Component> GetComponents(int productId)
        {
            using (var db = App.CreateDbContext())
            {
                return db.Components
                    .AsNoTracking()
                    .Where(c => c.ProductId == productId)
                    .OrderBy(c => c.ComponentId)
                    .ToList();
            }
        }

        // Add a new component
        public void Add(Component component)
        {
            using (var db = App.CreateDbContext())
            {
                db.Components.Add(component);
                db.SaveChanges();
            }
        }

        // Update an existing component
        public bool Update(Component updatedComponent)
        {
            using (var db = App.CreateDbContext())
            {
                var component = db.Components.Find(
                    updatedComponent.ComponentId);

                if (component == null)
                    return false;

                component.ComponentName =
                    updatedComponent.ComponentName;

                component.Quantity = updatedComponent.Quantity;
                component.UnitCost = updatedComponent.UnitCost;

                db.SaveChanges();

                return true;
            }
        }

        // Delete a component
        public bool Delete(int componentId)
        {
            using (var db = App.CreateDbContext())
            {
                var component = db.Components.Find(componentId);

                if (component == null)
                    return false;

                db.Components.Remove(component);
                db.SaveChanges();

                return true;
            }
        }
    }
}
