FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/CleanAuth.API/CleanAuth.API.csproj", "src/CleanAuth.API/"]
COPY ["src/CleanAuth.Application/CleanAuth.Application.csproj", "src/CleanAuth.Application/"]
COPY ["src/CleanAuth.Domain/CleanAuth.Domain.csproj", "src/CleanAuth.Domain/"]
COPY ["src/CleanAuth.Infrastructure/CleanAuth.Infrastructure.csproj", "src/CleanAuth.Infrastructure/"]
RUN dotnet restore "src/CleanAuth.API/CleanAuth.API.csproj"
COPY . .
WORKDIR "/src/src/CleanAuth.API"
RUN dotnet build "CleanAuth.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CleanAuth.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CleanAuth.API.dll"]