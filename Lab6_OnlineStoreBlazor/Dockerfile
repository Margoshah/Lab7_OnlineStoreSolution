# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Lab6_OnlineStoreBlazor/Lab6_OnlineStoreBlazor.csproj", "Lab6_OnlineStoreBlazor/"]
RUN dotnet restore "Lab6_OnlineStoreBlazor/Lab6_OnlineStoreBlazor.csproj"

COPY Lab6_OnlineStoreBlazor/ Lab6_OnlineStoreBlazor/
WORKDIR /src/Lab6_OnlineStoreBlazor
RUN dotnet publish "Lab6_OnlineStoreBlazor.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Lab6_OnlineStoreBlazor.dll"]
