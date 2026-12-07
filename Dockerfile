FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY . .

RUN dotnet restore ./src/ChangelogPublisher/ChangelogPublisher.csproj

RUN dotnet publish \
    ./src/ChangelogPublisher/ChangelogPublisher.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false \
    --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0

RUN apt-get update \
    && apt-get install -y --no-install-recommends \
       ca-certificates curl nodejs npm \
    && rm -rf /var/lib/apt/lists/*

RUN npm install -g @github/copilot

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "/app/ChangelogPublisher.dll"]
