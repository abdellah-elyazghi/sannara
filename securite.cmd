@echo off
rem Controles de securite de Sannara. A lancer avant chaque publication.
setlocal
cd /d "%~dp0"

echo.
echo [1/3] Failles connues dans les composants
dotnet restore --force -p:Securite=true
if errorlevel 1 goto echec

echo.
echo [2/3] Analyse de securite du code
dotnet build --no-restore --no-incremental -p:Securite=true
if errorlevel 1 goto echec

echo.
echo [3/3] Mots de passe oublies, attaques et autres tests
dotnet test --no-build
if errorlevel 1 goto echec

echo.
echo ==== SECURITE : TOUT EST BON ====
exit /b 0

:echec
echo.
echo ==== SECURITE : UN CONTROLE A ECHOUE, voir le message ci-dessus ====
exit /b 1
