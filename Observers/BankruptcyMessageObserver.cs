using InsuranceGame.Simulation;

namespace InsuranceGame.Observers;

// наблюдатель формирует и выводит сообщение о банкротстве 
public class BankruptcyMessageObserver : ICompanyObserver
{
    private readonly Action<string> _show;

    public BankruptcyMessageObserver(Action<string> show)
    {
        _show = show;
    }

    public void OnBankruptcy(InsuranceCompany company)
    {
        _show("Компания обанкротилась: не хватило денег на страховые выплаты.\n" +
              $"Капитал после выплат: {company.Capital:N0}");
    }
}
