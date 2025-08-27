@echo off
REM ==========================================
REM Sobe os containers e espera o Postgres ficar healthy
REM ==========================================

set COMPOSE_PROJECT_NAME=ambevdev
set DB_CONTAINER=ambev_developer_evaluation_database
set WEB_CONTAINER=ambev_developer_evaluation_webapi

echo Rodando docker compose...
docker compose up -d --build
IF %ERRORLEVEL% NEQ 0 (
    echo ❌ Erro ao executar docker compose.
    pause
    exit /b %ERRORLEVEL%
)

echo Aguardando Postgres ficar healthy...
set /a TIMEOUT_SECS=120
set /a ELAPSED=0

:WAIT_HEALTH
FOR /F "usebackq tokens=*" %%H IN (`docker inspect -f "{{.State.Health.Status}}" %DB_CONTAINER% 2^>NUL`) DO (
    set STATUS=%%H
)

if "%STATUS%"=="healthy" (
    echo ✅ Postgres esta healthy.
    goto MIGRATE
)

if %ELAPSED% GEQ %TIMEOUT_SECS% (
    echo ❌ Timeout esperando healthcheck do Postgres.
    echo --- Logs do Postgres ---
    docker logs --tail 200 %DB_CONTAINER%
    echo ------------------------
    pause
    exit /b 1
)

REM espera 3s e tenta de novo
timeout /t 3 /nobreak >NUL
set /a ELAPSED=%ELAPSED%+3
goto WAIT_HEALTH

:MIGRATE
echo Aplicando migrations via WebApi (startup aplicara automaticamente)...
REM Opcional: se quiser rodar migrations pel CLI/PMC, chame aqui.
REM dotnet ef database update ... (se rodar fora do container)
echo ✅ Containers iniciados e banco pronto!
echo Para verificar o status, execute: docker ps
pause
