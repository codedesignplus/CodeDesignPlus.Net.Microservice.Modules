FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["nuget.config", "nuget.config"]
COPY ["src/domain/CodeDesignPlus.Net.Microservice.Modules.Application/CodeDesignPlus.Net.Microservice.Modules.Application.csproj", "domain/CodeDesignPlus.Net.Microservice.Modules.Application/"]
COPY ["src/domain/CodeDesignPlus.Net.Microservice.Modules.Domain/CodeDesignPlus.Net.Microservice.Modules.Domain.csproj", "domain/CodeDesignPlus.Net.Microservice.Modules.Domain/"]
COPY ["src/domain/CodeDesignPlus.Net.Microservice.Modules.Infrastructure/CodeDesignPlus.Net.Microservice.Modules.Infrastructure.csproj", "domain/CodeDesignPlus.Net.Microservice.Modules.Infrastructure/"]
COPY ["src/entrypoints/CodeDesignPlus.Net.Microservice.Modules.Rest/CodeDesignPlus.Net.Microservice.Modules.Rest.csproj", "entrypoints/CodeDesignPlus.Net.Microservice.Modules.Rest/"]
RUN dotnet restore "./entrypoints/CodeDesignPlus.Net.Microservice.Modules.Rest/CodeDesignPlus.Net.Microservice.Modules.Rest.csproj" /p:PublishReadyToRun=true
COPY ["src/domain/", "domain/"]
COPY ["src/entrypoints/CodeDesignPlus.Net.Microservice.Modules.Rest/", "entrypoints/CodeDesignPlus.Net.Microservice.Modules.Rest/"]

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
RUN dotnet publish "./entrypoints/CodeDesignPlus.Net.Microservice.Modules.Rest/CodeDesignPlus.Net.Microservice.Modules.Rest.csproj" \
    -c "$BUILD_CONFIGURATION" \
    -o /app/publish \
    /p:UseAppHost=false \
    /p:PublishReadyToRun=true

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
EXPOSE 5000
ENV DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_GCDynamicAdaptationMode=1 \
    DOTNET_GCConserveMemory=5 \
    DOTNET_GCHeapHardLimitPercent=70
USER app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CodeDesignPlus.Net.Microservice.Modules.Rest.dll"]
