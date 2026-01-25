using System.Collections.ObjectModel;
using System.Text.Json;
using PR12_MAUI.Models;

namespace PR12_MAUI.Services
{
    public class DataService
    {
        private const string FileName = "stanoki.json";

        public ObservableCollection<Stanok> Stanoki { get; private set; } = new();

        private string FilePath => Path.Combine(FileSystem.AppDataDirectory, FileName);

        public int TotalDowntimeHours => Stanoki.Sum(s => s.DowntimeHours);

        public async Task LoadAsync()
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    Stanoki = new ObservableCollection<Stanok>(GetStartData());
                    await SaveAsync();
                    return;
                }

                string json = await File.ReadAllTextAsync(FilePath);

                if (string.IsNullOrWhiteSpace(json))
                {
                    Stanoki = new ObservableCollection<Stanok>(GetStartData());
                    await SaveAsync();
                    return;
                }

                var list = JsonSerializer.Deserialize<List<Stanok>>(json);
                Stanoki = new ObservableCollection<Stanok>(list ?? new List<Stanok>());
            }
            catch
            {
                Stanoki = new ObservableCollection<Stanok>(GetStartData());
                await SaveAsync();
            }
        }

        public async Task SaveAsync()
        {
            var list = Stanoki.ToList();

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(list, options);
            await File.WriteAllTextAsync(FilePath, json);
        }

        public void Add(Stanok s)
        {
            Stanoki.Add(s);
        }

        public void Update(Stanok s)
        {
            // struct => обновляем заменой элемента
            int index = -1;
            for (int i = 0; i < Stanoki.Count; i++)
            {
                if (Stanoki[i].Id == s.Id)
                {
                    index = i;
                    break;
                }
            }

            if (index >= 0)
                Stanoki[index] = s;
        }

        public void Remove(Guid id)
        {
            int index = -1;
            for (int i = 0; i < Stanoki.Count; i++)
            {
                if (Stanoki[i].Id == id)
                {
                    index = i;
                    break;
                }
            }

            if (index >= 0)
                Stanoki.RemoveAt(index);
        }

        public Stanok? FindById(Guid id)
        {
            foreach (var s in Stanoki)
                if (s.Id == id) return s;

            return null;
        }

        private List<Stanok> GetStartData()
        {
            return new List<Stanok>
            {
                new Stanok { Id = Guid.NewGuid(), Name="Станок токарный 16К20",   DowntimeHours=12, WorkHours=160 },
                new Stanok { Id = Guid.NewGuid(), Name="Станок фрезерный 6Р12",    DowntimeHours=8,  WorkHours=170 },
                new Stanok { Id = Guid.NewGuid(), Name="Станок сверлильный 2Н135", DowntimeHours=15, WorkHours=150 },
                new Stanok { Id = Guid.NewGuid(), Name="Станок шлифовальный 3Г71", DowntimeHours=6,  WorkHours=175 },
            };
        }
    }
}
