#!/usr/bin/env bash
# 用法: changed-locations.sh <repo 目錄>
# 列出已暫存 (staged) 變更的位置，格式：路徑:起始行-結束行 (+新增/-刪除)
set -euo pipefail
cd "$1"

git diff --cached --name-status | while IFS=$'\t' read -r status path rest; do
  # 改名時取新路徑
  [ -n "${rest:-}" ] && path="$rest"
  case "$status" in
    A)  echo "$path (新增檔案)"; continue ;;
    D)  echo "$path (刪除檔案)"; continue ;;
    R*) echo "$path (改名)" ;;
  esac
  git diff --cached -U0 -- "$path" | awk -v f="$path" '
    /^@@/ {
      # @@ -a,b +c,d @@
      split($3, n, ","); start = substr(n[1], 2); len = (n[2] == "" ? 1 : n[2])
      split($2, o, ","); olen = (o[2] == "" ? 1 : o[2])
      if (len == 0) { printf "%s:%d (刪除 %d 行)\n", f, start, olen }
      else          { printf "%s:%d-%d (+%d/-%d)\n", f, start, start + len - 1, len, olen }
    }'
done
