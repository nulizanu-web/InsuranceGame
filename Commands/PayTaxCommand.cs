using InsuranceGame.Simulation;

namespace InsuranceGame.Commands;

public class PayTaxCommand : ICompanyCommand
{
    private readonly InsuranceCompany _company;

    public PayTaxCommand(InsuranceCompany company)
    {
        _company = company;
    }

    public string Description => "Уплата налога";

    public void Execute() => _company.PayTax();
}
