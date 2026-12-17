#!/bin/sh
set -eu

publish=/var/www/html/app/publish
build=/root/GalacticPlatform10/GalacticPlatform/GalacticPlatform/bin/Debug/net9.0/publish
license_dir=/var/www/html/app/Licensing
license="$license_dir/license.json"

cd "/root/GalacticPlatform10/"
sudo git reset --hard
sudo git pull origin main
cd "/root/GalacticPlatform10/GalacticPlatform/GalacticPlatform"
sudo dotnet publish --configuration Debug

sudo install -d -m 0700 "$license_dir"
# Keep any renewal installed through the application. A publish bundle can seed a new server.
if sudo test -s "$publish/Licensing/license.json"; then
    sudo install -m 0600 "$publish/Licensing/license.json" "$license"
elif ! sudo test -s "$license" && sudo test -s "$build/Licensing/license.json"; then
    sudo install -m 0600 "$build/Licensing/license.json" "$license"
fi
if ! sudo test -s "$license"; then
    printf '%s\n' 'Place the signed license.json in /var/www/html/app/Licensing before the first deploy.' >&2
    exit 1
fi

if sudo test -d "$publish"; then
    sudo rm -r "$publish"
fi
sudo cp -r "$build" "$publish"
sudo cp "$build/../BSAB_RegulatGen.dll" "$publish/"
sudo cp /var/www/html/app2/appsettings.json /var/www/html/app2/GalacticPlatform.dll.config /var/www/html/app2/web.config "$publish/"
sudo chmod -R a+rwx "$publish/wwwroot/Imports/" "$publish/wwwroot/Temp/"
sudo install -d -o www-data -g www-data -m 0750 "$publish/Licensing"
sudo install -o www-data -g www-data -m 0640 "$license" "$publish/Licensing/license.json"
sudo -u www-data test -r "$publish/Licensing/license.json"
sudo systemctl restart webnixservicefile.service
