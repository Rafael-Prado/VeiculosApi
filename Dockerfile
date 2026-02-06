# Build + Publish
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY VeiculosApi.sln ./
COPY src ./src

RUN dotnet restore ./VeiculosApi.sln
RUN dotnet publish ./src/VeiculosApi.WebApi/VeiculosApi.WebApi.csproj -c Release -o /app/publish

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "VeiculosApi.WebApi.dll"]
