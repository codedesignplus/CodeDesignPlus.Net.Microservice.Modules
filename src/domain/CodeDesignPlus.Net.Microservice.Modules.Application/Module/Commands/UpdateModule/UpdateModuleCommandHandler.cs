using CodeDesignPlus.Net.Microservice.Modules.Domain.Entities;

namespace CodeDesignPlus.Net.Microservice.Modules.Application.Module.Commands.UpdateModule;

public class UpdateModuleCommandHandler(IModuleRepository repository, IPubSub pubsub, IMapper mapper, ICacheManager cacheManager) : ICommandHandler<UpdateModuleCommand>
{
    public async ValueTask<Unit> Handle(UpdateModuleCommand request, CancellationToken cancellationToken)
    {
        ApplicationGuard.IsNull(request, Errors.InvalidRequest);

        var module = await repository.FindAsync<ModuleAggregate>(request.Id, cancellationToken);

        ApplicationGuard.IsNull(module, Errors.ModuleNotFound);

        var services = mapper.Map<List<ServiceEntity>>(request.Services);

        module!.Update(request.Name, request.Description, services, request.IsActive, request.ActorId);

        await repository.UpdateAsync(module, cancellationToken);

        await pubsub.PublishAsync(module.GetAndClearEvents(), cancellationToken);

        await cacheManager.SetAsync(module.Id.ToString(), module);

        return Unit.Value;
    }
}
