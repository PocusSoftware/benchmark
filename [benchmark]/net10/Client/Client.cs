using CitizenFX.FiveM.Client;
using CitizenFX.FiveM.Shared.Script;
using System.Numerics;
using System.Text;

namespace BenchmarkNet10.Client;

public class Client : IScript
{
    public Client()
    {
    }

    [OnCommand("benchmark_client_net10", Restricted = false)]
    private void OnBenchmarkCommand(string rawIterationCount = "")
    {
        bool ok = int.TryParse(rawIterationCount, out int iterationCount) && iterationCount > 0;
        _ = Benchmark(ok ? iterationCount : 1_000_000);
    }

    private async Task Benchmark(int iterationCount)
    {
        API.Log.Info("benchmark started");

        var playerPed = Native.PlayerPedId();

        {
            Native.ProfilerEnterScope("Game Natives: Void Return Type");
            for (int i = 0; i < iterationCount; i++)
            {
                Native.SetWaypointOff();
            }
            Native.ProfilerExitScope();
        }

        {
            Native.ProfilerEnterScope("Game Natives: Number Return Type");
            for (int i = 0; i < iterationCount; i++)
            {
                var _ = Native.PlayerPedId();
            }
            Native.ProfilerExitScope();
        }

        {
            Native.ProfilerEnterScope("Game Natives: String Return Type");
            for (int i = 0; i < iterationCount; i++)
            {
                var _ = Native.GetPlayerName(-1);
            }
            Native.ProfilerExitScope();
        }

        {
            Native.ProfilerEnterScope("Game Natives: Vector Return Type");
            for (int i = 0; i < iterationCount; i++)
            {
                var _ = Native.GetEntityCoords(playerPed, true);
            }
            Native.ProfilerExitScope();
        }

        {
            Native.ProfilerEnterScope("Cfx Natives: Void Return Type");
            for (int i = 0; i < iterationCount; i++)
            {
                Native.CancelEvent();
            }
            Native.ProfilerExitScope();
        }

        {
            Native.ProfilerEnterScope("Cfx Natives: Number Return Type");
            for (int i = 0; i < iterationCount; i++)
            {
                var _ = Native.GetInstanceId();
            }
            Native.ProfilerExitScope();
        }
    
        {
            Native.ProfilerEnterScope("Cfx Natives: String Return Type");
            for (int i = 0; i < iterationCount; i++)
            {
                var _ = Native.GetGameName();
            }
            Native.ProfilerExitScope();
        }

        // skip too many iterations to prevent crash
        if (iterationCount < 100_000) {
            Native.ProfilerEnterScope("String Concatenation (Simple)");
            string str = "";
            for (int i = 0; i < iterationCount; i++)
            {
                str += "a";
            }
            Native.ProfilerExitScope();
        }

        {
            Native.ProfilerEnterScope("String Concatenation (Optimized)");
            StringBuilder strBuilder = new();
            for (int i = 0; i < iterationCount; i++)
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
            for (int i = 0; i < iterationCount; i++)
            {
                float _ = Vector2.Distance(pos1, pos2);
            }
            Native.ProfilerExitScope();
        }

        {
            var pos1 = new Vector3(123, 123, 123);
            var pos2 = new Vector3(321, 321, 321);
            Native.ProfilerEnterScope("Vector3 Math");
            for (int i = 0; i < iterationCount; i++)
            {
                float _ = Vector3.Distance(pos1, pos2);
            }
            Native.ProfilerExitScope();
        }

        API.Log.Info("benchmark ended");
    }
}
