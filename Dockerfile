# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 1. Copy project files first for caching
# These paths match your folder structure: LewareTest/LewareTest.csproj
COPY LewareTest.slnx .
COPY LewareTest/LewareTest/LewareTest.csproj LewareTest/LewareTest/
COPY LewareTest/LewareTest.Client/LewareTest.Client.csproj LewareTest/LewareTest.Client/

# Restore dependencies
RUN dotnet restore LewareTest.slnx

# 2. Copy the rest of the source code
COPY . .

# 3. Move into the nested directory where the .csproj lives
# Based on your sidebar: /src -> /LewareTest -> /LewareTest.csproj
WORKDIR /src/LewareTest/LewareTest

# Publish the application
# We use the explicit project name to avoid MSB1003/MSB1009 errors
RUN dotnet publish LewareTest.csproj -c Release -o /app/published_output

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# Copy the published output from the build stage
COPY --from=build /app/published_output .

# Create directory for Data Protection keys
RUN mkdir -p /app/keys && chmod 777 /app/keys

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "LewareTest.dll"]