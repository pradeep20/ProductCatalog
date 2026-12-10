FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["src/Product.Api/Product.Api.csproj", "src/Product.Api/"]
COPY ["src/Product.Application/Product.Application.csproj", "src/Product.Application/"]
COPY ["src/Product.Domain/Product.Domain.csproj", "src/Product.Domain/"]
COPY ["src/Product.Infrastructure/Product.Infrastructure.csproj", "src/Product.Infrastructure/"]
RUN dotnet restore "src/Product.Api/Product.Api.csproj"

COPY src/ src/
RUN dotnet publish "src/Product.Api/Product.Api.csproj" --configuration Release --no-restore --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Product.Api.dll"]
