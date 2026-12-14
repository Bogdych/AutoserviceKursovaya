namespace AutoService.BLL;

// Справочник марок и моделей автомобилей
public static class CarCatalog
{
    private static readonly Dictionary<string, string[]> Models = new()
    {
        ["Mercedes"] = new[] { "G63 AMG", "C-Class", "E-Class" },
        ["Audi"] = new[] { "RS6", "A6", "Q7" },
        ["Volkswagen"] = new[] { "Golf", "Passat", "Tiguan" },
        ["BMW"] = new[] { "3 Series", "5 Series", "X5" },
        ["Honda"] = new[] { "Civic", "Accord", "CR-V" }
    };

    // Все марки по алфавиту
    public static List<string> GetBrands() => Models.Keys.OrderBy(b => b).ToList();

    // Модели выбранной марки (для неизвестной марки список пустой)
    public static List<string> GetModels(string brand) =>
        Models.TryGetValue(brand, out var list) ? list.ToList() : new List<string>();
}