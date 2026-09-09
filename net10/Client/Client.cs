using CitizenFX.FiveM.Client;
using CitizenFX.FiveM.Shared;
using CitizenFX.FiveM.Shared.Script;
using System.Numerics;
using System.Text;

namespace SharpBench.Client;

public class Client : IScript
{
    private const int MARKER_TYPE = 28;

    public Client()
    {
        SharedAPI.OnEvent("bench", Benchmark);
    }

    private async Task Benchmark()
    {
        API.Log.Info("c# started");

        var interationCount = Native.GetConvarInt("benchmark_iterationCount", 1_000_000);
        var playerPed = Native.PlayerPedId();

        {
            Vector3 coords = Native.GetEntityCoords(playerPed, false);
            var cx = coords.X;
            var cy = coords.Y;
            var cz = coords.Z;
            Native.ProfilerEnterScope("Game Natives: Void Return Type");
            for (int i = 0; i < interationCount; i++)
            {
                Native.DrawMarker(MARKER_TYPE, cx, cy, cz, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.3f, 0.2f, 0.15f, 30, 150, 30, 222, false, false, 0, true, null, null, false);
            }
            Native.ProfilerExitScope();
        }

        {
            Native.ProfilerEnterScope("Game Natives: Number Return Type");
            for (int i = 0; i < interationCount; i++)
            {
                var _ = Native.PlayerPedId();
            }
            Native.ProfilerExitScope();
        }

        {
            Native.ProfilerEnterScope("Game Natives: String Return Type");
            for (int i = 0; i < interationCount; i++)
            {
                var _ = Native.GetPlayerName(-1);
            }
            Native.ProfilerExitScope();
        }

        {
            Native.ProfilerEnterScope("Game Natives: Vec Return Type");
            for (int i = 0; i < interationCount; i++)
            {
                var _ = Native.GetEntityCoords(playerPed, true);
            }
            Native.ProfilerExitScope();
        }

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
