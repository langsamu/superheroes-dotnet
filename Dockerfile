FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig /src/
COPY Superheroes/Superheroes.csproj /src/Superheroes/
RUN dotnet restore /src/Superheroes

COPY Superheroes /src/Superheroes
RUN dotnet publish /src/Superheroes -o /app --no-restore -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled
WORKDIR /app
COPY --from=build /app .

ENTRYPOINT ["dotnet", "Superheroes.dll"]
