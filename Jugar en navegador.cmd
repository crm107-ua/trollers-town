@echo off
cd /d "%~dp0"
py -3 scripts\web.py --open
if errorlevel 1 pause
