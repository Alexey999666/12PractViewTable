using System.Collections.ObjectModel;
using System.Text.Json;
namespace _12PractViewTable;

public partial class MainPage : ContentPage
{
 
    private ObservableCollection<Package> packages;
    private string dataFilePath;

    public MainPage()
    {
        InitializeComponent();

       
        dataFilePath = Path.Combine(FileSystem.AppDataDirectory, "packages.json");

        
        LoadData();

       
        UpdateStatistics();
    }

    private void LoadData()
    {
        if (File.Exists(dataFilePath))
        {
            try
            {
                string json = File.ReadAllText(dataFilePath);
                packages = JsonSerializer.Deserialize<ObservableCollection<Package>>(json)
                          ?? new ObservableCollection<Package>();
            }
            catch
            {
                packages = new ObservableCollection<Package>();
            }
        }
        else
        {
            packages = new ObservableCollection<Package>();
        }

        packagesListView.ItemsSource = packages;
    }

    private void SaveData()
    {
        string json = JsonSerializer.Serialize(packages);
        File.WriteAllText(dataFilePath, json);
    }

    private async void OnAddPackageClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddAndEditPage(null, this));
    }

    private async void OnPackageSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is Package selectedPackage)
        {
            await Navigation.PushAsync(new ViewPage(selectedPackage, this));
            packagesListView.SelectedItem = null; 
        }
    }

    public void RefreshData()
    {
        SaveData();
        UpdateStatistics();
    }

    private void UpdateStatistics()
    {
        if (packages == null || packages.Count == 0)
        {
            statLabel.Text = "Нет отправлений";
            return;
        }

        int totalPackages = packages.Count;
        decimal totalValue = packages.Sum(p => p.Value);

       
        var cities = packages.GroupBy(p => p.City)
                            .Select(g => $"{g.Key}: {g.Count()}")
                            .ToArray();

        statLabel.Text = $"Всего: {totalPackages} отправлений\n" +
                        $"Общая ценность: {totalValue:C}\n" +
                        $"По городам: {string.Join(", ", cities)}";
    }

    

    public void AddPackage(Package package)
    {
        packages.Add(package);
        RefreshData();
    }

    public void UpdatePackage(Package updatedPackage)
    {
        var existingPackage = packages.FirstOrDefault(p => p.Id == updatedPackage.Id);
        if (existingPackage != null)
        {
            int index = packages.IndexOf(existingPackage);
            packages[index] = updatedPackage;
            RefreshData();
        }
    }

    public void DeletePackage(Package package)
    {
        packages.Remove(package);
        RefreshData();
    }
}