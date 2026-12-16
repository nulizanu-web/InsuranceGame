using InsuranceGame.Simulation;

namespace InsuranceGame.Commands;

public class SellPoliciesCommand : ICompanyCommand
{
    private readonly InsuranceCompany _company;
    private readonly int _month;
    private readonly Random _rnd;
    private readonly int _maxRandomBuyers;

    public SellPoliciesCommand(InsuranceCompany company, int month, Random rnd, int maxRandomBuyers)
    {
        _company = company;
        _month = month;
        _rnd = rnd;
        _maxRandomBuyers = maxRandomBuyers;
    }

    public string Description => "Продажа страховок";

    public void Execute() => _company.SellPolicies(_month, _rnd, _maxRandomBuyers);
}
