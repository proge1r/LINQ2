namespace PhoneApp.Models
{
    public class Phone
    {
        public string? Name{ get; set; }
        public string ? Manufacturer { get; set; }
        public decimal Price { get; set; }
        public DateTime ReleaseDate { get; set; }

        public Phone(string name, string manufacturer, decimal price, DateTime releaseDate)
        {
            Name = name;
            Manufacturer = manufacturer;
            Price = price;
            ReleaseDate = releaseDate;
        }
        public Phone() { }

        public override string ToString()
        {
            return @$"
    * Название: {Name}
    * Производитель: {Manufacturer}
    * Цена: {Price:C}
    * Дата выпуска: {ReleaseDate:yyyy-MM-dd}";

        }
    }
}
