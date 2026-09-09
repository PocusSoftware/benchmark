@echo off

pushd Client
dotnet publish -c Release
rmdir /s /q dist
xcopy /y /e bin\Release\net10.0\publish dist\
popd

pushd Server
dotnet publish -c Release
rmdir /s /q dist
xcopy /y /e bin\Release\net10.0\publish dist\
popd
