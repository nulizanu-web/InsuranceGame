using InsuranceGame.Commands;
using InsuranceGame.Factories;
using InsuranceGame.Models;
using InsuranceGame.Strategies;

namespace InsuranceGame.Simulation;

// результат по одному виду страховки за месяц
public class ProductMonthInfo
{
    public string Name { get; set; }
    public int Sold { get; set; }
    public double Demand { get; set; }
    public double Income { get; set; }
    public int Claims { get; set; }
    public double Payout { get; set; }
    public int ActivePolicies { get; set; }
}

// результат всего месяца
public class MonthResult
{
    public int Month { get; set; }
    public double Tax { get; set; }
    public double Income { get; set; }
    public double Payout { get; set; }
    public double Capital { get; set; }
    public bool Bankrupt { get; set; }
    public List<ProductMonthInfo> Products { get; } = new List<ProductMonthInfo>();
}

// управление всей игрой и месяцами 
public class Game
{
    private readonly SimulationParameters _par;
    private readonly InsuranceCompany _company;
    private readonly Random _rnd;
    private readonly List<double> _capitalHistory = new List<double>();
    private readonly CommandInvoker _invoker = new CommandInvoker(); 

    public Game(SimulationParameters par)
    {
        _par = par;
        _rnd = par.Seed == 0 ? new Random() : new Random(par.Seed);
        _company = new InsuranceCompany(par.StartCapital, par.TaxPercent);

        //выбор стратегии
        IDemandStrategy strategy = par.UseSensitiveDemand
            ? new SensitiveDemandStrategy()
            : new StandardDemandStrategy();

        // создаем виды страховок через фабричный метод
        var factories = new List<InsuranceFactory>
        {
            new HomeInsuranceFactory(),
            new CarInsuranceFactory(),
            new HealthInsuranceFactory()
        };
        foreach (var f in factories)
            _company.Products.Add(f.Create(strategy));

        _capitalHistory.Add(_company.Capital);
    }

    public SimulationParameters Parameters => _par;
    public InsuranceCompany Company => _company;
    public IReadOnlyList<double> CapitalHistory => _capitalHistory;
    public CommandInvoker Invoker => _invoker;

    // сколько месяцев уже сыграно
    public int CurrentMonth { get; private set; }

    public bool IsFinished => _company.IsBankrupt || CurrentMonth >= _par.Months;

    // позволяет задать базовый спрос до начала игры
    public void SetBaseDemand(int index, int value)
    {
        _company.Products[index].BaseDemand = value;
    }

    // один месяц
    public MonthResult PlayMonth()
    {
        if (IsFinished) throw new InvalidOperationException("Игра уже завершена.");

        CurrentMonth++;
        int month = CurrentMonth;

        // реализация паттерна команда
        _invoker.Run(new PayTaxCommand(_company));                                                   
        _invoker.Run(new SellPoliciesCommand(_company, month, _rnd, _par.MaxRandomBuyers));          
        _invoker.Run(new PayClaimsCommand(_company, month, _rnd, _par.MinClaims, _par.MaxClaims));   

        var result = new MonthResult
        {
            Month = month,
            Tax = _company.LastTax,
            Income = _company.LastIncome,
            Payout = _company.LastPayout,
            Capital = _company.Capital,
            Bankrupt = _company.IsBankrupt
        };
        foreach (var p in _company.Products)
        {
            result.Products.Add(new ProductMonthInfo
            {
                Name = p.Name,
                Sold = p.LastSold,
                Demand = p.CurrentDemand,
                Income = p.LastIncome,
                Claims = p.LastClaims,
                Payout = p.LastPayout,
                ActivePolicies = p.ActivePolicies(month)
            });
        }

        _capitalHistory.Add(_company.Capital);
        return result;
    }

    // страховки, у которых истёк срок действия условий 
    public List<InsuranceProduct> GetProductsToReview()
    {
        var list = new List<InsuranceProduct>();
        if (!_par.ManagerIsManual || IsFinished) return list;
        foreach (var p in _company.Products)
            if (p.TermsExpireMonth <= CurrentMonth)
                list.Add(p);
        return list;
    }

    // применить новые условия, выбранные менеджером
    public void ApplyTerms(InsuranceProduct p, InsuranceTerms t)
    {
        p.Terms = t;
        p.TermsExpireMonth = CurrentMonth + t.ValidMonths;
    }
}
