# Estágio de build
# Usa a imagem do SDK para compilar a aplicação
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["BackendERP.csproj", "."]
RUN dotnet restore "BackendERP.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet build "BackendERP.csproj" -c Release -o /app/build

# Estágio de publicação
# Publica a aplicação em um diretório para o estágio final
FROM build AS publish
RUN dotnet publish "BackendERP.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Estágio final (runtime)
# Usa uma imagem menor, que contém apenas o runtime necessário para executar a aplicação
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "BackendERP.dll"]