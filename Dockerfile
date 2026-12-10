FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY TaskManagement.Api/TaskManagement.Api.csproj TaskManagement.Api/

RUN dotnet restore TaskManagement.Api/TaskManagement.Api.csproj

COPY TaskManagement.Api/ TaskManagement.Api/

RUN dotnet publish TaskManagement.Api/TaskManagement.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

USER app

ENTRYPOINT ["dotnet", "TaskManagement.Api.dll"]