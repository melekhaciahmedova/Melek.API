FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY nuget.config /root/.nuget/NuGet/NuGet.Config
COPY . .
RUN dotnet restore "Melek.API.csproj"
RUN dotnet publish "Melek.API.csproj" -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /out .

ENTRYPOINT ["dotnet", "Melek.API.dll"]