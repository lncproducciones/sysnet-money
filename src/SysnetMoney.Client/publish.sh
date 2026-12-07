#!/usr/bin/env bash

# -----------------------------------------------------------------------------
# Configuración de ruta de publicación (Modificar según el proyecto)
# Importante, siempre comenzar la ruta con "$HOME/RLS/sites/"
# -----------------------------------------------------------------------------
TARGET_DIR="$HOME/RLS/sites/SYSNET/SysnetMoney.Client"

# Detener la ejecución del script si ocurre algún error en los comandos
set -e

clear
echo "Iniciando proceso de compilación y publicación .NET 10..."

# Limpieza y restauración de dependencias
dotnet clean
dotnet restore

# Publicación en la ruta parametrizada
dotnet publish -c Release -o "$TARGET_DIR"

# Abrir el gestor de archivos Nemo (Linux Mint) en la ruta resultante
nemo "$TARGET_DIR" &

clear
echo ""
echo "=========================================="
echo " ¡Publicación exitosa!"
echo " Ruta: $TARGET_DIR"
echo "=========================================="
echo ""