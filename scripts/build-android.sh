#!/bin/sh
set -eu

repo_root=$(CDPATH= cd -- "$(dirname -- "$0")/.." && pwd)
unity_editor=${POCKET_GROVE_UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.3.28f1/Unity.app/Contents/MacOS/Unity}
project_path="$repo_root/unity/PocketGrove"
log_path="$project_path/Logs/android-build.log"

if [ ! -x "$unity_editor" ]; then
  echo "Unity Editor not found at: $unity_editor" >&2
  echo "Set POCKET_GROVE_UNITY_EDITOR to the Unity executable path." >&2
  exit 1
fi

mkdir -p "$project_path/Logs"

"$unity_editor" \
  -batchmode \
  -nographics \
  -quit \
  -projectPath "$project_path" \
  -executeMethod PocketGrove.Editor.ProjectSetup.BuildAndroidDevelopment \
  -logFile "$log_path"

echo "Android build: $project_path/Builds/Android/PocketGrove-dev.apk"
echo "Unity log: $log_path"
