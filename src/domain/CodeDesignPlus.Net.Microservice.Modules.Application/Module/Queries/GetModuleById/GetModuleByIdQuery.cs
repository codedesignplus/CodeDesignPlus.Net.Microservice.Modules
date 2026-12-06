namespace CodeDesignPlus.Net.Microservice.Modules.Application.Module.Queries.GetModuleById;

public record GetModuleByIdQuery(Guid Id) : IQuery<ModuleDto>;

