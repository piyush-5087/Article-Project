# 1) Setup Container
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# 2) Restore & Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
ARG APP_NAME
ARG PROJECT_PATH

WORKDIR /src
COPY . .
RUN dotnet restore "${PROJECT_PATH}/${APP_NAME}.csproj"
RUN dotnet publish "${PROJECT_PATH}/${APP_NAME}.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# 3) Run
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .

ARG APP_NAME
ENV APP_NAME=${APP_NAME}
ENTRYPOINT ["sh", "-c", "exec dotnet /app/${APP_NAME}.dll"]