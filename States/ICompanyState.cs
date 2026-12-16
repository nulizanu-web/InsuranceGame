using InsuranceGame.Simulation;

namespace InsuranceGame.States;

// паттерн состояния - компания либо работает, либо банкрот
public interface ICompanyState
{
    string Name { get; }
    void PayTax(InsuranceCompany company);
    void SellPolicies(InsuranceCompany company, int month, Random rnd, int maxRandomBuyers);
    void PayClaims(InsuranceCompany company, int month, Random rnd, int minClaims, int maxClaims);
}
