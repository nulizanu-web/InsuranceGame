using InsuranceGame.Strategies;

namespace InsuranceGame.Models;
// виды страховок, продажи, страховые случаи

//проданный пакет договоров: сколько штук и когда они истекают
public class PolicyBatch
{
    public int Count { get; set; }
    public int ExpireMonth { get; set; }
}


public abstract class InsuranceProduct
{
    private readonly List<PolicyBatch> _batches = new List<PolicyBatch>();

    public abstract string Name { get; }

    public int BaseDemand { get; set; } // базовый спрос на конкретную страховку
    public InsuranceTerms Terms { get; set; } // все услвия договора
    public IDemandStrategy DemandStrategy { get; set; }  // способ расчета спроса
    public int TermsExpireMonth { get; set; } // месяц когда нужно пересмотреть условия


    public int LastSold { get; private set; }
    public int LastClaims { get; private set; }
    public double LastIncome { get; private set; }
    public double LastPayout { get; private set; }

    protected InsuranceProduct(int baseDemand, InsuranceTerms terms, IDemandStrategy strategy)
    {
        BaseDemand = baseDemand;
        Terms = terms;
        DemandStrategy = strategy;
        TermsExpireMonth = terms.ValidMonths;
    }

    public double CurrentDemand => DemandStrategy.CalculateDemand(BaseDemand, Terms); // рассчитываем текущий спрос используя базовый спрос, условия страховки и стратегию

    public int ActivePolicies(int month)
    {
        return _batches.Where(b => b.ExpireMonth > month).Sum(b => b.Count);
    }

    //продажа страховок за месяц, возвращает выручку
    public double Sell(int month, Random rnd, int maxRandomBuyers)
    {
        // спрос + случайная добавка (например, 0..10 покупателей)
        LastSold = (int)Math.Round(CurrentDemand) + rnd.Next(0, maxRandomBuyers + 1);
        _batches.Add(new PolicyBatch { Count = LastSold, ExpireMonth = month + Terms.DurationMonths }); // сколько договоров продано и когда закончатся
        LastIncome = LastSold * Terms.TotalCost;
        return LastIncome;
    }

    // страховые случаи за месяц, возвращает сумму выплат
    public double ProcessClaims(int month, Random rnd, int minClaims, int maxClaims)
    {
        // число случаев - равномерное распределение, но не больше числа действующих договоров
        int claims = rnd.Next(minClaims, maxClaims + 1);
        claims = Math.Min(claims, ActivePolicies(month));

        double total = 0;
        for (int i = 0; i < claims; i++)
        {
            double k = 1.0 - rnd.NextDouble();        // коэффициент ущерба из (0; 1]
            double damage = Terms.MaxPayout * k;
            if (damage >= Terms.Deductible)           // франшиза
                total += damage;
        }

        LastClaims = claims;
        LastPayout = total;
        return total;
    }
}

//виды страховок (иерархия классов)
public class HomeInsurance : InsuranceProduct
{
    public override string Name => "Страхование жилища";
    public HomeInsurance(int baseDemand, InsuranceTerms terms, IDemandStrategy strategy)
        : base(baseDemand, terms, strategy) { }
}

public class CarInsurance : InsuranceProduct
{
    public override string Name => "Страхование автомобиля";
    public CarInsurance(int baseDemand, InsuranceTerms terms, IDemandStrategy strategy)
        : base(baseDemand, terms, strategy) { }
}

public class HealthInsurance : InsuranceProduct
{
    public override string Name => "Страхование здоровья";
    public HealthInsurance(int baseDemand, InsuranceTerms terms, IDemandStrategy strategy)
        : base(baseDemand, terms, strategy) { }
}
