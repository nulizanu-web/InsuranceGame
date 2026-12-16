namespace InsuranceGame.Commands;

// исполнитель - запускает команду и запоминает историю выполненных действий
public class CommandInvoker
{
    private readonly List<string> _history = new List<string>();

    public IReadOnlyList<string> History => _history;

    public void Run(ICompanyCommand command)
    {
        command.Execute();
        _history.Add(command.Description);
    }
}
