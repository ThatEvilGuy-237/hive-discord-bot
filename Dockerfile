FROM node:22-alpine AS panel
WORKDIR /src/panel
COPY panel/package.json panel/package-lock.json ./
COPY panel/vendor ./vendor
RUN npm ci --ignore-scripts
COPY panel/ ./
COPY bot/design.json bot/mark.svg /src/bot/
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS bot
WORKDIR /src
COPY . .
COPY --from=panel /src/panel/dist panel/dist
RUN dotnet publish bot --configuration Release --output /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=bot /app .
RUN mkdir /data && chown $APP_UID /data
USER $APP_UID
VOLUME /data
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=
ENTRYPOINT ["dotnet", "MyBot.dll", "--Http", "http://0.0.0.0:8080", "--Data", "/data"]
