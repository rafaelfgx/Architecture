# DotNet
FROM mcr.microsoft.com/dotnet/sdk:11.0-alpine AS dotnet
WORKDIR /source
COPY source/global.json source/Directory.Build.props source/Directory.Packages.props ./
COPY source/Application/*.csproj Application/
COPY source/Database/*.csproj Database/
COPY source/Domain/*.csproj Domain/
COPY source/Model/*.csproj Model/
COPY source/Web/*.csproj Web/
RUN dotnet restore Web/Architecture.Web.csproj
COPY source .
RUN dotnet publish Web/Architecture.Web.csproj --configuration Release --no-restore --output /dist -p:DebugType=none

# Frontend
FROM node:alpine AS frontend
WORKDIR /frontend
COPY source/Web/Frontend/package.json source/Web/Frontend/.npmrc ./
RUN npm install --no-audit --no-fund
COPY source/Web/Frontend .
RUN npm run build

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:11.0-alpine
RUN apk add --no-cache icu-libs
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
WORKDIR /app
COPY --from=dotnet /dist .
COPY --from=frontend /frontend/dist/browser ./wwwroot
ENTRYPOINT ["dotnet", "Architecture.Web.dll"]
