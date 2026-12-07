# ============================
# Stage 1: Tailwind CSS
# ============================

FROM node:22-bookworm-slim AS frontend

WORKDIR /src

COPY src/FlashyWorkbench.Web/ ./FlashyWorkbench.Web/

WORKDIR /src/FlashyWorkbench.Web

RUN npm ci

RUN npm run css:build


# ============================
# Stage 2: .NET build
# ============================

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY . .

COPY --from=frontend \
    /src/FlashyWorkbench.Web/wwwroot/ \
    /src/src/FlashyWorkbench.Web/wwwroot/

RUN dotnet restore \
    src/FlashyWorkbench.Web/FlashyWorkbench.Web.csproj

RUN dotnet publish \
    src/FlashyWorkbench.Web/FlashyWorkbench.Web.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false


# ============================
# Stage 3: Production runtime
# ============================

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production

ENV ASPNETCORE_HTTP_PORTS=10000

EXPOSE 10000

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "FlashyWorkbench.Web.dll"]