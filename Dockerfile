FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Tanulo2/Tanulo2.ApiService.csproj Tanulo2/
COPY Tanulo2.Bll/Tanulo2.Bll.csproj Tanulo2.Bll/
COPY Tanulo2.Dal/Tanulo2.Dal.csproj Tanulo2.Dal/
COPY Tanulo2.ServiceDefaults/Tanulo2.ServiceDefaults.csproj Tanulo2.ServiceDefaults/
RUN dotnet restore Tanulo2/Tanulo2.ApiService.csproj

COPY . .
RUN dotnet publish Tanulo2/Tanulo2.ApiService.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Tanulo2.ApiService.dll"]
