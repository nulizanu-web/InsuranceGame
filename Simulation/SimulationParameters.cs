namespace InsuranceGame.Simulation;

//начальные настройки моделирования
public class SimulationParameters
{
    public int Months { get; set; } = 12;              // от 6 до 24
    public double StartCapital { get; set; } = 30000;
    public double TaxPercent { get; set; } = 9;
    public int MinClaims { get; set; } = 1;            // диапазон числа страховых случаев
    public int MaxClaims { get; set; } = 25;
    public int MaxRandomBuyers { get; set; } = 10;     // случайная добавка к спросу: 0..10
    public int Seed { get; set; } = 0;                 // 0 = случайно, иначе повторяемый эксперимент
    public bool UseSensitiveDemand { get; set; } = false;
    public bool ManagerIsManual { get; set; } = true;
}
