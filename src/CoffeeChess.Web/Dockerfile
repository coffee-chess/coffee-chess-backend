FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /repo
COPY Directory.Build.props ./
COPY src/Directory.Build.props src/
COPY .editorconfig .
COPY analyzers/ analyzers/
COPY Directory.Packages.props ./
COPY ["src/CoffeeChess.Web/CoffeeChess.Web.csproj", "src/CoffeeChess.Web/"]
COPY ["src/CoffeeChess.Domain/CoffeeChess.Domain.csproj", "src/CoffeeChess.Domain/"]
COPY ["src/CoffeeChess.Infrastructure/CoffeeChess.Infrastructure.csproj", "src/CoffeeChess.Infrastructure/"]
COPY ["src/CoffeeChess.Application/CoffeeChess.Application.csproj", "src/CoffeeChess.Application/"]
RUN dotnet restore "src/CoffeeChess.Web/CoffeeChess.Web.csproj"
COPY src/ src/
WORKDIR "/repo/src/CoffeeChess.Web"
RUN dotnet build "./CoffeeChess.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./CoffeeChess.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CoffeeChess.Web.dll"]