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
COPY ["Services/Submission/Submission.API/Submission.API.csproj","Services/Submission/Submission.API/"]
COPY ["BuildingBlocks/Articles.Security/Articles.Security.csproj","BuildingBlocks/Articles.Security/"]
COPY ["BuildingBlocks/Article.Abstractions/Articles.Abstractions.csproj","BuildingBlocks/Article.Abstractions/"]
COPY ["BuildingBlocks/Blocks.Domain/Blocks.Domain.csproj","BuildingBlocks/Blocks.Domain/"]
COPY ["BuildingBlocks/Blocks.AspNetCore/Blocks.AspNetCore.csproj","BuildingBlocks/Blocks.AspNetCore/"]
COPY ["Modules/EmailService/EmailService.Smtp/EmailService.Smtp.csproj","Modules/EmailService/EmailService.Smtp/"]
COPY ["BuildingBlocks/Blocks.Core/Blocks.Core.csproj","BuildingBlocks/Blocks.Core/"]
COPY ["BuildingBlocks/Blocks.Exceptions/Blocks.Exceptions.csproj","BuildingBlocks/Blocks.Exceptions/"]
COPY ["Modules/EmailService/EmailService.Contracts/EmailService.Contracts.csproj","Modules/EmailService/EmailService.Contracts/"]
COPY ["Modules/FileStorage/FileStorage.MongoGridFS/FileStorage.MongoGridFS.csproj","Modules/FileStorage/FileStorage.MongoGridFS/"]
COPY ["Modules/FileStorage/FileStorage.Contracts/FileStorage.Contracts.csproj","Modules/FileStorage/FileStorage.Contracts/"]
COPY ["Services/Submission/Submission.Application/Submission.Application.csproj","Services/Submission/Submission.Application/"]
COPY ["BuildingBlocks/Articles.Grpc.Contracts/Articles.Grpc.Contracts.csproj","BuildingBlocks/Articles.Grpc.Contracts/"]
COPY ["BuildingBlocks/Articles.IntegrationEvents.Contracts/Articles.IntegrationEvents.Contracts.csproj","BuildingBlocks/Articles.IntegrationEvents.Contracts/"]
COPY ["BuildingBlocks/Blocks.EntityFramework/Blocks.EntityFrameworkCore.csproj","BuildingBlocks/Blocks.EntityFramework/"]
COPY ["BuildingBlocks/Blocks.MediatR/Blocks.MediatR.csproj","BuildingBlocks/Blocks.MediatR/"]
COPY ["BuildingBlocks/Blocks.Http.Abstractions/Blocks.Http.Abstractions.csproj","BuildingBlocks/Blocks.Http.Abstractions/"]
COPY ["BuildingBlocks/Blocks.Messaging/Blocks.Messaging.csproj","BuildingBlocks/Blocks.Messaging/"]
COPY ["Services/Submission/Submission.Persistence/Submission.Persistence.csproj","Services/Submission/Submission.Persistence/"]
COPY ["Services/Submission/Submission.Domain/Submission.Domain.csproj","Services/Submission/Submission.Domain/"]
RUN dotnet restore "./Services/Submission/Submission.API/Submission.API.csproj"
COPY . .
WORKDIR "/src/Services/Submission/Submission.API"
RUN dotnet build "./Submission.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Submission.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Submission.API.dll"]