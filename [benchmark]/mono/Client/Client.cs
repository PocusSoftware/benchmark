using CitizenFX.Core;
using CitizenFX.Core.Native;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace BenchmarkMono.Client
{
    public class Client : BaseScript
    {
        public Client()
        {
            API.RegisterCommand("benchmark_client_mono", new Action<int, List<object>, string>((source, args, raw) =>
            {
                int iterationCount = 0;
                bool ok = args.Count > 0 && int.TryParse(args[0].ToString(), out iterationCount) && iterationCount > 0;
                _ = Benchmark(ok ? iterationCount : 1_000_000);
            }), false);
        }

        private async Task Benchmark(int iterationCount)
        {
            Debug.WriteLine("benchmark started");

            var playerPed = API.PlayerPedId();

            {
                API.ProfilerEnterScope("Game Natives: Void Return Type");
                for (int i = 0; i < iterationCount; i++)
                {
                    API.SetWaypointOff();
                }
                API.ProfilerExitScope();
            }

            {
                API.ProfilerEnterScope("Game Natives: Number Return Type");
                for (int i = 0; i < iterationCount; i++)
                {
                    var _ = API.PlayerPedId();
                }
                API.ProfilerExitScope();
            }

            {
                API.ProfilerEnterScope("Game Natives: String Return Type");
                for (int i = 0; i < iterationCount; i++)
                {
                    var _ = API.GetPlayerName(-1);
                }
                API.ProfilerExitScope();
            }

            {
                API.ProfilerEnterScope("Game Natives: Vector Return Type");
                for (int i = 0; i < iterationCount; i++)
                {
                    var _ = API.GetEntityCoords(playerPed, true);
                }
                API.ProfilerExitScope();
            }

            {
                API.ProfilerEnterScope("Cfx Natives: Void Return Type");
                for (int i = 0; i < iterationCount; i++)
                {
                    API.CancelEvent();
                }
                API.ProfilerExitScope();
            }

            {
                API.ProfilerEnterScope("Cfx Natives: Number Return Type");
                for (int i = 0; i < iterationCount; i++)
                {
                    var _ = API.GetInstanceId();
                }
                API.ProfilerExitScope();
            }

            {
                API.ProfilerEnterScope("Cfx Natives: String Return Type");
                for (int i = 0; i < iterationCount; i++)
                {
                    var _ = API.GetGameName();
                }
                API.ProfilerExitScope();
            }

            // skip too many iterations to prevent crash
            if (iterationCount < 100_000) {
                API.ProfilerEnterScope("String Concatenation (Simple)");
                var str = "";
                for (int i = 0; i < iterationCount; i++)
                {
                    str += "a";
                }
                API.ProfilerExitScope();
            }

            {
                API.ProfilerEnterScope("String Concatenation (Optimized)");
                var strBuilder = new StringBuilder();
                for (int i = 0; i < iterationCount; i++)
                {
                    strBuilder.Append("a");
                }
                var _ = strBuilder.ToString();
                API.ProfilerExitScope();
            }

            {
                var pos1 = new Vector2(123, 123);
                var pos2 = new Vector2(321, 321);
                API.ProfilerEnterScope("Vector2 Math");
                for (int i = 0; i < iterationCount; i++)
                {
                    var _ = Vector2.Distance(pos1, pos2);
                }
                API.ProfilerExitScope();
            }

            {
                var pos1 = new Vector3(123, 123, 123);
                var pos2 = new Vector3(321, 321, 321);
                API.ProfilerEnterScope("Vector3 Math");
                for (int i = 0; i < iterationCount; i++)
                {
                    var _ = Vector3.Distance(pos1, pos2);
                }
                API.ProfilerExitScope();
            }

            Debug.WriteLine("benchmark ended");
        }
    }
}
