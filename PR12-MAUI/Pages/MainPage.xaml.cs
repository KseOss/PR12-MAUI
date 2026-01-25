using PR12_MAUI.Models;

namespace PR12_MAUI.Pages
{
    public partial class MainPage : ContentPage
    {
        private Stanok? _selected;

        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await App.Data.LoadAsync();

            StanokList.ItemsSource = App.Data.Stanoki;

            UpdateTotalDowntime();

            StanokList.SelectedItem = null;
            _selected = null;
        }

        private void UpdateTotalDowntime()
        {
            TotalDowntimeLabel.Text = $"{App.Data.TotalDowntimeHours} ч";
        }

        private async void OnItemTapped(object sender, ItemTappedEventArgs e)
        {
            if (e.Item is not Stanok s)
                return;

            _selected = s;
            StanokList.SelectedItem = null;

            // Важно: в Shell тоже работает обычная навигация через Navigation.PushAsync,
            // но чтобы точно работало - обернём в NavigationPage НЕ надо, просто используем Navigation.
            await Navigation.PushAsync(new ProsmotrPage(s.Id));
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddEditPage(null));
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (_selected == null)
            {
                await DisplayAlert("Внимание", "Сначала выбери станок (тап по строке).", "OK");
                return;
            }

            await Navigation.PushAsync(new AddEditPage(_selected.Value.Id));
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (_selected == null)
            {
                await DisplayAlert("Внимание", "Сначала выбери станок (тап по строке).", "OK");
                return;
            }

            bool ok = await DisplayAlert("Удаление",
                $"Удалить: {_selected.Value.Name} ?", "Да", "Нет");

            if (!ok) return;

            App.Data.Remove(_selected.Value.Id);
            await App.Data.SaveAsync();

            _selected = null;
            UpdateTotalDowntime();
        }
    }
}
