# === BASE IMAGE ===
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8000

# Instalar Nginx
RUN apt-get update && apt-get install -y nginx && apt-get clean

# Configurar Nginx
COPY nginx.conf /etc/nginx/nginx.conf

# === BUILD STAGE ===
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar proyectos y restaurar
COPY ["Biotecnologia.Api/Biotecnologia.API.csproj", "Biotecnologia.Api/"]
COPY ["Biotecnologia.MVC/Biotecnologia.MVC.csproj", "Biotecnologia.MVC/"]
COPY ["Biotecnologia.Modelos/Biotecnologia.Modelos.csproj", "Biotecnologia.Modelos/"]
COPY ["Biotecnologia.ApiConsumer/Biotecnologia.ApiConsumer.csproj", "Biotecnologia.ApiConsumer/"]
RUN dotnet restore "Biotecnologia.Api/Biotecnologia.API.csproj"
RUN dotnet restore "Biotecnologia.MVC/Biotecnologia.MVC.csproj"

COPY . .

# Construir y publicar API
WORKDIR "/src/Biotecnologia.Api"
RUN dotnet publish "Biotecnologia.API.csproj" -c Release -o /app/api_publish /p:UseAppHost=false

# Construir y publicar MVC
WORKDIR "/src/Biotecnologia.MVC"
RUN dotnet publish "Biotecnologia.MVC.csproj" -c Release -o /app/mvc_publish /p:UseAppHost=false

# === FINAL STAGE ===
FROM base AS final
WORKDIR /app

# Copiar artefactos publicados
COPY --from=build /app/api_publish /app/api
COPY --from=build /app/mvc_publish /app/mvc

# Copiar el script de inicio
COPY start.sh /app/start.sh
RUN chmod +x /app/start.sh

# Ejecutar el script al iniciar el contenedor
ENTRYPOINT ["/app/start.sh"]
