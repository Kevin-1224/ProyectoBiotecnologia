#!/bin/bash
# Iniciar la API en segundo plano en el puerto 5051
cd /app/api
export ASPNETCORE_URLS="http://*:5051"
dotnet Biotecnologia.API.dll &

# Iniciar la aplicacion MVC en segundo plano en el puerto 5052
cd /app/mvc
export ASPNETCORE_URLS="http://*:5052"
export API_BASE_URL="http://127.0.0.1:5051/api/"
dotnet Biotecnologia.MVC.dll &

# Iniciar Nginx en primer plano
echo "Iniciando Nginx en el puerto 8000..."
nginx -g 'daemon off;'
