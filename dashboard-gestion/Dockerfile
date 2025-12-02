# Etapa 1: Construir la aplicación con Vite
FROM node:18-alpine AS build
WORKDIR /app
COPY package*.json ./
RUN npm install
COPY . .
RUN npm run build   # Vite genera /app/dist

# Etapa 2: Servir la aplicación con Nginx
FROM nginx:stable-alpine

# Copiar los archivos generados por Vite al directorio de nginx
COPY --from=build /app/dist /usr/share/nginx/html

# Exponer el puerto 81 para que coincida con tu Service
EXPOSE 81

# Mantener nginx corriendo
CMD ["nginx", "-g", "daemon off;"]