FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/OrderService/", "src/OrderService/"]
RUN dotnet restore "src/OrderService/OrderService.Api/OrderService.Api.csproj"
RUN dotnet publish "src/OrderService/OrderService.Api/OrderService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "OrderService.Api.dll"]
