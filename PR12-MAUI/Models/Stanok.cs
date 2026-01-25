namespace PR12_MAUI.Models
{
    // Вариант 15: структура "станок"
    public struct Stanok
    {
        public Guid Id { get; set; }

        public string Name { get; set; }        // Наименование станка
        public int DowntimeHours { get; set; }  // Простой (часов в месяц)
        public int WorkHours { get; set; }      // Работа (часов в месяц)

        public string ShortInfo => $"Простой: {DowntimeHours} ч | Работа: {WorkHours} ч";
    }
}
