using InsuranceGame.Simulation;

namespace InsuranceGame.States;

// компания работает
public class ActiveState : ICompanyState
{
    public string Name => "Работает";

    public void PayTax(InsuranceCompany company) => company.DoPayTax();

    public void SellPolicies(InsuranceCompany company, int month, Random rnd, int maxRandomBuyers)
        => company.DoSellPolicies(month, rnd, maxRandomBuyers);

    public void PayClaims(InsuranceCompany company, int month, Random rnd, int minClaims, int maxClaims)
        => company.DoPayClaims(month, rnd, minClaims, maxClaims);
}
