FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ChannelsSandbox1/ChannelsSandbox1.csproj", "ChannelsSandbox1/"]
RUN dotnet restore "ChannelsSandbox1/ChannelsSandbox1.csproj"
COPY . .
WORKDIR "/src/ChannelsSandbox1"
RUN dotnet build "ChannelsSandbox1.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ChannelsSandbox1.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ChannelsSandbox1.dll"]
