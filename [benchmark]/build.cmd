@echo off

pushd mono
call .\build.cmd
popd

pushd net10
call .\build.cmd
popd
