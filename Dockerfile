FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/EmbScheduler.Api/EmbScheduler.Api.csproj", "EmbScheduler.Api/"]
COPY ["src/EmbScheduler.Core/EmbScheduler.Core.csproj", "EmbScheduler.Core/"]
COPY ["src/EmbScheduler.Infrastructure/EmbScheduler.Infrastructure.csproj", "EmbScheduler.Infrastructure/"]
RUN dotnet restore "EmbScheduler.Api/EmbScheduler.Api.csproj"
COPY src/ .
WORKDIR "/src/EmbScheduler.Api"
RUN dotnet build "EmbScheduler.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EmbScheduler.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EmbScheduler.Api.dll"]
