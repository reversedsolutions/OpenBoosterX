:: Получаем имя текущего вошедшего пользователя
for /f "skip=1 tokens=*" %%a in ('wmic computersystem get username') do if not defined LOGGED_USER set LOGGED_USER=%%a

:: Извлекаем имя пользователя без домена
for /f "tokens=2 delims=\" %%a in ("%LOGGED_USER%") do set USERNAME=%%a

:: Получаем SID пользователя
for /f "skip=1 tokens=*" %%a in ('wmic useraccount where name^="%USERNAME%" get sid') do if not defined SID set SID=%%a

:: Убираем лишние пробелы из SID
for /f "tokens=*" %%a in ("%SID%") do set SID=%%a

:: Проверяем, требуется ли пароль
for /f "tokens=2" %%a in ('net user %USERNAME% ^| find "Password required"') do set PASSREQ=%%a

:: Определяем значение ключа на основе наличия пароля
if "%PASSREQ%"=="Yes" (set VALUE=True) else (set VALUE=False)

:: Убеждаемся, что путь в реестре существует
reg add "HKEY_CURRENT_USER\Software\BoosterX" /f >nul

:: Устанавливаем ключ IsPasswordProtected
reg add "HKEY_CURRENT_USER\Software\BoosterX" /v IsPasswordProtected /t REG_SZ /d %VALUE% /f >nul