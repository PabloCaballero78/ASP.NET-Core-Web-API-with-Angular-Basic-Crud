# ---- Etapa de compilación ----
FROM node:14-alpine AS build
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci || npm install
COPY . .
RUN npx ng build --prod

# ---- Etapa de ejecución ----
FROM nginx:1.25-alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/angular /usr/share/nginx/html
EXPOSE 80
