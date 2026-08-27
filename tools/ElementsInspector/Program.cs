using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        int target;
        if ((args.Length != 2 && args.Length != 3) || !int.TryParse(args[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out target))
        {
            Console.Error.WriteLine("Uso: ElementsInspector <elements.data> <id>");
            return 2;
        }

        string input = Path.GetFullPath(args[0]);
        new CommonStorage(new string[0]);
        eListCollection.License = CommonStorage.License;
        eListCollection source = new eListCollection(input, true, false);
        if (!source.FileLoaded || source.Lists == null)
        {
            Console.Error.WriteLine("LOAD_FAILED status={0} config={1} error={2}", source.status, source.ConfigFile, source.sharedException);
            return 3;
        }

        int hits = 0;
        int onlyList = -1;
        if (args.Length == 3 && !int.TryParse(args[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out onlyList))
        {
            Console.Error.WriteLine("Lista invalida: {0}", args[2]);
            return 2;
        }
        for (int listIndex = 0; listIndex < source.Lists.Length; listIndex++)
        {
            if (onlyList >= 0 && listIndex != onlyList)
                continue;
            eList list = source.Lists[listIndex];
            if (list == null || list.elementValues == null || list.elementFields == null)
                continue;

            for (int rowIndex = 0; rowIndex < list.elementValues.Length; rowIndex++)
            {
                object[] row = list.elementValues[rowIndex];
                if (row == null)
                    continue;

                List<int> matchedFields = new List<int>();
                int fieldCount = Math.Min(row.Length, list.elementFields.Length);
                for (int fieldIndex = 0; fieldIndex < fieldCount; fieldIndex++)
                {
                    object value = row[fieldIndex];
                    if (value is int && (int)value == target)
                        matchedFields.Add(fieldIndex);
                    else if (value is uint && (uint)value == (uint)target)
                        matchedFields.Add(fieldIndex);
                    else if (value is short && (short)value == target)
                        matchedFields.Add(fieldIndex);
                    else if (value is ushort && (ushort)value == target)
                        matchedFields.Add(fieldIndex);
                }

                if (matchedFields.Count == 0)
                    continue;

                string rowId = SafeGet(list, rowIndex, 0);
                string rowName = list.NameFieldIndex >= 0 && list.NameFieldIndex < fieldCount
                    ? SafeGet(list, rowIndex, list.NameFieldIndex)
                    : string.Empty;
                foreach (int fieldIndex in matchedFields)
                {
                    Console.WriteLine("MATCH list={0} name=\"{1}\" row={2} id={3} row_name=\"{4}\" field={5} field_name=\"{6}\"",
                        listIndex, list.uListName, rowIndex, rowId, rowName, fieldIndex, list.elementFields[fieldIndex]);
                    hits++;
                }

                if (onlyList >= 0)
                {
                    Console.WriteLine("ROW_BEGIN list={0} row={1}", listIndex, rowIndex);
                    for (int fieldIndex = 0; fieldIndex < fieldCount; fieldIndex++)
                    {
                        string decoded = SafeGet(list, rowIndex, fieldIndex);
                        if (decoded != "0" && decoded != "0.000000" && decoded != string.Empty)
                            Console.WriteLine("ROW_FIELD index={0} name=\"{1}\" value=\"{2}\"", fieldIndex, list.elementFields[fieldIndex], decoded);
                    }
                    Console.WriteLine("ROW_END");
                }
            }
        }

        Console.WriteLine("DONE target={0} hits={1} version={2} lists={3}", target, hits, source.Version, source.Lists.Length);
        return 0;
    }

    private static string SafeGet(eList list, int rowIndex, int fieldIndex)
    {
        try
        {
            return (list.GetValue(rowIndex, fieldIndex) ?? string.Empty)
                .Replace("\r", " ")
                .Replace("\n", " ")
                .Replace("\"", "'");
        }
        catch
        {
            return "<decode-error>";
        }
    }
}
