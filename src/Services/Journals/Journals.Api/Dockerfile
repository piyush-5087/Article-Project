# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["services/Journals/Journals.Api/Journals.Api.csproj","services/Journals/Journals.Api/"]
COPY ["BuildingBlocks/Article.Abstractions/Articles.Abstractions.csproj","BuildingBlocks/Article.Abstractions/"]
COPY ["BuildingBlocks/Blocks.Domain/Blocks.Domain.csproj","BuildingBlocks/Blocks.Domain/"]
COPY ["BuildingBlocks/Articles.Grpc.Contracts/Articles.Grpc.Contracts.csproj","BuildingBlocks/Articles.Grpc.Contracts/"]
COPY ["BuildingBlocks/Articles.Security/Articles.Security.csproj","BuildingBlocks/Articles.Security/"]
COPY ["BuildingBlocks/Blocks.AspNetCore/Blocks.AspNetCore.csproj","BuildingBlocks/Blocks.AspNetCore/"]
COPY ["Modules/EmailService/EmailService.Smtp/EmailService.Smtp.csproj","Modules/EmailService/EmailService.Smtp/"]
COPY ["BuildingBlocks/Blocks.Core/Blocks.Core.csproj","BuildingBlocks/Blocks.Core/"]
COPY ["BuildingBlocks/Blocks.Exceptions/Blocks.Exceptions.csproj","BuildingBlocks/Blocks.Exceptions/"]
COPY ["Modules/EmailService/EmailService.Contracts/EmailService.Contracts.csproj","Modules/EmailService/EmailService.Contracts/"]
COPY ["BuildingBlocks/Blocks.FastEndpoints/Blocks.FastEndpoints.csproj","BuildingBlocks/Blocks.FastEndpoints/"]
COPY ["services/Journals/Journals.Domain/Journals.Domain.csproj","services/Journals/Journals.Domain/"]
COPY ["BuildingBlocks/Blocks.Redis/Blocks.Redis.csproj","BuildingBlocks/Blocks.Redis/"]
COPY ["services/Journals/Journals.Persistence/Journals.Persistence.csproj","services/Journals/Journals.Persistence/"]
RUN dotnet restore "./services/Journals/Journals.Api/Journals.Api.csproj"
COPY . .
WORKDIR "/src/services/Journals/Journals.Api"
RUN dotnet build "./Journals.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Journals.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Journals.Api.dll"]