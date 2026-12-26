FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/InventoryService/", "src/InventoryService/"]
RUN dotnet restore "src/InventoryService/InventoryService.Api/InventoryService.Api.csproj"
RUN dotnet publish "src/InventoryService/InventoryService.Api/InventoryService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "InventoryService.Api.dll"]
