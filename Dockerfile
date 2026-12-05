FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Invoqs.csproj", "./"]
RUN dotnet restore "Invoqs.csproj"
COPY . .
# No separate build step: dotnet publish compiles on its own, and nothing ever
# consumed /app/build. Building twice doubled the compile time on the Linode box
# and pushed the deploy past the SSH action's timeout.

FROM build AS publish
RUN dotnet publish "Invoqs.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Invoqs.dll"]