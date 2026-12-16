using InsuranceGame.Simulation;

namespace InsuranceGame.States;

// компания обанкротилась
public class BankruptState : ICompanyState
{
    public string Name => "Банкрот";

    public void PayTax(InsuranceCompany company) { }

    public void SellPolicies(InsuranceCompany company, int month, Random rnd, int maxRandomBuyers) { }

    public void PayClaims(InsuranceCompany company, int month, Random rnd, int minClaims, int maxClaims) { }
}
