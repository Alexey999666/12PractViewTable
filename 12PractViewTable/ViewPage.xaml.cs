namespace _12PractViewTable;

public partial class ViewPage : ContentPage
{
    private Package currentPackage;
    private MainPage mainPage;

    public ViewPage(Package package, MainPage mainPage)
    {
        InitializeComponent();
        this.currentPackage = package;
        this.mainPage = mainPage;
        DisplayPackageInfo();
    }

    private void DisplayPackageInfo()
    {
        recipientLabel.Text = $"Получатель: {currentPackage.Recipient}";
        addressLabel.Text = $"Адрес: {currentPackage.City}, {currentPackage.Street}, " +
                           $"д. {currentPackage.House}, кв. {currentPackage.Apartment}";
        detailsLabel.Text = $"ID: {currentPackage.Id}";
        valueLabel.Text = $"Ценность: {currentPackage.Value:C}";
        dateLabel.Text = $"Отправлено: {currentPackage.SendDate:dd.MM.yyyy HH:mm}";
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddAndEditPage(currentPackage, mainPage));
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        bool result = await DisplayAlert("Удаление",
            "Вы уверены, что хотите удалить это отправление?",
            "Да", "Нет");

        if (result)
        {
            mainPage.DeletePackage(currentPackage);
            await Navigation.PopAsync();
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}