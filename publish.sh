#!/bin/bash
cd "$(dirname "$0")"

echo "Publicando AlmacenCorzo para Windows..."

dotnet publish -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true \
  -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:PublishTrimmed=false

echo ""
echo "Limpiando archivos de debug..."
rm -f "bin/Release/net10.0/win-x64/publish/*.pdb"

echo ""
echo "Listo. El ejecutable está en:"
echo "  bin/Release/net10.0/win-x64/publish/AlmacenCorzo.exe"
ls -lh "bin/Release/net10.0/win-x64/publish/AlmacenCorzo.exe"
