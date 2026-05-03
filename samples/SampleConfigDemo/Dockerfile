ARG PORT=5672
ARG DASHBOARD_PORT=15672

FROM node:24-alpine AS dashboard
WORKDIR /src/AlmostServiceBus.Dashboard
COPY src/AlmostServiceBus.Dashboard/package.json src/AlmostServiceBus.Dashboard/package-lock.json* ./
RUN npm ci
COPY src/AlmostServiceBus.Dashboard/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine3.23 AS build
RUN apk add --no-cache git
WORKDIR /src

COPY Directory.Build.props ./
COPY src/Directory.Build.props src/
COPY AlmostServiceBus.sln ./
COPY src/AlmostServiceBus.Core/AlmostServiceBus.Core.csproj src/AlmostServiceBus.Core/
COPY src/AlmostServiceBus.Host/AlmostServiceBus.Host.csproj src/AlmostServiceBus.Host/
RUN  dotnet restore src/AlmostServiceBus.Host/AlmostServiceBus.Host.csproj

COPY src/AlmostServiceBus.Core/ src/AlmostServiceBus.Core/
COPY src/AlmostServiceBus.Host/ src/AlmostServiceBus.Host/
COPY --from=dashboard /src/AlmostServiceBus.Host/wwwroot/ src/AlmostServiceBus.Host/wwwroot/
RUN dotnet publish src/AlmostServiceBus.Host/AlmostServiceBus.Host.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine3.23
ARG PORT=5672
ARG DASHBOARD_PORT=15672
ENV PORT=${PORT}
ENV DASHBOARD_PORT=${DASHBOARD_PORT}
RUN apk add --no-cache curl
WORKDIR /
COPY --from=build /app ./
RUN mkdir -p /ServiceBus_Emulator/ConfigFiles

EXPOSE ${PORT} ${DASHBOARD_PORT}

ENTRYPOINT ["sh", "-c", "dotnet AlmostServiceBus.Host.dll --Port $PORT --DashboardPort $DASHBOARD_PORT"]
