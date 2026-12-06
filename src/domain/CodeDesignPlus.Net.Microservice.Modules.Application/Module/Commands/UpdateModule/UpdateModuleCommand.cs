namespace CodeDesignPlus.Net.Microservice.Modules.Application.Module.Commands.UpdateModule;

/// <summary>
/// Replaces the data of a module, including the whole list of its endpoints.
/// </summary>
/// <param name="Id">The identifier of the module. Taken from the route; the value in the body is ignored. <example>6f1c2a9e-3b7d-4e5a-9c8f-1d2e3f4a5b6c</example></param>
/// <param name="Name">The name of the module, as the plans of the licenses show it. <example>Parqueaderos</example></param>
/// <param name="Description">What the module covers. <example>Parking spots, visitor parking and the parking lottery of the residential property.</example></param>
/// <param name="Services">The endpoints of the microservices that make up the module. The list replaces the current one: an endpoint left out is removed. Can be empty.</param>
/// <param name="IsActive">Whether the module is in use. An inactive module stays on the licenses that already include it. <example>true</example></param>
/// <param name="ActorId">Ignored: the server records the user of the access token.</param>
[DtoGenerator]
public record UpdateModuleCommand(Guid Id, string Name, string Description, List<ServiceDto> Services, bool IsActive, Guid ActorId) : ICommand;

public class Validator : AbstractValidator<UpdateModuleCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty().NotNull();
        RuleFor(x => x.Name).NotEmpty().NotNull().MaximumLength(FieldLength.Name);
        RuleFor(x => x.Description).NotEmpty().NotNull().MaximumLength(FieldLength.Description);
        RuleFor(x => x.Services).NotNull();
        RuleFor(x => x.ActorId).NotEmpty().NotNull();
    }
}
