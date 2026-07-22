FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 10000
ENV ASPNETCORE_URLS=http://+:10000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Biotecnologia.Api/Biotecnologia.API.csproj", "Biotecnologia.Api/"]
COPY ["Biotecnologia.Modelos/Biotecnologia.Modelos.csproj", "Biotecnologia.Modelos/"]
COPY ["Biotecnologia.ApiTest/Biotecnologia.ApiTest.csproj", "Biotecnologia.ApiTest/"]
RUN dotnet restore "Biotecnologia.Api/Biotecnologia.API.csproj"
COPY . .


WORKDIR "/src/Biotecnologia.Api"

RUN dotnet build "Biotecnologia.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Biotecnologia.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Biotecnologia.Api.dll"]