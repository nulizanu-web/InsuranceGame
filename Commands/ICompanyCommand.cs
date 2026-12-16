namespace InsuranceGame.Commands;

//  паттерн команда
public interface ICompanyCommand
{
    string Description { get; }
    void Execute();
}
