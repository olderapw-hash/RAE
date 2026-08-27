using Microsoft.Diagnostics.Runtime;

int pid;
if (args.Length >= 1 && int.TryParse(args[0], out int suppliedPid))
{
    pid = suppliedPid;
}
else
{
    var candidates = System.Diagnostics.Process.GetProcesses()
        .Where(p => p.ProcessName.StartsWith("Orphea Core", StringComparison.OrdinalIgnoreCase))
        .OrderByDescending(p => p.PrivateMemorySize64)
        .ToArray();
    if (candidates.Length == 0)
    {
        Console.Error.WriteLine("Nenhum processo do Orphea foi encontrado.");
        return 2;
    }
    pid = candidates[0].Id;
}

using DataTarget target = DataTarget.CreateSnapshotAndAttach(pid);
ClrInfo info = target.ClrVersions.Single();
using ClrRuntime runtime = info.CreateRuntime();

var totals = new Dictionary<string, (long Count, ulong Bytes)>();
foreach (ClrObject obj in runtime.Heap.EnumerateObjects())
{
    string name = obj.Type?.Name ?? "<sem tipo>";
    totals.TryGetValue(name, out var current);
    totals[name] = (current.Count + 1, current.Bytes + obj.Size);
}

var output = new System.Text.StringBuilder();
output.AppendLine($"PID {pid} | Heap enumerado: {totals.Values.Sum(v => (decimal)v.Bytes) / 1024 / 1024:N1} MB");
output.AppendLine("MB\tObjetos\tTipo");
foreach (var pair in totals.OrderByDescending(p => p.Value.Bytes).Take(80))
    output.AppendLine($"{pair.Value.Bytes / 1024d / 1024d:N1}\t{pair.Value.Count:N0}\t{pair.Key}");

Console.Write(output.ToString());
string outputPath = args.Length >= 2
    ? args[1]
    : Path.Combine(AppContext.BaseDirectory, $"heap-{pid}.txt");
File.WriteAllText(outputPath, output.ToString());

return 0;
