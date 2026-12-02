# Etapa 1: build. O SDK completo compila e publica.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ClinicaVida.Web/*.csproj ClinicaVida.Web/
RUN dotnet restore ClinicaVida.Web/ClinicaVida.Web.csproj
COPY . .
RUN dotnet publish ClinicaVida.Web/ClinicaVida.Web.csproj -c Release -o /app/publish

# Etapa 2: runtime. Só o necessário para executar.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "ClinicaVida.Web.dll"]
