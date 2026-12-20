@echo off
set "OLLAMA=%LOCALAPPDATA%\Programs\Ollama\ollama.exe"

if not exist "%OLLAMA%" (
    echo Ollama kuruluyor...
    winget install -e --id Ollama.Ollama
)

if not exist "%OLLAMA%" (
    echo Ollama kurulamadi. https://ollama.com/download adresinden elle kurun.
    pause
    exit /b 1
)

"%OLLAMA%" list >nul 2>&1
if errorlevel 1 (
    start "Ollama" /min "%OLLAMA%" serve
    timeout /t 5 /nobreak >nul
)

echo Model indiriliyor (yaklasik 3,3 GB)...
"%OLLAMA%" pull gemma3:4b
if errorlevel 1 (
    echo Model indirilemedi. Internet baglantisini kontrol edip tekrar calistirin.
    pause
    exit /b 1
)

echo Kurulum tamam. Simdi Visual Studio'da F5 ile calistirabilirsiniz.
pause
