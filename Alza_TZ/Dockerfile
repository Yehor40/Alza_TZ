# 1. Use the SDK image to build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# 2. Copy the csproj from the project root (./) to the container's current dir
COPY ["Alza_TZ.csproj", "./"]
RUN dotnet restore "Alza_TZ.csproj"

# 3. Copy everything else from the local project folder to the container
COPY . .

# 4. Build the project (Notice we use the current directory '.', not a path)
RUN dotnet build "Alza_TZ.csproj" -c $BUILD_CONFIGURATION -o /app/build

# 5. Publish
FROM build AS publish
RUN dotnet publish "Alza_TZ.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# 6. Final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Alza_TZ.dll"]
