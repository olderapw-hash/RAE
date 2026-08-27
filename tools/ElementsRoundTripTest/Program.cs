using System;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.Error.WriteLine("Uso: ElementsRoundTripTest <entrada> <saida>");
            return 2;
        }

        string input = Path.GetFullPath(args[0]);
        string output = Path.GetFullPath(args[1]);
        // Este executável é um harness offline de round-trip: ele não abre a
        // aplicação nem consome uma sessão comercial. Cria somente o conjunto
        // de flags necessário pelo codec para testar leitura e gravação.
        var testLicense = (LICENSE_INFO)FormatterServices.GetUninitializedObject(typeof(LICENSE_INFO));
        testLicense.SetLicenseFlags();
        CommonStorage.AParams = new ADDITIONAL_PARAMS();
        eListCollection.License = testLicense;
        Console.WriteLine("ETAPA carregar origem");
        var source = new eListCollection(input, true, false);
        Console.WriteLine("ETAPA origem carregada");
        if (!source.FileLoaded || source.Lists == null)
        {
            Console.Error.WriteLine($"LOAD_FAILED status={source.status} config={source.ConfigFile} error={source.sharedException}");
            return 3;
        }

        int sourceLists = source.Lists.Length;
        long sourceItems = source.Lists.Sum(list => (long)(list.elementValues?.Length ?? 0));
        for (int listIndex = Math.Max(0, sourceLists - 15); listIndex < sourceLists; listIndex++)
        {
            var list = source.Lists[listIndex];
            int nulls = list.elementValues == null ? 0 : list.elementValues.Sum(row => row == null ? 0 : row.Take(list.FieldDataTypes.Length).Count(value => value == null));
            Console.WriteLine($"TAIL list={listIndex} name={list.uListName} items={list.elementValues?.Length ?? 0} fields={list.FieldDataTypes?.Length ?? 0} nulls={nulls}");
        }
        Console.WriteLine("ETAPA gravar round-trip");
        source.Save(output + ".new", output, null);
        Console.WriteLine("ETAPA round-trip gravado");

        Console.WriteLine("ETAPA recarregar round-trip");
        var roundTrip = new eListCollection(output, true, false);
        Console.WriteLine("ETAPA round-trip recarregado");
        if (!roundTrip.FileLoaded || roundTrip.Lists == null)
        {
            Console.Error.WriteLine("ROUNDTRIP_LOAD_FAILED");
            return 4;
        }

        int outputLists = roundTrip.Lists.Length;
        long outputItems = roundTrip.Lists.Sum(list => (long)(list.elementValues?.Length ?? 0));
        Console.WriteLine($"OK version={source.Version} lists={sourceLists}/{outputLists} items={sourceItems}/{outputItems} bytes={new FileInfo(output).Length}");
        return sourceLists == outputLists && sourceItems == outputItems ? 0 : 5;
    }
}
