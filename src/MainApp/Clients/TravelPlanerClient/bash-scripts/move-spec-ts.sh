#!/usr/bin/env bash
# Run from src/MainApp/Clients/TravelPlanerClient (the folder with angular.json).
set -euo pipefail

# 1. Move src/**/*.spec.ts → tests/unit/** and rewrite relative imports
find src -name '*.spec.ts' -print0 | while IFS= read -r -d '' f; do
  rel_dir=$(dirname "${f#src/}")
  dest_dir="tests/unit/$rel_dir"
  mkdir -p "$dest_dir"
  depth=$(( $(tr -cd '/' <<<"$dest_dir" | wc -c) + 1 ))
  up=$(printf '../%.0s' $(seq 1 "$depth"))
  export BACK="${up}src/$rel_dir"
  git mv "$f" "$dest_dir/"
  perl -pi -e 's#(from\s+["\x27])(\.\.?)/#$1 . ($2 eq "." ? "$ENV{BACK}/" : "$ENV{BACK}/../")#ge' "$dest_dir/$(basename "$f")"
  echo "moved $f → $dest_dir/"
done

# 2. tsconfig.spec.json: type-check specs in tests/ instead of src/
perl -0pi -e 's#"src/\*\*/\*\.spec\.ts"#"tests/**/*.spec.ts"#' tsconfig.spec.json

# 3. angular.json: the unit-test builder searches from sourceRoot (src/), so point it at ../tests
perl -0pi -e 's#("builder": "\@angular/build:unit-test")#$1,\n          "options": {\n            "include": ["../tests/unit/**/*.spec.ts"]\n          }#' angular.json
