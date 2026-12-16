using InsuranceGame.Models;
using InsuranceGame.Strategies;

namespace InsuranceGame.Factories;

// создание трех видов страховок
// фабричный метод (-объект, который создает дргуие объекты)
public abstract class InsuranceFactory
{
    public abstract InsuranceProduct Create(IDemandStrategy strategy);
}

public class HomeInsuranceFactory : InsuranceFactory
{
    public override InsuranceProduct Create(IDemandStrategy strategy)
    {
        var terms = new InsuranceTerms
        {
            Premium = 90, DurationMonths = 12, MaxPayout = 8000, Deductible = 500, ValidMonths = 6
        };
        return new HomeInsurance(30, terms, strategy);
    }
}

public class CarInsuranceFactory : InsuranceFactory
{
    public override InsuranceProduct Create(IDemandStrategy strategy)
    {
        var terms = new InsuranceTerms
        {
            Premium = 60, DurationMonths = 12, MaxPayout = 5000, Deductible = 300, ValidMonths = 6
        };
        return new CarInsurance(40, terms, strategy);
    }
}

public class HealthInsuranceFactory : InsuranceFactory
{
    public override InsuranceProduct Create(IDemandStrategy strategy)
    {
        var terms = new InsuranceTerms
        {
            Premium = 40, DurationMonths = 12, MaxPayout = 3000, Deductible = 200, ValidMonths = 6
        };
        return new HealthInsurance(50, terms, strategy);
    }
}
