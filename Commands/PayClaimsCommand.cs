using InsuranceGame.Simulation;

namespace InsuranceGame.Commands;

public class PayClaimsCommand : ICompanyCommand
{
    private readonly InsuranceCompany _company;
    private readonly int _month;
    private readonly Random _rnd;
    private readonly int _minClaims;
    private readonly int _maxClaims;

    public PayClaimsCommand(InsuranceCompany company, int month, Random rnd, int minClaims, int maxClaims)
    {
        _company = company;
        _month = month;
        _rnd = rnd;
        _minClaims = minClaims;
        _maxClaims = maxClaims;
    }

    public string Description => "Выплата компенсаций";

    public void Execute() => _company.PayClaims(_month, _rnd, _minClaims, _maxClaims);
}
