
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using PerfintHealthcareApp.Data;
using PerfintHealthcareApp.Services;

namespace PerfintHealthcareApp.ViewModels
{
    public class ComponentViewModel : INotifyPropertyChanged
    {
        private readonly ComponentRepository _repository = new();

        public ObservableCollection<PerfintHealthcareApp.Models.Component>
            Components
        { get; set; } = new();

        private int productId;
        private int componentId;
        private string componentName = "";
        private int quantity = 1;
        private decimal unitCost;
        private decimal totalCost;
        private decimal productTotalCost;
        private string message = "";
        private string quantityInput = "1";
        private string unitCostInput = "0";
        private PerfintHealthcareApp.Models.Component? selectedComponent; 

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

        public int ComponentId
        {
            get => componentId;
            set { componentId = value; OnPropertyChanged(); }
        }

        public string ComponentName
        {
            get => componentName;
            set { componentName = value; OnPropertyChanged(); }
        }

        // Internal numeric values used for calculations.
        public int Quantity
        {
            get => quantity;
            set
            {
                quantity = value;
                OnPropertyChanged();
                CalculateTotalCost();
            }
        }

        public decimal UnitCost
        {
            get => unitCost;
            set
            {
                unitCost = value;
                OnPropertyChanged();
                CalculateTotalCost();
            }
        }

        // Text properties used by the XAML input boxes.
        public string QuantityInput
        {
            get => quantityInput;
            set
            {
                quantityInput = value;
                OnPropertyChanged();
            }
        }

        public string UnitCostInput
        {
            get => unitCostInput;
            set
            {
                unitCostInput = value;
                OnPropertyChanged();
            }
        }

        public decimal TotalCost
        {
            get => totalCost;
            set { totalCost = value; OnPropertyChanged(); }
        }

        public decimal ProductTotalCost
        {
            get => productTotalCost;
            set { productTotalCost = value; OnPropertyChanged(); }
        }

        public string Message
        {
            get => message;
            set { message = value; OnPropertyChanged(); }
        }

        public PerfintHealthcareApp.Models.Component? SelectedComponent
        {
            get => selectedComponent;
            set { selectedComponent = value; OnPropertyChanged(); }
        }

        public ICommand LoadCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }

        public ComponentViewModel()
        {
            LoadCommand = new RelayCommand(_ => LoadComponents());
            AddCommand = new RelayCommand(_ => AddComponent());
            EditCommand = new RelayCommand(_ => EditComponent());
            UpdateCommand = new RelayCommand(_ => UpdateComponent());
            DeleteCommand = new RelayCommand(_ => DeleteComponent());
            ClearCommand = new RelayCommand(_ => ClearForm());
        }

        private void CalculateTotalCost()
        {
            TotalCost = Quantity * UnitCost;
        }

        public void LoadComponents()
        {
            if (ProductId <= 0)
            {
                Components.Clear();
                ProductTotalCost = 0;
                return;
            }

            try
            {
                var list = _repository.GetComponents(ProductId);

                Components.Clear();

                foreach (var component in list)
                    Components.Add(component);

                ProductTotalCost = Components.Sum(c => c.TotalCost);

                Message = GetFormattedText(
                    "ComponentsLoaded", Components.Count);
            }
            catch (Exception ex)
            {
                Message = GetText("LoadComponentsError");

                LoggerService.LogError(
                    "Failed to load components.", ex);

                NotificationService.Notify(Message);
            }
        }

        private bool ValidateComponent()
        {
            if (ProductId <= 0)
            {
                Message = GetText("SelectProductFirst");
                NotificationService.Notify(Message);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ComponentName))
            {
                Message = GetText("ComponentNameRequired");
                LoggerService.LogWarning(Message);
                NotificationService.Notify(Message);
                return false;
            }

            if (ComponentName.Trim().Length > 100)
            {
                Message = GetText("ComponentNameLength");
                NotificationService.Notify(Message);
                return false;
            }

            if (!int.TryParse(QuantityInput, out int parsedQuantity))
            {
                Message = GetText("InvalidQuantityFormat");
                LoggerService.LogWarning("Invalid quantity input.");
                NotificationService.Notify(Message);
                return false;
            }

            if (parsedQuantity <= 0)
            {
                Message = GetText("InvalidQuantity");
                LoggerService.LogWarning("Quantity must be greater than zero.");
                NotificationService.Notify(Message);
                return false;
            }

            if (!decimal.TryParse(
                UnitCostInput,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal parsedUnitCost))
            {
                Message = GetText("InvalidUnitCostFormat");
                LoggerService.LogWarning("Invalid unit cost input.");
                NotificationService.Notify(Message);
                return false;
            }

            if (parsedUnitCost < 0)
            {
                Message = GetText("InvalidUnitCost");
                LoggerService.LogWarning("Unit cost cannot be negative.");
                NotificationService.Notify(Message);
                return false;
            }

            if (parsedUnitCost > 9999999999999999m)
            {
                Message = GetText("InvalidUnitCostRange");
                NotificationService.Notify(Message);
                return false;
            }

            Quantity = parsedQuantity;
            UnitCost = parsedUnitCost;

            return true;
        }

        private void AddComponent()
        {
            if (!ValidateComponent())
                return;

            try
            {
                var component =
                    new PerfintHealthcareApp.Models.Component
                    {
                        ProductId = ProductId,
                        ComponentName = ComponentName.Trim(),
                        Quantity = Quantity,
                        UnitCost = UnitCost
                    };

                _repository.Add(component);

                LoggerService.LogInformation(
                    $"Component added: {ComponentName}, Product ID: {ProductId}");

                ClearForm();
                LoadComponents();

                Message = GetText("ComponentAdded");
                NotificationService.Notify(Message);
            }
            catch (Exception ex)
            {
                Message = GetText("ComponentAddedError");

                LoggerService.LogError(
                    "Unable to add component.", ex);

                NotificationService.Notify(Message);
            }
        }

        private void EditComponent()
        {
            if (SelectedComponent == null)
            {
                Message = GetText("SelectComponentEdit");
                NotificationService.Notify(Message);
                return;
            }

            ComponentId = SelectedComponent.ComponentId;
            ComponentName = SelectedComponent.ComponentName;
            Quantity = SelectedComponent.Quantity;
            UnitCost = SelectedComponent.UnitCost;

            QuantityInput = Quantity.ToString(
                CultureInfo.CurrentCulture);

            UnitCostInput = UnitCost.ToString(
                CultureInfo.CurrentCulture);

            Message = GetText("EditComponentInstruction");
        }

        private void UpdateComponent()
        {
            if (ComponentId <= 0)
            {
                Message = GetText("SelectComponentUpdate");
                NotificationService.Notify(Message);
                return;
            }

            if (!ValidateComponent())
                return;

            try
            {
                var updatedComponent =
                    new PerfintHealthcareApp.Models.Component
                    {
                        ComponentId = ComponentId,
                        ProductId = ProductId,
                        ComponentName = ComponentName.Trim(),
                        Quantity = Quantity,
                        UnitCost = UnitCost
                    };

                bool updated = _repository.Update(updatedComponent);

                if (!updated)
                {
                    Message = GetText("ComponentNotFound");
                    NotificationService.Notify(Message);
                    return;
                }

                LoggerService.LogInformation(
                    $"Component updated: ID {ComponentId}, Name: {ComponentName}");

                ClearForm();
                LoadComponents();

                Message = GetText("ComponentUpdated");
                NotificationService.Notify(Message);
            }
            catch (Exception ex)
            {
                Message = GetText("ComponentUpdatedError");

                LoggerService.LogError(
                    "Unable to update component.", ex);

                NotificationService.Notify(Message);
            }
        }

        // Delete component only after user confirmation.
        private void DeleteComponent()
        {
            if (SelectedComponent == null)
            {
                Message = GetText("SelectComponentDelete");
                NotificationService.Notify(Message);
                return;
            }

            int id = SelectedComponent.ComponentId;
            string name = SelectedComponent.ComponentName;

            MessageBoxResult result = MessageBox.Show(
                $"Are you sure you want to delete the component '{name}'?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question,
                MessageBoxResult.No);

            // Cancel deletion when the user selects No.
            if (result != MessageBoxResult.Yes)
            {
                Message = "Component deletion cancelled.";
                return;
            }

            try
            {
                bool deleted = _repository.Delete(id);

                if (!deleted)
                {
                    Message = GetText("ComponentNotFound");
                    NotificationService.Notify(Message);
                    return;
                }

                LoggerService.LogInformation(
                    $"Component deleted: ID {id}, Name: {name}");

                ClearForm();
                LoadComponents();

                Message = GetText("ComponentDeleted");
                NotificationService.Notify(Message);
            }
            catch (Exception ex)
            {
                Message = GetText("ComponentDeletedError");

                LoggerService.LogError(
                    "Unable to delete component.", ex);

                NotificationService.Notify(Message);
            }
        }

        private void ClearForm()
        {
            ComponentId = 0;
            ComponentName = "";
            Quantity = 1;
            UnitCost = 0;
            QuantityInput = "1";
            UnitCostInput = "0";
            SelectedComponent = null;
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
