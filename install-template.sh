#!/bin/bash

# Bash script to install the template
echo -e "\033[32mInstalling Clean Architecture JWT Authentication Template...\033[0m"

# Uninstall existing template if it exists
echo -e "\033[33mRemoving existing template if installed...\033[0m"
dotnet new uninstall CleanAuth.Template 2>/dev/null

# Install the template
echo -e "\033[33mInstalling template...\033[0m"
dotnet new install ./AuthTemplate

echo -e "\033[32mTemplate installed successfully!\033[0m"
echo ""
echo -e "\033[36mUsage:\033[0m"
echo -e "\033[37m  dotnet new cleanauth -n YourProjectName\033[0m"
echo ""
echo -e "\033[36mExample:\033[0m"
echo -e "\033[37m  dotnet new cleanauth -n MyAwesomeAPI\033[0m"
echo -e "\033[37m  cd MyAwesomeAPI\033[0m"
echo -e "\033[37m  docker-compose up -d\033[0m"
echo -e "\033[37m  dotnet run --project src/MyAwesomeAPI.API\033[0m"