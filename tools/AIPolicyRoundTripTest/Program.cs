using System;
using System.IO;
using System.Linq;
using NextAIPolicyEditor2;

internal static class Program
{
    private static int Main()
    {
        string root = Path.Combine(Path.GetTempPath(), "orphea-aipolicy-roundtrip-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        string first = Path.Combine(root, "first.data");
        string second = Path.Combine(root, "second.data");
        try
        {
            var policy = BuildFixture();
            var codec = new AIFile();
            codec.Save(first, policy, null, showConfirmation: false);
            AIPolicy loaded = codec.Read(first, null);
            codec.Save(second, loaded, null, showConfirmation: false);

            byte[] a = File.ReadAllBytes(first);
            byte[] b = File.ReadAllBytes(second);
            if (!a.SequenceEqual(b)) throw new InvalidDataException("O round-trip sintético alterou os bytes.");
            if (loaded.header != 7 || loaded.controllers.Count != 1 || loaded.controllers[0].CTD.Count != 1)
                throw new InvalidDataException("A estrutura relida não corresponde à fixture.");

            Console.WriteLine("AIPOLICY_ROUNDTRIP_OK bytes=" + a.Length);
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("AIPOLICY_ROUNDTRIP_FAIL " + ex);
            return 1;
        }
    }

    private static AIPolicy BuildFixture()
    {
        var left = new CTriggerDataCondition { OperID = 2, Type = 3, Value = Array.Empty<byte>() };
        var right = new CTriggerDataCondition { OperID = 3, Type = 3, Value = new byte[] { 1, 2, 3, 4 } };
        var root = new CTriggerDataCondition
        {
            OperID = 0,
            Type = 1,
            Value = Array.Empty<byte>(),
            ConditionLeft = left,
            ConditionRight = right,
            SubNodeL = 2,
            SubNodeR = 3
        };
        var trigger = new CTriggerData(1, 1001) { Name = "Orphea fixture", rootConditon = root };
        var controller = new CPolicyData(5001);
        controller.CTD.Add(trigger);
        var result = new AIPolicy { header = 7 };
        result.controllers.Add(controller);
        return result;
    }
}
