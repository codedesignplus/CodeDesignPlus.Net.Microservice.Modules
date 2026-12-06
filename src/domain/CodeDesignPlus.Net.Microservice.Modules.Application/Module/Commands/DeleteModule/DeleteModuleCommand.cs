namespace CodeDesignPlus.Net.Microservice.Modules.Application.Module.Commands.DeleteModule;

/// <summary>
/// Deletes a module.
/// </summary>
/// <param name="Id">The identifier of the module. <example>6f1c2a9e-3b7d-4e5a-9c8f-1d2e3f4a5b6c</example></param>
/// <param name="ActorId">Ignored: the server records the user of the access token.</param>
[DtoGenerator]
public record DeleteModuleCommand(Guid Id, Guid ActorId) : ICommand;

public class Validator : AbstractValidator<DeleteModuleCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty().NotNull();
        RuleFor(x => x.ActorId).NotEmpty().NotNull();
    }
}
