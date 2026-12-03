#!/bin/sh
cd "/root/GalacticPlatform10/" &&
sudo git reset --hard && 
sudo git pull origin main && 
cd "/root/GalacticPlatform10/GalacticPlatform/GalacticPlatform" 
sudo dotnet publish "/root/GalacticPlatform10/GalacticPlatform/GalacticPlatform/" --configuration Debug && 
sudo rm -r "/var/www/html/app/publish/" && 
sudo cp -r "/root/GalacticPlatform10/GalacticPlatform/GalacticPlatform/bin/Debug/net9.0/publish/" "/var/www/html/app/" && 
sudo cp -r "/root/GalacticPlatform10/GalacticPlatform/GalacticPlatform/bin/Debug/net9.0/BSAB_RegulatGen.dll" "/var/www/html/app/publish/" &&
sudo cp -r "/var/www/html/app2/appsettings.json" "/var/www/html/app/publish/" && 
sudo cp -r "/var/www/html/app2/GalacticPlatform.dll.config" "/var/www/html/app/publish/" && 
sudo cp -r "/var/www/html/app2/web.config" "/var/www/html/app/publish/" && 
sudo chmod -R a+rwx "/var/www/html/app/publish/wwwroot/Imports/" &&
sudo chmod -R a+rwx "/var/www/html/app/publish/wwwroot/Temp/" &&
sudo install -d -o www-data -g www-data -m 0750 "/var/www/html/app/publish/Licensing/" &&
sudo -u www-data test -w "/var/www/html/app/publish/Licensing/" && echo "Writable"
sudo systemctl restart webnixservicefile.service 
