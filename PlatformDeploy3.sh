#!/bin/bash
set -e

APP_SOURCE="/root/Platform/ApiLayerApp/ApiLayerApp"
APP_PROJECT="$APP_SOURCE/ApiLayerApp.csproj"
APP_TARGET="/var/www/html/api/publish"
SERVICE_NAME="ApiService.service"

echo "Stopping service..."
sudo systemctl stop "$SERVICE_NAME" || true

echo "Ensuring target directory exists..."
sudo mkdir -p "$APP_TARGET"

echo "Publishing application..."
cd "$APP_SOURCE"
cd "/root/Platform/" &&
sudo git reset --hard && 
sudo git pull origin main
cd "$APP_SOURCE"
sudo dotnet publish "$APP_PROJECT" -c Release -o "$APP_TARGET"

echo "Setting permissions..."
sudo chown -R www-data:www-data /var/www/html/api
sudo chmod -R 755 /var/www/html/api

echo "Starting service..."
sudo systemctl start "$SERVICE_NAME"

echo "Checking status..."
sudo systemctl status "$SERVICE_NAME" --no-pager

echo "Deployment completed successfully."