
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using PerfintHealthcareApp.Data;
using PerfintHealthcareApp.Models;
using PerfintHealthcareApp.Services;

namespace PerfintHealthcareApp.ViewModels
{
    public class ProductViewModel : INotifyPropertyChanged
    {
        private readonly ProductRepository _repository = new();

        public ObservableCollection<Product> Products { get; set; } = new();

        private int productId;
        private string productCode = "";
        private string productName = "";
        private string? description;
        private bool isActive = true;
        private Product? selectedProduct;
        private bool isEditing;
        private string message = "";
        private string searchText = "";
        private string statusFilter = "All";

        

        private int totalProductCount;
        private int activeProductCount;
        private int inactiveProductCount;
        private DateTime? lastUpdated;

        private string GetText(string key)
        {
            return Application.Current.TryFindResource(key)?.ToString()
                   ?? key;
        }

        private string GetFormattedText(string key, params object[] values)
        {
            return string.Format(GetText(key), values);
        }

        public int ProductId
        {
            get => productId;
            set { productId = value; OnPropertyChanged(); }
        }

        public string ProductCode
        {
            get => productCode;
            set { productCode = value; OnPropertyChanged(); }
        }

        public string ProductName
        {
            get => productName;
            set { productName = value; OnPropertyChanged(); }
        }

        public string? Description
        {
            get => description;
            set { description = value; OnPropertyChanged(); }
        }

        public bool IsActive
        {
            get => isActive;
            set { isActive = value; OnPropertyChanged(); }
        }

        public Product? SelectedProduct
        {
            get => selectedProduct;
            set { selectedProduct = value; OnPropertyChanged(); }
        }

        public bool IsEditing
        {
            get => isEditing;
            set { isEditing = value; OnPropertyChanged(); }
        }

        public string Message
        {
            get => message;
            set { message = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => searchText;
            set
            {
                searchText = value;
                OnPropertyChanged();
                LoadProducts(false);
            }
        }

        public string StatusFilter
        {
            get => statusFilter;
            set
            {
                statusFilter = value;
                OnPropertyChanged();
                LoadProducts(false);
            }
        }

        // Dashboard properties
        public int TotalProductCount
        {
            get => totalProductCount;
            set { totalProductCount = value; OnPropertyChanged(); }
        }

        public int ActiveProductCount
        {
            get => activeProductCount;
            set { activeProductCount = value; OnPropertyChanged(); }
        }

        public int InactiveProductCount
        {
            get => inactiveProductCount;
            set { inactiveProductCount = value; OnPropertyChanged(); }
        }

        public DateTime CurrentDate => DateTime.Now;

        public DateTime? LastUpdated
        {
            get => lastUpdated;
            set { lastUpdated = value; OnPropertyChanged(); }
        }

        public ICommand LoadCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }

        public ProductViewModel()
        {
            LoadCommand = new RelayCommand(_ => LoadProducts());
            AddCommand = new RelayCommand(_ => AddProduct());
            EditCommand = new RelayCommand(_ => EditProduct());
            UpdateCommand = new RelayCommand(_ => UpdateProduct());
            DeleteCommand = new RelayCommand(_ => DeleteProduct());
            ClearCommand = new RelayCommand(_ => ClearForm());

            LoadProducts(false);
        }

        public void LoadProducts(bool showMessage = true)
        {
            try
            {
                // Get all products for accurate dashboard counts.
                var allProducts = _repository.GetAllProducts();

                TotalProductCount = allProducts.Count;
                ActiveProductCount = allProducts.Count(p => p.IsActive);
                InactiveProductCount = allProducts.Count(p => !p.IsActive);

                // Get filtered products for the main grid.
                var productList = _repository.GetProducts(
                    SearchText,
                    StatusFilter);

                Products.Clear();

                foreach (var product in productList)
                    Products.Add(product);

                LastUpdated = DateTime.Now;

                if (showMessage)
                {
                    Message = GetFormattedText(
                        "ProductsLoaded", Products.Count);
                }
            }
            catch (Exception ex)
            {
                Message = GetText("LoadProductsError");

                LoggerService.LogError(
                    "Failed to load products.", ex);

                NotificationService.Notify(Message);
            }
        }

        private bool ValidateProduct()
        {
            if (string.IsNullOrWhiteSpace(ProductCode))
            {
                Message = GetText("ProductCodeRequired");
                LoggerService.LogWarning(Message);
                NotificationService.Notify(Message);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ProductName))
            {
                Message = GetText("ProductNameRequired");
                LoggerService.LogWarning(Message);
                NotificationService.Notify(Message);
                return false;
            }

            if (ProductCode.Trim().Length > 50)
            {
                Message = GetText("ProductCodeLength");
                NotificationService.Notify(Message);
                return false;
            }

            if (ProductName.Trim().Length > 100)
            {
                Message = GetText("ProductNameLength");
                NotificationService.Notify(Message);
                return false;
            }

            if (Description != null && Description.Length > 250)
            {
                Message = GetText("DescriptionLength");
                NotificationService.Notify(Message);
                return false;
            }

            return true;
        }

        private void AddProduct()
        {
            if (!ValidateProduct())
                return;

            try
            {
                string code = ProductCode.Trim();

                if (_repository.ProductCodeExists(code))
                {
                    Message = GetText("DuplicateProductCode");

                    LoggerService.LogWarning(
                        "Duplicate product code: " + code);

                    NotificationService.Notify(Message);
                    return;
                }

                var product = new Product
                {
                    ProductCode = code,
                    ProductName = ProductName.Trim(),
                    Description = Description?.Trim(),
                    IsActive = IsActive,
                    CreatedAt = DateTime.Now
                };

                _repository.Add(product);

                LoggerService.LogInformation(
                    $"Product added: {code}");

                LoadProducts(false);

                Message = GetText("ProductAdded");
                NotificationService.Notify(Message);

                ClearForm();
            }
            catch (Exception ex)
            {
                Message = GetText("ProductAddedError");

                LoggerService.LogError(
                    "Unable to add product.", ex);

                NotificationService.Notify(Message);
            }
        }

        private void EditProduct()
        {
            if (SelectedProduct == null)
            {
                Message = GetText("SelectProductEdit");
                NotificationService.Notify(Message);
                return;
            }

            ProductId = SelectedProduct.ProductId;
            ProductCode = SelectedProduct.ProductCode;
            ProductName = SelectedProduct.ProductName;
            Description = SelectedProduct.Description;
            IsActive = SelectedProduct.IsActive;

            IsEditing = true;
            Message = GetText("EditProductInstruction");
        }

        private void UpdateProduct()
        {
            if (ProductId <= 0)
            {
                Message = GetText("SelectProductUpdate");
                NotificationService.Notify(Message);
                return;
            }

            if (!ValidateProduct())
                return;

            try
            {
                string code = ProductCode.Trim();

                if (_repository.ProductCodeExists(code, ProductId))
                {
                    Message = GetText("DuplicateUpdateCode");

                    LoggerService.LogWarning(
                        "Duplicate product code during update: " + code);

                    NotificationService.Notify(Message);
                    return;
                }

                var updatedProduct = new Product
                {
                    ProductId = ProductId,
                    ProductCode = code,
                    ProductName = ProductName.Trim(),
                    Description = Description?.Trim(),
                    IsActive = IsActive
                };

                bool updated = _repository.Update(updatedProduct);

                if (!updated)
                {
                    Message = GetText("ProductNotFound");
                    NotificationService.Notify(Message);
                    return;
                }

                LoggerService.LogInformation(
                    $"Product updated: ID {ProductId}");

                IsEditing = false;

                LoadProducts(false);

                Message = GetText("ProductUpdated");
                NotificationService.Notify(Message);

                ClearForm();
            }
            catch (Exception ex)
            {
                Message = GetText("ProductUpdatedError");

                LoggerService.LogError(
                    "Unable to update product.", ex);

                NotificationService.Notify(Message);
            }
        }

        private void DeleteProduct()
        {
            if (SelectedProduct == null)
            {
                Message = GetText("SelectProductDelete");
                NotificationService.Notify(Message);
                return;
            }

            int id = SelectedProduct.ProductId;
            string code = SelectedProduct.ProductCode;

            var result = MessageBox.Show(
                GetFormattedText("ConfirmDeleteProduct", code),
                GetText("ConfirmDeleteTitle"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                bool deleted = _repository.Delete(id);

                if (!deleted)
                {
                    Message = GetText("ProductNotFound");
                    NotificationService.Notify(Message);
                    return;
                }

                LoggerService.LogInformation(
                    $"Product deleted: ID {id}, Code {code}");

                LoadProducts(false);

                Message = GetText("ProductDeleted");
                NotificationService.Notify(Message);

                ClearForm();
            }
            catch (DbUpdateException ex)
            {
                Message = GetText("DeleteProductWithComponents");

                LoggerService.LogWarning(
                    "Product deletion blocked because components exist.");

                LoggerService.LogError(
                    "Database error while deleting product.", ex);

                NotificationService.Notify(Message);
            }
            catch (Exception ex)
            {
                Message = GetText("DeleteProductError");

                LoggerService.LogError(
                    "An error occurred while deleting the product.", ex);

                NotificationService.Notify(Message);
            }
        }

        private void ClearForm()
        {
            ProductId = 0;
            ProductCode = "";
            ProductName = "";
            Description = "";
            IsActive = true;
            IsEditing = false;
            SelectedProduct = null;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
