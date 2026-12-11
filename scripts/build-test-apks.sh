#!/usr/bin/env bash
set -euo pipefail

case "${1:-}" in
  P03) practices=(03) ;;
  P04) practices=(04) ;;
  P03-P04) practices=(03 04) ;;
  P05) practices=(05) ;;
  P06) practices=(06) ;;
  P05-P06) practices=(05 06) ;;
  P07) practices=(07) ;;
  P08) practices=(08) ;;
  P09) practices=(09) ;;
  P07-P09) practices=(07 08 09) ;;
  P10) practices=(10) ;;
  P11) practices=(11) ;;
  P10-P11) practices=(10 11) ;;
  P07-P11) practices=(07 08 09 10 11) ;;
  P03-P11) practices=(03 04 05 06 07 08 09 10 11) ;;
  *) printf '%s\n' 'Práctica inválida.' >&2; exit 2 ;;
esac
case "${2:-}" in
  android-arm|android-x64|android-arm64) rids=("$2") ;;
  ambas) rids=(android-x64 android-arm64) ;;
  *) printf '%s\n' 'Arquitectura inválida.' >&2; exit 2 ;;
esac

sdk=${ANDROID_SDK_ROOT:-${ANDROID_HOME:?Android SDK no disponible}}
build_tools="$sdk/build-tools/35.0.0"
mkdir -p artifacts/logs artifacts/apk
shopt -s nullglob

for number in "${practices[@]}"; do
  project="Practica${number}Movil"
  for rid in "${rids[@]}"; do
    name="${project}-${rid}"
    output="artifacts/publish/$name"
    case "$rid" in
      android-arm) abi=armeabi-v7a ;;
      android-x64) abi=x86_64 ;;
      android-arm64) abi=arm64-v8a ;;
    esac
    dotnet publish "$project/$project.csproj" -c Debug -f net9.0-android35.0 -r "$rid" -p:RuntimeIdentifiers="$rid" \
      -p:AndroidPackageFormats=apk -p:EmbedAssembliesIntoApk=true -o "$output" \
      2>&1 | tee "artifacts/logs/$name-compilacion.txt"

    candidates=("$output"/*-Signed.apk)
    if (( ${#candidates[@]} != 1 )); then
      printf 'Se esperaba exactamente un APK firmado para %s.\n' "$name" >&2
      exit 1
    fi
    apk=${candidates[0]}
    {
      "$build_tools/apksigner" verify --verbose --min-sdk-version 28 "$apk"
      badging=$("$build_tools/aapt" dump badging "$apk")
      printf '%s\n' "$badging"
      grep -Fqx "sdkVersion:'28'" <<< "$badging"
      grep -Ex "native-code: '$abi'[[:blank:]]*" <<< "$badging"
      grep -Fq "package: name='mx.edu.tecnm.saltillo.siga.p${number}'" <<< "$badging"
      grep -Fq 'launchable-activity:' <<< "$badging"
    } 2>&1 | tee "artifacts/logs/$name-verificacion.txt"
    if [[ "$rid" == android-arm ]]; then
      sqlite_args=()
      if [[ "$number" =~ ^(07|08|09|10|11)$ ]]; then
        sqlite_args=(--sqlite)
      fi
      python3 scripts/check-apk-arm32.py "${sqlite_args[@]}" "$apk" 2>&1 | tee -a "artifacts/logs/$name-verificacion.txt"
    elif [[ "$number" =~ ^(07|08|09|10|11)$ ]]; then
      python3 scripts/check-apk-alignment.py "$apk" 2>&1 | tee -a "artifacts/logs/$name-verificacion.txt"
    fi
    cp "$apk" "artifacts/apk/$name-lab.apk"
  done
done
(cd artifacts/apk && sha256sum *-lab.apk > SHA256SUMS.txt && sha256sum -c SHA256SUMS.txt)
