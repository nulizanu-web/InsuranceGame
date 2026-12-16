using InsuranceGame.Models;

namespace InsuranceGame.Strategies;

//стратегия
public interface IDemandStrategy
{
    string Name { get; }
    double CalculateDemand(int baseDemand, InsuranceTerms terms);
}

// стандартная стратегия
public class StandardDemandStrategy : IDemandStrategy
{
    public string Name => "Стандартный спрос";

    public double CalculateDemand(int baseDemand, InsuranceTerms terms)
    {
        double ratio = terms.TotalCost / terms.MaxPayout;   // чем меньше, тем выше спрос
        double factor = Math.Clamp(1.5 - ratio, 0.1, 2.0); // коэффициент привлекательности
        return baseDemand * factor;
    }
}

// чувствительная
public class SensitiveDemandStrategy : IDemandStrategy
{
    public string Name => "Чувствительный к цене спрос";

    public double CalculateDemand(int baseDemand, InsuranceTerms terms)
    {
        double ratio = terms.TotalCost / terms.MaxPayout;
        double factor = Math.Clamp(2.0 - 2.0 * ratio, 0.0, 3.0);
        return baseDemand * factor;
    }
}
