FROM node:20-alpine

WORKDIR /app

# Be resilient to flaky networks during dependency install — the default single
# retry fails the whole build on a transient ECONNRESET from the npm registry.
ENV npm_config_fetch_retries=5 \
    npm_config_fetch_retry_mintimeout=20000 \
    npm_config_fetch_retry_maxtimeout=120000 \
    npm_config_fetch_timeout=600000

# Copy the manifest *and* lockfile first so the install layer caches across
# source changes. `npm ci` is faster and more deterministic than `npm install`:
# it parallel-fetches straight from the lockfile with no resolution step.
COPY package.json package-lock.json ./
RUN npm ci

COPY . .

ARG VITE_API_TARGET=http://localhost:8081
ENV VITE_API_TARGET=$VITE_API_TARGET

EXPOSE 3000

CMD ["npm", "run", "dev", "--", "--host", "0.0.0.0"]