# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Lab5_OnlineStoreApi/Lab5_OnlineStoreApi.csproj", "Lab5_OnlineStoreApi/"]
RUN dotnet restore "Lab5_OnlineStoreApi/Lab5_OnlineStoreApi.csproj"

COPY Lab5_OnlineStoreApi/ Lab5_OnlineStoreApi/
WORKDIR /src/Lab5_OnlineStoreApi
RUN dotnet publish "Lab5_OnlineStoreApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

RUN mkdir -p /app/data
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Lab5_OnlineStoreApi.dll"]
