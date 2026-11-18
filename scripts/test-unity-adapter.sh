#!/bin/sh
set -eu

repo_root=$(CDPATH= cd -- "$(dirname -- "$0")/.." && pwd)
dotnet_command=${DOTNET_COMMAND:-/opt/homebrew/opt/dotnet@8/bin/dotnet}

export DOTNET_ROOT=${DOTNET_ROOT:-/opt/homebrew/opt/dotnet@8/libexec}
export DOTNET_CLI_HOME=${DOTNET_CLI_HOME:-"$repo_root/.dotnet"}
export NUGET_PACKAGES=${NUGET_PACKAGES:-"$repo_root/.nuget/packages"}
export DOTNET_NOLOGO=1

cd "$repo_root"
"$dotnet_command" build \
  tests/PocketGrove.UnityAdapter.Tests/PocketGrove.UnityAdapter.Tests.csproj \
  --configfile NuGet.Config \
  --disable-build-servers \
  -m:1 \
  "$@"

exec "$dotnet_command" \
  tests/PocketGrove.UnityAdapter.Tests/bin/Debug/net8.0/PocketGrove.UnityAdapter.Tests.dll
