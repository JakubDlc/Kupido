FROM mcr.microsoft.com/dotnet/sdk:10.0.401-alpine3.23@sha256:3f9c03432d664163a90d20e3ed0a3784d0aa82c1b9cbd1a7dd4609fede95669e AS build
WORKDIR /src
COPY Kupido.Api/Kupido.Api.csproj Kupido.Api/
RUN dotnet restore Kupido.Api/Kupido.Api.csproj
COPY Kupido.Api/ Kupido.Api/
RUN dotnet publish Kupido.Api/Kupido.Api.csproj --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0.12-alpine3.23@sha256:23c1e50c547546cb1192b84369ecfc6fa227cb447b17fee57456bd178962c213
WORKDIR /app
COPY --from=build /app .
RUN mkdir -p /app/uploads && chown app:app /app/uploads
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "Kupido.Api.dll"]
