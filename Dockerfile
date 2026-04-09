FROM node:22-slim AS css
WORKDIR /src
COPY package.json package-lock.json ./
RUN npm ci
COPY src/SixBee.App/wwwroot/css/app.css src/SixBee.App/wwwroot/css/
COPY src/SixBee.App/Views/ src/SixBee.App/Views/
RUN npx @tailwindcss/cli -i src/SixBee.App/wwwroot/css/app.css -o /out/site.css --minify

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY src/SixBee.App/SixBee.App.csproj src/SixBee.App/
RUN dotnet restore src/SixBee.App/SixBee.App.csproj
COPY src/ src/
COPY --from=css /out/site.css src/SixBee.App/wwwroot/css/site.css
RUN dotnet publish src/SixBee.App/SixBee.App.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "SixBee.App.dll"]
