FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY Api.GFit_Web/Api.GFit_Web.csproj Api.GFit_Web/
COPY ClassLibrary.Domain/ClassLibrary.Domain.csproj ClassLibrary.Domain/
COPY ClassLibrary.Repository/ClassLibrary.Repository.csproj ClassLibrary.Repository/

RUN dotnet restore Api.GFit_Web/Api.GFit_Web.csproj

COPY . .

WORKDIR /src/Api.GFit_Web
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish .


COPY Api.GFit_Web/Certificate/STAR_gdinexus_com.pfx /https/STAR_gdinexus_com.pfx

#COPY Api.CartOperations/Certificate/STAR_gdinexus_com.crt /usr/local/share/ca-certificates/

#COPY Api.CartOperations/mlHmsIntent.zip ./mlHmsIntent.zip

#COPY Api.CartOperations/MLModel/mlHmsIntent.zip ./MLModel/mlHmsIntent.zip

#COPY Api.CartOperations/wwwroot /app/wwwroot


# Install CA certs & curl, and trust your .crt
RUN apt-get update && \
    apt-get install -y curl ca-certificates && \
    update-ca-certificates

#RUN apt-get update && apt-get install -y curl

EXPOSE 80
EXPOSE 443

ENTRYPOINT ["dotnet", "Api.GFit_Web.dll"]
