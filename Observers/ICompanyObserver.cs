using InsuranceGame.Simulation;

namespace InsuranceGame.Observers;

// паттерн наблюдатель
public interface ICompanyObserver
{
    void OnBankruptcy(InsuranceCompany company);
}
