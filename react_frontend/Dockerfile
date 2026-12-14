FROM node:22-alpine AS build
WORKDIR /app
COPY react_frontend/package*.json ./
RUN npm ci
COPY react_frontend/ .
RUN npm run build

FROM nginxinc/nginx-unprivileged:stable-alpine
COPY --from=build /app/dist /usr/share/nginx/html
COPY react_frontend/nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 8080