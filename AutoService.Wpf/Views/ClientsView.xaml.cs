using System.Windows;
using System.Windows.Controls;
using AutoService.BLL;

namespace AutoService.Wpf.Views;

// Одна строка таблицы клиентов
public record ClientRow(int Id, string FullName, string Phone, string Registered, string Cars);

public partial class ClientsView : UserControl
{
    private readonly AppServices _app = App.Services;

    public ClientsView()
    {
        InitializeComponent();
        BrandBox.ItemsSource = CarCatalog.GetBrands();
        RefreshData();
    }

    private string SelectedBrand => BrandBox.SelectedItem as string ?? "";
    private string SelectedModel => ModelBox.SelectedItem as string ?? "";

    // Список моделей зависит от выбранной марки
    private void BrandBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (BrandBox.SelectedItem is string brand)
        {
            ModelBox.ItemsSource = CarCatalog.GetModels(brand);
            ModelBox.SelectedIndex = -1;     // прежняя модель от другой марки не должна остаться
            ModelBox.IsEnabled = true;
        }
        else
        {
            ModelBox.ItemsSource = null;
            ModelBox.IsEnabled = false;
        }
    }

     public void RefreshData()
    {
        ClientsGrid.ItemsSource = _app.Clients.GetAll()
            .Select(c => new ClientRow(
                c.Id, c.FullName, c.Phone,
                c.RegisteredAt == default ? "—" : c.RegisteredAt.ToString("dd.MM.yyyy HH:mm"),
                string.Join(", ", _app.Clients.GetCars(c.Id))))
            .ToList();
    }
    

    private void ClearCarFields()
    {
        BrandBox.SelectedIndex = -1;   // это же снова отключит список моделей
        PlateBox.Clear();
    }

    private void AddClient_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _app.Clients.AddWithCar(NameBox.Text, PhoneBox.Text, SelectedBrand, SelectedModel, PlateBox.Text);
            NameBox.Clear();
            PhoneBox.Clear();
            ClearCarFields();
            RefreshData();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Ошибка ввода");
        }
    }

    private void AddCar_Click(object sender, RoutedEventArgs e)
    {
        if (ClientsGrid.SelectedItem is not ClientRow row)
        {
            MessageBox.Show("Выберите клиента в таблице.");
            return;
        }

        try
        {
            _app.Clients.AddCar(row.Id, SelectedBrand, SelectedModel, PlateBox.Text);
            ClearCarFields();
            RefreshData();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Ошибка ввода");
        }
    }
}