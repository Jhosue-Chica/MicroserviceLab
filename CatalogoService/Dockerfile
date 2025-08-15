# Etapa de compilación
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar el csproj y restaurar dependencias
COPY ["CatalogoService.csproj", "./"]
RUN dotnet restore "./CatalogoService.csproj"

# Copiar el resto del código y publicar
COPY . .
RUN dotnet publish "CatalogoService.csproj" -c Release -o /app/publish

# Etapa de ejecución
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Exponer la URL en el contenedor
ENV ASPNETCORE_URLS=http://+:80

# Copiar artefactos publicados
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "CatalogoService.dll"]
