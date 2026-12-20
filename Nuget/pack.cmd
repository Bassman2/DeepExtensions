@echo off
cd /d "%~dp0"

copy /b "..\docs\NugetIndex.md" + "..\docs\DeepCopy.md" + "..\docs\DeepEqual.md" + "..\docs\DeepMap.md" + "..\docs\DeepLdap.md" + "..\docs\DeepDb.md" "readme.md"

nuget pack DeepExtensions.nuspec -properties Configuration=Release