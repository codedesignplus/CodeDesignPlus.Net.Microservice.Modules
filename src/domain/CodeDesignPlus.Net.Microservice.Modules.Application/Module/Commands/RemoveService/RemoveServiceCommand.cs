namespace CodeDesignPlus.Net.Microservice.Modules.Application.Module.Commands.RemoveService;

/// <summary>
/// Removes an endpoint from a module.
/// </summary>
/// <param name="Id">The identifier of the module. <example>6f1c2a9e-3b7d-4e5a-9c8f-1d2e3f4a5b6c</example></param>
/// <param name="IdService">The identifier of the endpoint in the module. <example>8a4b2c1d-5e6f-4a7b-8c9d-0e1f2a3b4c5d</example></param>
/// <param name="ActorId">Ignored: the server records the user of the access token.</param>
[DtoGenerator]
public record RemoveServiceCommand(Guid Id, Guid IdService, Guid ActorId) : ICommand;

public class Validator : AbstractValidator<RemoveServiceCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty().NotNull();
        RuleFor(x => x.ActorId).NotEmpty().NotNull();
    }
}
