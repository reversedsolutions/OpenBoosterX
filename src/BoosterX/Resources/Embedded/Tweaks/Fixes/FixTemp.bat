set "TARGET=%SystemRoot%\Temp"
for /f "usebackq tokens=2 delims=," %%A in (`whoami /user /fo csv /nh`) do set "USERSID=%%~A"
takeown /f "%TARGET%" /r /d Y /a
icacls "%TARGET%" /inheritance:e /t /c
icacls "%TARGET%" /grant *S-1-5-32-544:(OI)(CI)F /t /c
icacls "%TARGET%" /grant *S-1-5-18:(OI)(CI)F /t /c
icacls "%TARGET%" /grant *%USERSID%:(OI)(CI)F /t /c
icacls "%TARGET%" /grant *S-1-5-11:(OI)(CI)F /t /c
