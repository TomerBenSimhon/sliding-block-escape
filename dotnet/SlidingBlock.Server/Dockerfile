# Stage 1: build, with the full .NET SDK.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Only what the server needs, at the same paths as in the repo,
# so the relative paths in the csproj files (../../content, ../../Assets) still work.
COPY Assets/_Project/Core/ Assets/_Project/Core/
COPY content/ content/
COPY dotnet/SlidingBlock.Core/ dotnet/SlidingBlock.Core/
COPY dotnet/SlidingBlock.Server/ dotnet/SlidingBlock.Server/

RUN dotnet publish dotnet/SlidingBlock.Server -c Release -o /app

# Stage 2: run, with only the ASP.NET runtime. Listens on port 8080.
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "SlidingBlock.Server.dll"]
