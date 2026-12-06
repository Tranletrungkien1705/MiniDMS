# MiniDMS — build-from-source (SQLite/Postgres) tối ưu RAM cho Render Free.
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
ENV DOTNET_GCServer=0 \
    DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1 \
    DOTNET_NOLOGO=1
COPY src/MiniDMS.Web/MiniDMS.Web.csproj src/MiniDMS.Web/
RUN dotnet restore src/MiniDMS.Web/MiniDMS.Web.csproj
COPY . .
RUN dotnet publish src/MiniDMS.Web/MiniDMS.Web.csproj -c Release -o /app/publish /p:UseAppHost=false /p:UseSharedCompilation=false /p:BuildInParallel=false /p:DebugType=none /p:DebugSymbols=false -m:1 /nr:false

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish ./
# Tối ưu cho Render Free (512 MB RAM, inotify limit thấp): Workstation GC + giới hạn heap 352 MB
ENV DOTNET_GCServer=0 \
    DOTNET_GCHeapHardLimit=0x16000000 \
    DOTNET_hostBuilder__reloadConfigOnChange=false
EXPOSE 8080
# App tự đọc $PORT (Render/Koyeb) hoặc 8080; SQLite/Postgres qua CONNECTION_STRING.
ENTRYPOINT ["dotnet", "MiniDMS.Web.dll"]
