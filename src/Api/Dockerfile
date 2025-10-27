FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base

WORKDIR /app


FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build

WORKDIR /src

COPY ["Api/Api.csproj", "Api/"]

COPY ["Shared/Shared.csproj", "Shared/"]

RUN dotnet restore "Api/Api.csproj"

COPY . .

WORKDIR "/src/Api"

RUN dotnet publish "Api.csproj" -c Release -o /app/publish


FROM base AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Api.dll"]
