FROM mcr.microsoft.com/dotnet/runtime:7.0

WORKDIR /app

COPY /src/Worker/bin/Release/net7.0/publish/ .

ENTRYPOINT ["dotnet", "Worker.dll"]
