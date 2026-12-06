using System.ComponentModel;
using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;
using CodeDesignPlus.Net.Microservice.Modules.Application.Module.DataTransferObjects;

namespace CodeDesignPlus.Net.Microservice.Modules.Rest.Controllers;

/// <summary>
/// Modules: the parts of the product that a license can include. Each module lists the endpoints of the
/// microservices that belong to it, so that a license gives access to exactly those endpoints.
/// </summary>
/// <param name="mediator">Mediator instance for sending commands and queries.</param>
/// <param name="mapper">Mapper instance for mapping between DTOs and commands/queries.</param>
/// <param name="user">User context for the current request.</param>
[Route("api/[controller]")]
[ApiController]
[Description("Módulos")]
public class ModuleController(IMediator mediator, IMapper mapper, IUserContext user) : ControllerBase
{
    /// <summary>
    /// Lists the modules
    /// </summary>
    /// <remarks>
    /// Filter, sort and page with the query parameters. For example, the active modules by name:
    /// <c>filters=isActive=true&amp;orderBy=name</c>.
    /// </remarks>
    /// <param name="criteria">Filters, order and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of modules.</returns>
    [HttpGet]
    [Description("Consultar los módulos")]
    [ProducesResponseType<Pagination<ModuleDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetModules([FromQuery] C.Criteria criteria, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllModuleQuery(criteria), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Gets a module
    /// </summary>
    /// <remarks>
    /// The module comes with the endpoints that belong to it.
    /// </remarks>
    /// <param name="id">The identifier of the module.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The module.</returns>
    [HttpGet("{id}")]
    [Description("Consultar un módulo por id")]
    [ProducesResponseType<ModuleDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetModuleById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetModuleByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Creates a module
    /// </summary>
    /// <remarks>
    /// The client generates the identifier, so the request can be sent again safely after a network failure: a
    /// second request with the same identifier changes nothing.
    /// </remarks>
    /// <param name="data">The module and its endpoints.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The module was created.</returns>
    [HttpPost]
    [Description("Crear un módulo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CreateModule([FromBody] CreateModuleDto data, CancellationToken cancellationToken)
    {
        var command = mapper.Map<CreateModuleCommand>(data) with { ActorId = user.IdUser };
        await mediator.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Updates a module
    /// </summary>
    /// <remarks>
    /// The list of endpoints in the body replaces the current one. To add or remove a single endpoint, use the
    /// endpoints of the services of the module.
    /// </remarks>
    /// <param name="id">The identifier of the module.</param>
    /// <param name="data">The new data of the module.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The module was updated.</returns>
    [HttpPut("{id}")]
    [Description("Actualizar un módulo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateModule(Guid id, [FromBody] UpdateModuleDto data, CancellationToken cancellationToken)
    {
        data.Id = id;
        var command = mapper.Map<UpdateModuleCommand>(data) with { ActorId = user.IdUser };
        await mediator.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Deletes a module
    /// </summary>
    /// <param name="id">The identifier of the module.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The module was deleted.</returns>
    [HttpDelete("{id}")]
    [Description("Eliminar un módulo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteModule(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteModuleCommand(id, user.IdUser), cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Adds an endpoint to a module
    /// </summary>
    /// <remarks>
    /// The other endpoints of the module stay as they are.
    /// </remarks>
    /// <param name="id">The identifier of the module.</param>
    /// <param name="data">The endpoint to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The endpoint was added.</returns>
    [HttpPost("{id}/services")]
    [Description("Agregar un endpoint a un módulo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AddService(Guid id, [FromBody] AddServiceDto data, CancellationToken cancellationToken)
    {
        data.Id = id;
        var command = mapper.Map<AddServiceCommand>(data) with { ActorId = user.IdUser };
        await mediator.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Removes an endpoint from a module
    /// </summary>
    /// <param name="id">The identifier of the module.</param>
    /// <param name="serviceId">The identifier of the endpoint in the module.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The endpoint was removed.</returns>
    [HttpDelete("{id}/services/{serviceId}")]
    [Description("Quitar un endpoint de un módulo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveService(Guid id, Guid serviceId, CancellationToken cancellationToken)
    {
        await mediator.Send(new RemoveServiceCommand(id, serviceId, user.IdUser), cancellationToken);
        return NoContent();
    }
}
