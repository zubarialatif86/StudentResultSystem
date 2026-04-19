# Step 1: Use .NET 8 SDK to build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy everything and restore/build
COPY . .
RUN dotnet publish -c Release -o out

# Step 2: Use .NET 8 Runtime to run the app
FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /app/out .

# Run the application
ENTRYPOINT ["dotnet", "StudentResultSystem.dll"]