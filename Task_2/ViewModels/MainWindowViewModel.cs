using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Task_2.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] private string _productName = string.Empty;
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(TotalPrice))] private double _price;
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(TotalPrice))] private double _quantity;
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(TotalPrice), nameof(DiscountText))] private int _discountPercent;
    [ObservableProperty] private string _selectedCategory = "Technic";
    public double TotalPrice => Price * Quantity - ((Price * Quantity) * DiscountPercent / 100);
    public string DiscountText => $"Скидка: {DiscountPercent:0}%";
    public ObservableCollection<string> Categories { get; } = new ()
    {
        "Technic",
        "Food",
        "Material"
    };
    
    [RelayCommand]
    public void Reset()
    {
        ProductName = "";
        Price = 0;
        Quantity = 0;
        DiscountPercent = 0;
        SelectedCategory = "Technic";
    }
}