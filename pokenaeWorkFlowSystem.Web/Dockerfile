FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["pokenaeworkflowsystemWorkFlowSystem.Web/pokenaeworkflowsystemWorkFlowSystem.Web.csproj", "pokenaeworkflowsystemWorkFlowSystem.Web/"]
RUN dotnet restore "./pokenaeworkflowsystemWorkFlowSystem.Web/pokenaeworkflowsystemWorkFlowSystem.Web.csproj"
COPY . .
WORKDIR "/src/pokenaeworkflowsystemWorkFlowSystem.Web"
RUN dotnet build "./pokenaeworkflowsystemWorkFlowSystem.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./pokenaeworkflowsystemWorkFlowSystem.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS runtime
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "pokenaeworkflowsystemWorkFlowSystem.Web.dll"]
