namespace _12PractViewTable;

public partial class AddAndEditPage : ContentPage
{
    private Package currentPackage;
    private MainPage mainPage;
    private bool isNewPackage;

    public AddAndEditPage(Package package, MainPage mainPage)
    {
        InitializeComponent();
        this.mainPage = mainPage;

        if (package == null)
        {
           
            currentPackage = new Package
            {
                Id = GenerateNewId(),
                SendDate = DateTime.Now
            };
            isNewPackage = true;
            this.Title = "Новое отправление";
        }
        else
        {
           
            currentPackage = package;
            isNewPackage = false;
            this.Title = "Редактирование";
            LoadPackageData();
        }
    }

    private int GenerateNewId()
    {
        return (int)(DateTime.Now.Ticks % int.MaxValue);
    }

    private void LoadPackageData()
    {
        cityEntry.Text = currentPackage.City;
        streetEntry.Text = currentPackage.Street;
        houseEntry.Text = currentPackage.House;
        apartmentEntry.Text = currentPackage.Apartment;
        recipientEntry.Text = currentPackage.Recipient;
        valueEntry.Text = currentPackage.Value.ToString();
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(cityEntry.Text) ||
            string.IsNullOrWhiteSpace(streetEntry.Text) ||
            string.IsNullOrWhiteSpace(houseEntry.Text) ||
            string.IsNullOrWhiteSpace(recipientEntry.Text) ||
            string.IsNullOrWhiteSpace(valueEntry.Text))
        {
            DisplayAlert("Ошибка", "Заполните все обязательные поля", "OK");
            return false;
        }

        if (!decimal.TryParse(valueEntry.Text, out decimal value) || value <= 0)
        {
            DisplayAlert("Ошибка", "Введите корректную ценность", "OK");
            return false;
        }

        return true;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (!ValidateInput())
            return;

      
        currentPackage.City = cityEntry.Text;
        currentPackage.Street = streetEntry.Text;
        currentPackage.House = houseEntry.Text;
        currentPackage.Apartment = apartmentEntry.Text;
        currentPackage.Recipient = recipientEntry.Text;
        currentPackage.Value = decimal.Parse(valueEntry.Text);

        if (isNewPackage)
        {
            mainPage.AddPackage(currentPackage);
        }
        else
        {
            mainPage.UpdatePackage(currentPackage);
        }

        await Navigation.PopAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}