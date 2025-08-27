# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 🧪 NuGet.Config for Nexus/private feeds
COPY NuGet.Config ./

# 📦 Copy project files for restore
COPY ["src/Jahesh.SmartWallet.Api/Jahesh.SmartWallet.Api.csproj", "src/Jahesh.SmartWallet.Api/"]
COPY ["src/Jahesh.SmartWallet.Application/Jahesh.SmartWallet.Application.csproj", "src/Jahesh.SmartWallet.Application/"]
COPY ["src/Jahesh.SmartWallet.Domain/Jahesh.SmartWallet.Domain.csproj", "src/Jahesh.SmartWallet.Domain/"]
COPY ["src/Jahesh.SmartWallet.Infrastructure/Jahesh.SmartWallet.Infrastructure.csproj", "src/Jahesh.SmartWallet.Infrastructure/"]
COPY ["src/Jahesh.SmartWallet.Persistence/Jahesh.SmartWallet.Persistence.csproj", "src/Jahesh.SmartWallet.Persistence/"]

# 🔁 Restore dependencies
RUN dotnet restore "src/Jahesh.SmartWallet.Api/Jahesh.SmartWallet.Api.csproj"

# 🧱 Build and publish
COPY . .
WORKDIR "/src/src/Jahesh.SmartWallet.Api"
RUN dotnet publish -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# 🟢 Set environment explicitly if needed
ENV ASPNETCORE_ENVIRONMENT=Development

# ✅ Expose port 80 for container (host mapped via docker-compose)
EXPOSE 80

ENTRYPOINT ["dotnet", "Jahesh.SmartWallet.Api.dll"]
