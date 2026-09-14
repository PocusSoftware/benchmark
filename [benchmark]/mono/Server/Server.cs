using CitizenFX.Core;
using CitizenFX.Core.Native;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace BenchmarkMono.Server
{
    public class Server : BaseScript
    {
        public Server()
        {
            API.RegisterCommand("benchmark_server_mono", new Action<int, List<object>, string>((source, args, raw) =>
            {
                int iterationCount = 0;
                bool ok = args.Count > 0 && int.TryParse(args[0].ToString(), out iterationCount) && iterationCount > 0;
                _ = Benchmark(ok ? iterationCount : 1_000_000);
            }), false);
        }

        private async Task Benchmark(int iterationCount)
        {
            Debug.WriteLine("benchmark started");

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

            {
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
