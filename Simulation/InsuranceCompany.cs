using InsuranceGame.Models;
using InsuranceGame.Observers;
using InsuranceGame.States;

namespace InsuranceGame.Simulation;

// капитал, налоги, доходы и выплаты
public class InsuranceCompany // представляет всю компанию целиком
{
    private readonly List<ICompanyObserver> _observers = new List<ICompanyObserver>(); // наблюдатели

    public double Capital { get; private set; }
    public double TaxPercent { get; } //процент налога
    public ICompanyState State { get; private set; } = new ActiveState(); //текущее состояние компании
    public bool IsBankrupt => State is BankruptState; //обанкротилась компания или нет
    public List<InsuranceProduct> Products { get; } = new List<InsuranceProduct>(); //список всех видов страховок

    // данные за последний месяц
    public double LastTax { get; private set; }
    public double LastIncome { get; private set; }
    public double LastPayout { get; private set; }

    public InsuranceCompany(double startCapital, double taxPercent)
    {
        Capital = startCapital;
        TaxPercent = taxPercent;
    }

    // включение уведомления через наблюдатель
    public void Attach(ICompanyObserver observer) => _observers.Add(observer);
    public void Detach(ICompanyObserver observer) => _observers.Remove(observer);

    private void NotifyBankruptcy()
    {
        foreach (var o in _observers)
            o.OnBankruptcy(this);
    }

    // денежные операции компании
    public void PayTax() => State.PayTax(this);

    public void SellPolicies(int month, Random rnd, int maxRandomBuyers)
        => State.SellPolicies(this, month, rnd, maxRandomBuyers);

    public void PayClaims(int month, Random rnd, int minClaims, int maxClaims)
        => State.PayClaims(this, month, rnd, minClaims, maxClaims);

    //  логика операций (активное состояние)

    // уплата налога
    internal void DoPayTax()
    {
        LastTax = Capital * TaxPercent / 100.0;
        Capital -= LastTax;
    }

    // продажа страховок
    internal void DoSellPolicies(int month, Random rnd, int maxRandomBuyers)
    {
        LastIncome = 0;
        foreach (var p in Products)
            LastIncome += p.Sell(month, rnd, maxRandomBuyers); //выручка
        Capital += LastIncome;
    }

    // выплаты по страховым случаям
    internal void DoPayClaims(int month, Random rnd, int minClaims, int maxClaims)
    {
        LastPayout = 0;
        foreach (var p in Products)
            LastPayout += p.ProcessClaims(month, rnd, minClaims, maxClaims);

        bool cannotPay = LastPayout > Capital; // не хватает денег на выплаты - банкротство
        Capital -= LastPayout;

        if (cannotPay)
        {
            State = new BankruptState(); // смена состояния
            NotifyBankruptcy();          // сообщаем наблюдателям
        }
    }
}
