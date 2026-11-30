FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY HospitalApi/HospitalApi.csproj HospitalApi/
RUN dotnet restore HospitalApi/HospitalApi.csproj

COPY HospitalApi/ HospitalApi/
RUN dotnet publish HospitalApi/HospitalApi.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "HospitalApi.dll"]
