#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
unity_contents="/Applications/Unity/Hub/Editor/6000.4.1f1/Unity.app/Contents"
runtime="$unity_contents/Resources/Scripting/NetCoreRuntime"
test_output=$(mktemp -d /tmp/spinsquad-ui-contracts.XXXXXX)
trap 'rm -rf "$test_output"' EXIT
# Compile the ACTUAL UI pity expression; fail loudly if its shape changes.
python3 - "$test_output/PityExpression.cs" <<'PY'
import re,sys
from pathlib import Path
s=Path('Assets/_Project/Scripts/UI/GemEconomyScreen.cs').read_text()
m=re.search(r'int left\s*=\s*([^;]+);',s)
assert m,'Pity label expression changed; update harness'
e=m[1].replace('catalog.Balance.LegendaryPity','pity').replace('SaveSystem.Current.SummonsSinceLegendary','since')
assert 'pity' in e and 'since' in e
Path(sys.argv[1]).write_text('using UnityEngine; static class PityExpression { public static int Remaining(int pity,int since)=>'+e+'; }')
PY
refs=()
for dll in "$runtime"/shared/Microsoft.NETCore.App/8.*/*.dll; do refs+=("-r:$dll"); done
"$runtime/dotnet" "$unity_contents/Resources/Scripting/DotNetSdkRoslyn/csc.dll" -nologo -nostdlib -target:exe "-out:$test_output/Test.dll" "${refs[@]}" tools/tests/UiContractsTests.cs Assets/_Project/Scripts/UI/AnimatedCounter.cs Assets/_Project/Scripts/Data/GameBalance.cs Assets/_Project/Scripts/Data/Rank.cs "$test_output/PityExpression.cs"
cp tools/tests/SummonTests.runtimeconfig.json "$test_output/Test.runtimeconfig.json"
"$runtime/dotnet" "$test_output/Test.dll"
