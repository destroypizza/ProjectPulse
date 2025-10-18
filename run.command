#!/bin/bash
echo "Building ProjectPulse..."
cd "$(dirname "$0")"
dotnet build ProjectPulse.csproj

if [ $? -eq 0 ]; then
    echo "Build successful! Starting application..."
    dotnet run --project ProjectPulse.csproj
else
    echo "Build failed! Please check the errors above."
    read -p "Press any key to continue..."
fi
