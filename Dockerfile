# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ArticlesAPI.Api/ArticlesAPI.Api.csproj", "ArticlesAPI.Api/"]
COPY ["ArticlesAPI.Infrastructure/ArticlesAPI.Infrastructure.csproj", "ArticlesAPI.Infrastructure/"]
COPY ["ArticlesAPI.Core/ArticlesAPI.Core.csproj", "ArticlesAPI.Core/"]
RUN dotnet restore "./ArticlesAPI.Api/ArticlesAPI.Api.csproj"
COPY . .
WORKDIR "/src/ArticlesAPI.Api"
RUN dotnet build "./ArticlesAPI.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ArticlesAPI.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ArticlesAPI.Api.dll"]
