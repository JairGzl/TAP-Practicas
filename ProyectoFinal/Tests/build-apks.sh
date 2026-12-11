#!/usr/bin/env bash
set -euo pipefail
root=$(cd -- "$(dirname -- "$0")/../.." && pwd)
cd "$root"
sdk=${ANDROID_SDK_ROOT:-${ANDROID_HOME:?Android SDK no disponible}}
tools="$sdk/build-tools/35.0.0"
project=ProyectoFinal/SIGA.Movil/SIGA.Movil.csproj
mkdir -p artifacts/{apk,logs,publish}
shopt -s nullglob
case "${1:-ambas}" in
  android-arm) rids=(android-arm) ;;
  ambas) rids=(android-arm64 android-x64) ;;
  *) exit 2 ;;
esac
for rid in "${rids[@]}"; do
  case "$rid" in
    android-arm) abi=armeabi-v7a; name=arm32 ;;
    android-arm64) abi=arm64-v8a; name=arm64 ;;
    android-x64) abi=x86_64; name=x86_64 ;;
  esac
  output="artifacts/publish/$rid"
  dotnet publish "$project" -c Debug -f net9.0-android35.0 -r "$rid" -p:RuntimeIdentifiers="$rid" \
    -p:AndroidPackageFormats=apk -p:EmbedAssembliesIntoApk=true -o "$output" \
    2>&1 | tee "artifacts/logs/$rid-build.txt"
  apks=("$output"/*-Signed.apk)
  if (( ${#apks[@]} != 1 )); then printf 'Se esperaba un APK firmado para %s\n' "$rid" >&2; exit 1; fi
  apk=${apks[0]}
  {
    "$tools/apksigner" verify --verbose --print-certs --min-sdk-version 28 "$apk" | tee "artifacts/logs/$rid-signature.txt"
    grep -F 'CN=Android Debug' "artifacts/logs/$rid-signature.txt"
    badging=$("$tools/aapt" dump badging "$apk")
    printf '%s\n' "$badging"
    grep -Fqx "sdkVersion:'28'" <<< "$badging"
    grep -Ex "native-code: '$abi'[[:blank:]]*" <<< "$badging"
    grep -Fq "package: name='mx.edu.siga.proyectofinal'" <<< "$badging"
    grep -Fq 'launchable-activity:' <<< "$badging"
    if [[ "$rid" == android-arm ]]; then
      "$tools/zipalign" -c 4 "$apk"
      python3 scripts/check-apk-arm32.py --sqlite "$apk"
    else
      "$tools/zipalign" -c -P 16 4 "$apk"
      python3 scripts/check-apk-alignment.py "$apk"
    fi
  } 2>&1 | tee "artifacts/logs/$rid-verificacion.txt"
  cp "$apk" "artifacts/apk/SIGA-ProyectoFinal-$name.apk"
done
(cd artifacts/apk && sha256sum SIGA-ProyectoFinal-*.apk > SHA256SUMS.txt && sha256sum -c SHA256SUMS.txt)
