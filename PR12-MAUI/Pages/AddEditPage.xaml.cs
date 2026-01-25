using PR12_MAUI.Models;

namespace PR12_MAUI.Pages
{
    public partial class AddEditPage : ContentPage
    {
        private readonly Guid? _editId; // null => добавление
        private Stanok? _stanok;        // если редактируем — сюда подгрузим

        public AddEditPage(Guid? editId)
        {
            InitializeComponent();
            _editId = editId;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (_editId == null)
            {
                Title = "Dobavit";
                TitleLabel.Text = "Добавить станок";

                NameEntry.Text = "";
                DowntimeEntry.Text = "";
                WorkEntry.Text = "";
                _stanok = null;
                return;
            }

            Title = "Redaktirovat";
            TitleLabel.Text = "Редактировать станок";

            _stanok = App.Data.FindById(_editId.Value);

            if (_stanok == null)
                return;

            var s = _stanok.Value;
            NameEntry.Text = s.Name;
            DowntimeEntry.Text = s.DowntimeHours.ToString();
            WorkEntry.Text = s.WorkHours.ToString();
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            string name = (NameEntry.Text ?? "").Trim();

            bool okDowntime = int.TryParse((DowntimeEntry.Text ?? "").Trim(), out int downtime);
            bool okWork = int.TryParse((WorkEntry.Text ?? "").Trim(), out int work);

            if (string.IsNullOrWhiteSpace(name) || !okDowntime || !okWork)
            {
                await DisplayAlert("Ошибка", "Заполни все поля правильно (часы — целые числа).", "OK");
                return;
            }

            if (downtime < 0 || work < 0)
            {
                await DisplayAlert("Ошибка", "Часы не могут быть отрицательными.", "OK");
                return;
            }

            if (_editId == null)
            {
                var newStanok = new Stanok
                {
                    Id = Guid.NewGuid(),
                    Name = name,
                    DowntimeHours = downtime,
                    WorkHours = work
                };

                App.Data.Add(newStanok);
            }
            else
            {
                if (_stanok == null) return;

                var changed = new Stanok
                {
                    Id = _stanok.Value.Id,
                    Name = name,
                    DowntimeHours = downtime,
                    WorkHours = work
                };

                App.Data.Update(changed);
            }

            await App.Data.SaveAsync();
            await Navigation.PopAsync();
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
