FROM node:18 AS build

WORKDIR /app

COPY src/Frontend/package*.json ./

RUN npm install

COPY src/Frontend/ .

RUN npm run build


FROM nginx:alpine

COPY --from=build /app/dist /usr/share/nginx/html

CMD [ "nginx", "-g", "daemon off;" ]
