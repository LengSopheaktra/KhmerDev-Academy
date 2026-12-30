@echo off
title V.Y-Cafe Full-Stack POS Launcher (MongoDB + C# + Angular)
echo ========================================================
echo   Starting C# Backend API (http://localhost:5155)
echo   Starting Angular POS UI (http://localhost:4200)
echo ========================================================
start "C# Backend API (MongoDB)" cmd /k "cd /d C:\Users\Leng Sopheaktra\Downloads\FullStack_POS_Local\BackendApi && dotnet run"
timeout /t 4 >nul
start "Angular POS Frontend" cmd /k "cd /d C:\Users\Leng Sopheaktra\Downloads\FullStack_POS_Local\FrontendAngular && npx ng serve -o"
