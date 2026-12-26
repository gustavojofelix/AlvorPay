# syntax=docker/dockerfile:1
# Builds the four web applications. Choose one:
#   docker build -f deploy/web.Dockerfile --target merchant-portal .
FROM --platform=$BUILDPLATFORM node:24-alpine3.24 AS build
WORKDIR /source
ENV NX_DAEMON=false NX_NO_CLOUD=true
COPY src/frontend/alvorpay/package.json src/frontend/alvorpay/package-lock.json ./
RUN --mount=type=cache,target=/root/.npm npm ci --no-audit --no-fund
COPY src/frontend/alvorpay .
RUN npm run build -- --parallel=2

# The tag follows security updates, so rebuild regularly. It runs without root rights, on port 8080.
FROM nginxinc/nginx-unprivileged:1.30-alpine AS web
COPY deploy/web/nginx.conf /etc/nginx/nginx.conf
COPY deploy/web/site.conf.template /etc/nginx/templates/site.conf.template
# The only writable place is /tmp.
ENV NGINX_ENVSUBST_OUTPUT_DIR=/tmp \
    NGINX_ENVSUBST_FILTER='^(API_URL|API_PATHS|TRUSTED_PROXY)$' \
    API_URL=http://api:8080 \
    TRUSTED_PROXY=127.0.0.1/32
HEALTHCHECK --interval=15s --timeout=5s --start-period=10s --retries=3 \
    CMD ["wget", "-q", "-O", "/dev/null", "http://127.0.0.1:8080/healthz"]

# Each application reaches only the parts of the API that it uses.
FROM web AS merchant-portal
ENV API_PATHS='^/api/v1/(auth|portal)/|^/api/v1/environment$'
COPY --from=build /source/dist/apps/merchant-portal/browser /usr/share/nginx/html

FROM web AS developer-portal
ENV API_PATHS='^/api/v1/(auth|portal)/|^/api/v1/environment$'
COPY --from=build /source/dist/apps/developer-portal/browser /usr/share/nginx/html

FROM web AS admin-portal
ENV API_PATHS='^/api/v1/(auth|portal|admin)/|^/api/v1/environment$'
COPY --from=build /source/dist/apps/admin-portal/browser /usr/share/nginx/html

FROM web AS checkout
ENV API_PATHS='^/api/v1/checkout/|^/api/v1/environment$'
COPY --from=build /source/dist/apps/checkout/browser /usr/share/nginx/html
