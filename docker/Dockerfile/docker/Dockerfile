# Используем официальный образ .NET SDK для сборки
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# ARG для передачи GitHub токена (опционально, если пакеты доступны публично)
# Используйте: docker build --build-arg GITHUB_TOKEN=your_token
ARG GITHUB_TOKEN

# Копируем файлы конфигурации NuGet
COPY ["NuGet.config", "./"]
COPY ["Directory.Build.props", "./"]
COPY ["Directory.Packages.props", "./"]

# Создаем директорию для локальных пакетов и копируем их
RUN mkdir -p /local-packages
COPY ["local-packages/", "/local-packages/"]

# Добавляем локальный источник пакетов (если есть пакеты)
RUN if ls /local-packages/*.nupkg 1> /dev/null 2>&1; then \
    dotnet nuget add source /local-packages --name "local-packages" || true; \
    fi

# Если токен предоставлен, настраиваем аутентификацию для GitHub Packages
# ВАЖНО: Для GitHub Packages username должен быть вашим GitHub username, а не именем организации
# Но для организации можно использовать имя организации или любой username с токеном
RUN if [ -n "$GITHUB_TOKEN" ]; then \
    dotnet nuget remove source "github" 2>/dev/null || true; \
    dotnet nuget add source "https://nuget.pkg.github.com/WorkTrack-Team/index.json" \
      --name "github" \
      --username "WorkTrack-Team" \
      --password "$GITHUB_TOKEN" \
      --store-password-in-clear-text || true; \
    echo "GitHub Packages source configured" && \
    dotnet nuget list source || true; \
    fi

# Копируем файлы проекта для восстановления зависимостей
COPY ["src/Identity.Contracts/Identity.Contracts.csproj", "src/Identity.Contracts/"]
COPY ["src/Identity.Domain/Identity.Domain.csproj", "src/Identity.Domain/"]
COPY ["src/Identity.Application/Identity.Application.csproj", "src/Identity.Application/"]
COPY ["src/Identity.Infrastructure/Identity.Infrastructure.csproj", "src/Identity.Infrastructure/"]
COPY ["src/Identity.Api/Identity.Api.csproj", "src/Identity.Api/"]

# Восстанавливаем зависимости
# Сначала пробуем восстановить с локальными пакетами, затем с GitHub
# Используем --ignore-failed-sources чтобы продолжить даже если GitHub недоступен
RUN dotnet restore "src/Identity.Api/Identity.Api.csproj" \
    --verbosity detailed \
    --ignore-failed-sources \
    --source "/local-packages" \
    --source "https://nuget.pkg.github.com/WorkTrack-Team/index.json" \
    --source "https://api.nuget.org/v3/index.json" || \
    dotnet restore "src/Identity.Api/Identity.Api.csproj" \
    --verbosity minimal \
    --ignore-failed-sources

# Копируем весь исходный код
COPY . .

# Собираем приложение
WORKDIR "/src/src/Identity.Api"
# Игнорируем IDE0040 (Accessibility modifiers required) и CA1304 (Locale-dependent string) при сборке в Docker
RUN dotnet build "Identity.Api.csproj" -c Release -o /app/build /p:TreatWarningsAsErrors=false /nowarn:IDE0040,CA1304

# Публикуем приложение
FROM build AS publish
WORKDIR "/src/src/Identity.Api"
RUN dotnet publish "Identity.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false /p:TreatWarningsAsErrors=false /nowarn:IDE0040,CA1304

# Используем образ .NET Runtime для запуска
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Копируем опубликованное приложение
COPY --from=publish /app/publish .

# Устанавливаем переменные окружения
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Открываем порт
EXPOSE 8080

# Запускаем приложение
ENTRYPOINT ["dotnet", "Identity.Api.dll"]
