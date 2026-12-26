# syntax=docker/dockerfile:1
# Builds the three hosts. Choose one: docker build -f deploy/Dockerfile --target api .
FROM mcr.microsoft.com/dotnet/sdk:10.0.400-alpine3.24 AS build
WORKDIR /source
COPY . .
RUN --mount=type=cache,target=/root/.nuget/packages \
    for host in Api Worker Admin; do \
      dotnet publish "src/Hosts/AlvorPay.$host" --configuration Release --output "/out/$host" \
        -p:UseAppHost=false || exit 1; \
    done

# The tag follows security updates of .NET 10, so rebuild regularly.
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine3.24 AS host
WORKDIR /app
# Npgsql would look for Kerberos libraries, which this image does not have.
ENV PGGSSENCMODE=disable
# An account without rights that the base image provides. The hosts listen on port 8080.
USER $APP_UID

FROM host AS web
HEALTHCHECK --interval=15s --timeout=5s --start-period=30s --retries=3 \
    CMD ["wget", "-q", "-O", "/dev/null", "http://127.0.0.1:8080/health/ready"]

FROM web AS api
COPY --from=build /out/Api .
ENTRYPOINT ["dotnet", "AlvorPay.Api.dll"]

FROM web AS worker
COPY --from=build /out/Worker .
ENTRYPOINT ["dotnet", "AlvorPay.Worker.dll"]

FROM host AS admin
COPY --from=build /out/Admin .
ENTRYPOINT ["dotnet", "AlvorPay.Admin.dll"]
