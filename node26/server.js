const getDistance2d = (c1, c2) => Math.sqrt((Math.pow(c1[0] - c2[0], 2)) + (Math.pow(c1[1] - c2[1], 2)));
const getDistance3d = (c1, c2) => Math.sqrt((Math.pow(c1[0] - c2[0], 2)) + (Math.pow(c1[1] - c2[1], 2)) + (Math.pow(c1[2] - c2[2], 2)));

function bench() {
    console.log('js started');

    const iterationCount = GetConvarInt("benchmark_iterationCount", 1_000_000);

    {
        ProfilerEnterScope("Cfx Natives: Void Return Type");
        for (let i = 0; i < iterationCount; i++)
        {
            CancelEvent();
        }
        ProfilerExitScope();
    }

    {
        ProfilerEnterScope("Cfx Natives: Number Return Type");
        for (let i = 0; i < iterationCount; i++)
        {
            const _ = GetNumResources();
        }
        ProfilerExitScope();
    }

    {
        ProfilerEnterScope("Cfx Natives: String Return Type");
        for (let i = 0; i < iterationCount; i++)
        {
            const _ = GetGameName();
        }
        ProfilerExitScope();
    }

    {
        ProfilerEnterScope('String Concatenation (Simple)');
        let str = '';
        for (let i = 0; i < iterationCount; i++) {
            str += 'a'
        }
        ProfilerExitScope();
    }

    {
        ProfilerEnterScope('String Concatenation (Optimized)');
        const strs = [];
        for (let i = 0; i < iterationCount; i++) {
            strs.push('a');
        }
        const _ = strs.join('');
        ProfilerExitScope();
    }

    {
        const pos1 = [123, 123];
        const pos2 = [321, 321];
        ProfilerEnterScope("Vector2 Math");
        for (let i = 0; i < iterationCount; i++) {
            const _ = getDistance2d(pos1, pos2);
        }
        ProfilerExitScope();
    }

    {
        const pos1 = [123, 123, 123];
        const pos2 = [321, 321, 321];
        ProfilerEnterScope("Vector3 Math")
        for (let i = 0; i < iterationCount; i++) {
            const _ = getDistance3d(pos1, pos2);
        }
        ProfilerExitScope();
    }

    console.log('js ended');
}

on('bench', bench);
