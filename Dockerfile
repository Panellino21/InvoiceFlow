FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/InvoiceFlow.API/InvoiceFlow.API.csproj", "src/InvoiceFlow.API/"]
COPY ["src/InvoiceFlow.Application/InvoiceFlow.Application.csproj", "src/InvoiceFlow.Application/"]
COPY ["src/InvoiceFlow.Domain/InvoiceFlow.Domain.csproj", "src/InvoiceFlow.Domain/"]
COPY ["src/InvoiceFlow.Infrastructure/InvoiceFlow.Infrastructure.csproj", "src/InvoiceFlow.Infrastructure/"]
RUN dotnet restore "src/InvoiceFlow.API/InvoiceFlow.API.csproj"
COPY . .
WORKDIR "/src/src/InvoiceFlow.API"
RUN dotnet build "InvoiceFlow.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "InvoiceFlow.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "InvoiceFlow.API.dll"]
