using Tools.Cqs.Results;

namespace Tools.Cqs.Commands
{
    public interface ICommandHandler<TCommand>
        where TCommand : ICommandDefinition
    {
        CqsResult Execute(TCommand command);
    }
}
