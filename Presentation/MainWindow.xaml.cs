using System.IO;
using System.Windows;
using Business;
using Data;

namespace Presentation;

public partial class MainWindow : Window
{
    private readonly InventoryService _inventory;

    public MainWindow()
    {
        InitializeComponent();
        var dataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VektoInventory");
        _inventory = new InventoryService(new FileInventoryRepository(dataFolder));
        ChangeTypeCombo.ItemsSource = new[] { "Modtagelse", "Forbrug" };
        ChangeTypeCombo.SelectedIndex = 0;
        ChangeDatePicker.SelectedDate = DateTime.Today;
        RefreshViews();
    }

    private void CreatePart_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!int.TryParse(InitialStockBox.Text, out var stock) || !int.TryParse(MinimumStockBox.Text, out var minimum))
                throw new InvalidOperationException("Lager og minimumslager skal være hele tal.");
            _inventory.CreatePart(new SparePart
            {
                PartNumber = PartNumberBox.Text, Name = PartNameBox.Text, Stock = stock,
                MinimumStock = minimum, PrimarySupplier = SupplierBox.Text
            });
            PartNumberBox.Clear(); PartNameBox.Clear(); InitialStockBox.Text = "0";
            MinimumStockBox.Text = "0"; SupplierBox.Clear();
            StatusText.Text = "Reservedelen blev oprettet.";
            RefreshViews();
        }
        catch (Exception ex) { StatusText.Text = ex.Message; }
    }

    private void RegisterChange_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (PartCombo.SelectedValue is not string partNumber)
                throw new InvalidOperationException("Vælg en reservedel.");
            if (!int.TryParse(QuantityBox.Text, out var quantity))
                throw new InvalidOperationException("Antallet skal være et helt tal.");
            if (ChangeDatePicker.SelectedDate is not DateTime date)
                throw new InvalidOperationException("Vælg en dato.");
            _inventory.RegisterChange(partNumber, quantity, ChangeTypeCombo.SelectedItem?.ToString() == "Modtagelse", date, EmployeeBox.Text);
            QuantityBox.Clear(); EmployeeBox.Clear();
            StatusText.Text = "Lagerændringen blev gemt.";
            RefreshViews();
        }
        catch (Exception ex) { StatusText.Text = ex.Message; }
    }

    private void RefreshViews()
    {
        var parts = _inventory.GetParts();
        PartsGrid.ItemsSource = parts;
        ChangesGrid.ItemsSource = _inventory.GetChanges();
        LowStockGrid.ItemsSource = _inventory.GetLowStockParts();
        PartCombo.ItemsSource = parts;
    }
}
