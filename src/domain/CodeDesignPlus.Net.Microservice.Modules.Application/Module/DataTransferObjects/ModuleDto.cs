namespace CodeDesignPlus.Net.Microservice.Modules.Application.Module.DataTransferObjects;

/// <summary>
/// A module: a part of the product that a license can include, with the endpoints of the microservices that belong
/// to it.
/// </summary>
public class ModuleDto : IDtoBase
{
    /// <summary>
    /// The identifier of the module.
    /// </summary>
    /// <example>6f1c2a9e-3b7d-4e5a-9c8f-1d2e3f4a5b6c</example>
    public required Guid Id { get; set; }

    /// <summary>
    /// The name of the module, as the plans of the licenses show it.
    /// </summary>
    /// <example>Parqueaderos</example>
    public required string Name { get; set; }

    /// <summary>
    /// What the module covers.
    /// </summary>
    /// <example>Parking spots, visitor parking and the parking lottery of the residential property.</example>
    public required string Description { get; set; }

    /// <summary>
    /// The endpoints of the microservices that make up the module.
    /// </summary>
    public List<ServiceDto> Services { get; set; } = [];

    /// <summary>
    /// Whether the module is in use.
    /// </summary>
    /// <example>true</example>
    public bool IsActive { get; set; }
}
