
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using PerfintHealthcareApp.Services;
using PerfintHealthcareApp.ViewModels;

namespace PerfintHealthcareApp
{
    public partial class MainWindow : Window
    {
        private readonly ProductViewModel _viewModel;
        private readonly ComponentViewModel _componentViewModel;
        private readonly DispatcherTimer refreshTimer;

        public MainWindow()
        {
            InitializeComponent();

            _viewModel = new ProductViewModel();
            _componentViewModel = new ComponentViewModel();

            DataContext = _viewModel;
            ComponentGroup.DataContext = _componentViewModel;

            ProductsDataGrid.SelectionChanged +=
                ProductsDataGrid_SelectionChanged;

            LanguageComboBox.SelectionChanged +=
                LanguageComboBox_SelectionChanged;

            Loaded += MainWindow_Loaded;
            Closed += MainWindow_Closed;

            NotificationService.OperationCompleted +=
                OnOperationCompleted;

            refreshTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMinutes(2)
            };

            refreshTimer.Tick += RefreshTimer_Tick;
        }

        private void MainWindow_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                _viewModel.LoadProducts();
            }
            catch (Exception ex)
            {
                ShowRefreshError(ex);
            }
            finally
            {
                refreshTimer.Start();
            }
        }

        private void LanguageComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (LanguageComboBox.SelectedItem is ComboBoxItem item)
            {
                string language = item.Tag?.ToString() ?? "en";
                LanguageService.SetLanguage(language);
            }
        }

        private void ProductsDataGrid_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (_viewModel.SelectedProduct is null)
            {
                _componentViewModel.ProductId = 0;
                _componentViewModel.Components.Clear();
                _componentViewModel.ProductTotalCost = 0;
                _componentViewModel.Message =
                    GetText("SelectProduct", "Select a product.");

                return;
            }

            _componentViewModel.ProductId =
                _viewModel.SelectedProduct.ProductId;

            _componentViewModel.LoadComponents();
        }

        private void RefreshTimer_Tick(
            object? sender,
            EventArgs e)
        {
            try
            {
                int selectedProductId =
                    _viewModel.SelectedProduct?.ProductId ?? 0;

                _viewModel.LoadProducts();

                if (selectedProductId > 0)
                {
                    var selectedProduct = _viewModel.Products
                        .FirstOrDefault(p =>
                            p.ProductId == selectedProductId);

                    if (selectedProduct is not null)
                    {
                        _viewModel.SelectedProduct = selectedProduct;

                        _componentViewModel.ProductId =
                            selectedProductId;

                        _componentViewModel.LoadComponents();
                    }
                    else
                    {
                        _componentViewModel.ProductId = 0;
                        _componentViewModel.Components.Clear();
                        _componentViewModel.ProductTotalCost = 0;
                        _componentViewModel.SelectedComponent = null;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowRefreshError(ex);
            }
        }

        private void OnOperationCompleted(string message)
        {
            _viewModel.Message = message;
        }

        private void ShowRefreshError(Exception ex)
        {
            LoggerService.LogError(
                "Automatic database refresh failed.",
                ex);

            _viewModel.Message = GetText(
                "RefreshFailed",
                "Could not refresh data from the database.");
        }

        private string GetText(string key, string fallback)
        {
            return TryFindResource(key) as string ?? fallback;
        }

        private void MainWindow_Closed(
            object? sender,
            EventArgs e)
        {
            refreshTimer.Stop();

            refreshTimer.Tick -= RefreshTimer_Tick;

            NotificationService.OperationCompleted -=
                OnOperationCompleted;
        }
    }
}
