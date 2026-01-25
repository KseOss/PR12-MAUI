using PR12_MAUI.Models;

namespace PR12_MAUI.Pages
{
    public partial class ProsmotrPage : ContentPage
    {
        private readonly Guid _id;
        private Stanok? _stanok;

        public ProsmotrPage(Guid id)
        {
            InitializeComponent();
            _id = id;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            _stanok = App.Data.FindById(_id);

            if (_stanok == null)
            {
                NameLabel.Text = "Запись не найдена";
                DowntimeLabel.Text = "-";
                WorkLabel.Text = "-";
                return;
            }

            var s = _stanok.Value;

            NameLabel.Text = s.Name;
            DowntimeLabel.Text = $"{s.DowntimeHours} ч";
            WorkLabel.Text = $"{s.WorkHours} ч";
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (_stanok == null) return;
            await Navigation.PushAsync(new AddEditPage(_stanok.Value.Id));
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (_stanok == null) return;

            bool ok = await DisplayAlert("Удаление",
                $"Удалить: {_stanok.Value.Name} ?", "Да", "Нет");

            if (!ok) return;

            App.Data.Remove(_stanok.Value.Id);
            await App.Data.SaveAsync();

            await Navigation.PopAsync();
        }
    }
}
