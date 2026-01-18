# ----------------------------------------
# Build stage
# ----------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["PrometheusDemo.csproj", "./"]
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# ----------------------------------------
# Runtime stage
# ----------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# ✅ Explicitly tell ASP.NET which port to listen on
ENV ASPNETCORE_URLS=http://+:8090

EXPOSE 8090

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PrometheusDemo.dll"]
