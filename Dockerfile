FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Planner.csproj .
RUN dotnet restore Planner.csproj
COPY . .
RUN dotnet publish Planner.csproj -c Release --no-restore -p:UseAppHost=false -o /publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV HOME=/home/app \
    ASPNETCORE_HTTP_PORTS=8080 \
    Planner__AttachmentsPath=/var/lib/planner/attachments
RUN install -d -m 0700 -o app -g app /var/lib/planner/attachments /home/app/.aspnet/DataProtection-Keys
COPY --from=build /publish .
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "Planner.dll"]
