# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and project files
COPY LewareTest.slnx .
COPY LewareTest/LewareTest/*.csproj ./LewareTest/LewareTest/
COPY LewareTest/LewareTest.Client/*.csproj ./LewareTest/LewareTest.Client/

# Restore dependencies
RUN dotnet restore

# Copy remaining source
COPY . .

# Build and publish
WORKDIR /src/LewareTest/LewareTest
RUN dotnet publish -c Release -o /app --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

COPY --from=build /app .

EXPOSE 8080

ENTRYPOINT ["dotnet", "LewareTest.dll"]