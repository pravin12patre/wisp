"""Static sanity checks only; not a Unity compiler or Play Mode test."""
import json, re
from pathlib import Path

root = Path(__file__).resolve().parents[1]
for p in (root / "Assets/Scripts").glob("*.cs"):
    s = p.read_text()
    stripped = re.sub(r'//[^\n]*|"(?:\\.|[^"\\])*"', '', s)
    stack = []
    for c in stripped:
        if c in '({[':
            stack.append(c)
        elif c in ')}]':
            assert stack and stack.pop() == {')':'(', ']':'[', '}':'{'}[c], p
    assert not stack, p
    assert not any(ord(c) > 0x1f300 for c in s), p
manifest = json.loads((root / "Packages/manifest.json").read_text())["dependencies"]
assert manifest["com.unity.ugui"] == "2.0.0"
assert "com.unity.modules.inputlegacy" in manifest
course = (root / "Assets/Scripts/WispCourse.cs").read_text()
assert all(x in course for x in ("BaseSpeed = 4.6f", "GateGap = 3.4f", "GateHeight = 5.2f", "SphereCollider", "BoxCollider"))
for shader in ("WispSky", "WispClay", "WispTrail"):
    assert (root / f"Assets/Resources/{shader}.shader").exists()
assert (root / "Assets/Resources/WispRounded.ttf").exists()
print("Static sanity checks passed. Unity compile and device tests remain required.")
