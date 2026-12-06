global using CodeDesignPlus.Microservice.Api.Dtos;
global using CodeDesignPlus.Net.Logger.Extensions;
global using CodeDesignPlus.Net.Mongo.Extensions;
global using CodeDesignPlus.Net.Observability.Extensions;
global using CodeDesignPlus.Net.RabbitMQ.Extensions;
global using CodeDesignPlus.Net.ServiceBus.Extensions;
global using CodeDesignPlus.Net.Redis.Extensions;
global using CodeDesignPlus.Net.Security.Extensions;
global using CodeDesignPlus.Net.Security.Abstractions;
global using Mapster;
global using MapsterMapper;
global using Mediator;
global using Microsoft.AspNetCore.Mvc;
global using C = CodeDesignPlus.Net.Core.Abstractions.Models.Criteria;
global using CodeDesignPlus.Net.Serializers;
global using NodaTime;









global using CodeDesignPlus.Net.Microservice.Modules.Application.Module.Commands.CreateModule;
global using CodeDesignPlus.Net.Microservice.Modules.Application.Module.Commands.UpdateModule;
global using CodeDesignPlus.Net.Microservice.Modules.Application.Module.Commands.DeleteModule;
global using CodeDesignPlus.Net.Microservice.Modules.Application.Module.Queries.GetModuleById;
global using CodeDesignPlus.Net.Microservice.Modules.Application.Module.Queries.GetAllModule;
global using CodeDesignPlus.Net.Microservice.Modules.Application.Module.Commands.AddService;
global using CodeDesignPlus.Net.Microservice.Modules.Application.Module.Commands.RemoveService;