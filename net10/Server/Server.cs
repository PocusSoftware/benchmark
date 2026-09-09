using CitizenFX.FiveM.Server;
using CitizenFX.FiveM.Shared;
using CitizenFX.FiveM.Shared.Script;
using System.Numerics;
using System.Text;

namespace SharpBench.Server;

public class Server : IScript
{
    public Server()
    {
        SharedAPI.OnEvent("bench", Benchmark);
    }

    private async Task Benchmark()
    {
        API.Log.Info("c# started");

        var interationCount = Native.GetConvarInt("benchmark_iterationCount", 1_000_000);

        {
            Native.ProfilerEnterScope("Cfx Natives: Void Return Type");
            for (int i = 0; i < interationCount; i++)
            {
                Native.CancelEvent();
            }
            Native.ProfilerExitScope();
        }

        {
            Native.ProfilerEnterScope("Cfx Natives: Number Return Type");
            for (int i = 0; i < interationCount; i++)
            {
                var _ = Native.GetNumResources();
            }
            Native.ProfilerExitScope();
        }
    
        {
            Native.ProfilerEnterScope("Cfx Natives: String Return Type");
            for (int i = 0; i < interationCount; i++)
            {
                var _ = Native.GetGameName();
            }
            Native.ProfilerExitScope();
        }

        {
            Native.ProfilerEnterScope("String Concatenation (Simple)");
            string str = "";
            for (int i = 0; i < interationCount; i++)
            {
                str += "a";
            }
            Native.ProfilerExitScope();
        }

        {
            Native.ProfilerEnterScope("String Concatenation (Optimized)");
            StringBuilder strBuilder = new();
            for (int i = 0; i < interationCount; i++)
            {
                strBuilder.Append("a");
            }
            String _ = strBuilder.ToString();
            Native.ProfilerExitScope();
        }
    
        {
            var pos1 = new Vector2(123, 123);
            var pos2 = new Vector2(321, 321);
            Native.ProfilerEnterScope("Vector2 Math");
            for (int i = 0; i < interationCount; i++)
            {
                float _ = Vector2.Distance(pos1, pos2);
            }
            Native.ProfilerExitScope();
        }

        {
            var pos1 = new Vector3(123, 123, 123);
            var pos2 = new Vector3(321, 321, 321);
            Native.ProfilerEnterScope("Vector3 Math");
            for (int i = 0; i < interationCount; i++)
            {
                float _ = Vector3.Distance(pos1, pos2);
            }
            Native.ProfilerExitScope();
        }

        API.Log.Info("c# ended");
    }
}
