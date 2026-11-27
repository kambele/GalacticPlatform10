#!/bin/sh
cd "/root/Platform/" &&
sudo git reset --hard && 
sudo git pull origin main && 
cd "/root/Platform/ThePlatformCore/ThePlatformCore" 
sudo dotnet publish "/root/Platform/ThePlatformCore/ThePlatformCore/" --configuration Debug && 
sudo rm -r "/var/www/html/app/publish/" && 
sudo cp -r "/root/Platform/ThePlatformCore/ThePlatformCore/bin/Debug/net7.0/publish/" "/var/www/html/app/" && 
sudo cp -r "/root/Platform/ThePlatformCore/ThePlatformCore/bin/Debug/net7.0/BSAB_Regulat.dll" "/var/www/html/app/publish/" &&
sudo cp -r "/var/www/html/app/appsettings.json" "/var/www/html/app/publish/" && 
sudo cp -r "/var/www/html/app/ThePlatformCore.dll.config" "/var/www/html/app/publish/" && 
sudo cp -r "/var/www/html/app/web.config" "/var/www/html/app/publish/" && 
sudo chmod -R a+rwx "/var/www/html/app/publish/wwwroot/Imports/"
sudo chmod -R a+rwx "/var/www/html/app/publish/wwwroot/Temp/"
sudo systemctl restart webnixservicefile.service 
