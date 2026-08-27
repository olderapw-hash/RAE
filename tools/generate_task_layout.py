import re
import sys

text = open(sys.argv[1], encoding="utf-8", errors="ignore").read()
start = text.index("class TaskPreloader")
start = text.index("struct", start)
start = text.index("{", start) + 1
end = text.index("}\ttask;", start)
body = text[start:end]

fields = []
for raw in body.splitlines():
    line = raw.split("//", 1)[0].strip()
    if not line or ";" not in line or "*" in line:
        continue
    match = re.search(r"([A-Za-z_]\w*)\s*(?:\[[^;]+\])?\s*;", line)
    if match:
        fields.append(match.group(1))

print('#define private public')
print('#include "TaskLoader.h"')
print('#undef private')
print('#include <cstddef>')
print('#include <iostream>')
print('int main() {')
print('std::cout << "__SIZE__=" << sizeof(((TaskPreloader*)0)->task) << "\\n";')
for field in fields:
    print(f'std::cout << "{field}=" << offsetof(TaskPreloader, task.{field}) << "," << sizeof(((TaskPreloader*)0)->task.{field}) << "\\n";')
print('}')
