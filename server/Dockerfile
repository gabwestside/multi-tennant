# Acesse https://aka.ms/customizecontainer para saber como personalizar seu contêiner de depuração e como o Visual Studio usa este Dockerfile para criar suas imagens para uma depuração mais rápida.

# Esta fase é usada durante a execução no VS no modo rápido (Padrão para a configuração de Depuração)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# Esta fase é usada para compilar o projeto de serviço
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copie os arquivos do projeto
COPY ["src/MarketMultiTenant.API/MarketMultiTenant.API.csproj", "src/MarketMultiTenant.API/"]
COPY ["src/MarketMultiTenant.Application/MarketMultiTenant.Application.csproj", "src/MarketMultiTenant.Application/"]
COPY ["src/MarketMultiTenant.Domain/MarketMultiTenant.Domain.csproj", "src/MarketMultiTenant.Domain/"]
COPY ["src/MarketMultiTenant.Infrastructure/MarketMultiTenant.Infrastructure.csproj", "src/MarketMultiTenant.Infrastructure/"]

# Restaure as dependências
RUN dotnet restore "src/MarketMultiTenant.API/MarketMultiTenant.API.csproj"

# Copie todo o resto
COPY . .

# Construa a aplicação
WORKDIR "/src/src/MarketMultiTenant.API"
RUN dotnet build "MarketMultiTenant.API.csproj" -c Release -o /app/build

# Esta fase é usada para publicar o projeto de serviço a ser copiado para a fase final
FROM build AS publish
RUN dotnet publish "MarketMultiTenant.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Esta fase é usada na produção ou quando executada no VS no modo normal (padrão quando não está usando a configuração de Depuração)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Definir variável de ambiente para usar appsettings.Container.json
ENV ASPNETCORE_ENVIRONMENT=Container

ENTRYPOINT ["dotnet", "MarketMultiTenant.API.dll"]