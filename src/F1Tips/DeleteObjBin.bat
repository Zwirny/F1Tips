@echo off
setlocal

echo Cleaning bin and obj folders...
echo.

REM Delete all bin folders recursively
echo Deleting bin folders...
for /d /r %%i in (bin) do (
    if exist "%%i" (
        echo Deleting: %%i
        rmdir /s /q "%%i"
    )
)

echo.
REM Delete all obj folders recursively  
echo Deleting obj folders...
for /d /r %%i in (obj) do (
    if exist "%%i" (
        echo Deleting: %%i
        rmdir /s /q "%%i"
    )
)

echo.
echo Cleanup completed!
pause