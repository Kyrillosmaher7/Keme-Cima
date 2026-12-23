# syntax=docker/dockerfile:1

# ---- build the React app ----------------------------------------------------------------------------------------
FROM node:22-alpine AS build
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci --no-audit --no-fund
COPY . .
RUN npm run build

# ---- serve it with nginx (non-root, port 8080) ------------------------------------------------------------------
FROM nginxinc/nginx-unprivileged:1.27-alpine
USER root
COPY --from=build /app/dist /usr/share/nginx/html
COPY docker/nginx.conf.template /etc/nginx/templates/default.conf.template
COPY docker/proxy.inc.template  /etc/nginx/templates/proxy.inc.template
COPY docker/security.conf       /etc/nginx/snippets/security.conf
COPY docker/15-resolver.sh      /docker-entrypoint.d/15-resolver.sh
COPY docker/40-env-config.sh    /docker-entrypoint.d/40-env-config.sh
RUN chmod +x /docker-entrypoint.d/15-resolver.sh /docker-entrypoint.d/40-env-config.sh \
 && chown -R nginx:nginx /usr/share/nginx/html /etc/nginx/conf.d
USER nginx

# Defaults (override with -e / the Kubernetes ConfigMap)
ENV API_UPSTREAM="http://eyescene-api:8080" \
    API_UPSTREAM_HOST="eyescene-api" \
    API_RESOLVER="auto" \
    API_ASSET_REGEX="^/(images|uploads|files)/" \
    API_RATE_LIMIT="10r/s" API_BURST="30" \
    AUTH_RATE_LIMIT="30r/m" AUTH_BURST="10" \
    TUT_RATE_LIMIT="20r/m" TUT_BURST="5" \
    TRUSTED_PROXY_CIDR="10.0.0.0/8" \
    VITE_API_HOST="" VITE_API_PREFIX="EyeSceneAPI" VITE_FACEBOOK_APP_ID="" \
    NGINX_ENVSUBST_FILTER="^(API|AUTH|TUT|TRUSTED)_"

EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=3s CMD wget -qO- http://127.0.0.1:8080/healthz || exit 1
