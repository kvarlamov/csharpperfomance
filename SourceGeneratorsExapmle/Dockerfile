FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["SourceGeneratorsExapmle/SourceGeneratorsExapmle.csproj", "SourceGeneratorsExapmle/"]
RUN dotnet restore "SourceGeneratorsExapmle/SourceGeneratorsExapmle.csproj"
COPY . .
WORKDIR "/src/SourceGeneratorsExapmle"
RUN dotnet build "SourceGeneratorsExapmle.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SourceGeneratorsExapmle.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SourceGeneratorsExapmle.dll"]
