const getDistance2d = (c1, c2) => Math.sqrt((Math.pow(c1[0] - c2[0], 2)) + (Math.pow(c1[1] - c2[1], 2)));
const getDistance3d = (c1, c2) => Math.sqrt((Math.pow(c1[0] - c2[0], 2)) + (Math.pow(c1[1] - c2[1], 2)) + (Math.pow(c1[2] - c2[2], 2)));

function benchmark(iterationCount) {
    console.log('benchmark started');

    {
        ProfilerEnterScope('Cfx Natives: Void Return Type');
        for (let i = 0; i < iterationCount; i++) {
            CancelEvent();
        }
        ProfilerExitScope();
    }

    {
        ProfilerEnterScope('Cfx Natives: Number Return Type');
        for (let i = 0; i < iterationCount; i++) {
            const _ = GetInstanceId();
        }
        ProfilerExitScope();
    }

    {
        ProfilerEnterScope('Cfx Natives: String Return Type');
        for (let i = 0; i < iterationCount; i++) {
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
        ProfilerEnterScope('Vector2 Math');
        for (let i = 0; i < iterationCount; i++) {
            const _ = getDistance2d(pos1, pos2);
        }
        ProfilerExitScope();
    }

    {
        const pos1 = [123, 123, 123];
        const pos2 = [321, 321, 321];
        ProfilerEnterScope('Vector3 Math')
        for (let i = 0; i < iterationCount; i++) {
            const _ = getDistance3d(pos1, pos2);
        }
        ProfilerExitScope();
    }

    console.log('benchmark ended');
}

RegisterCommand('benchmark_server_node22', (_, args) => {
    if (!GetConvar('version', '').includes('v1.0.0.')) {
        console.log('this benchmark is for fivem legacy');
        return;
    }

    const iterationCount = Number.parseInt(args[0]);
    benchmark(iterationCount > 0 ? iterationCount : 1_000_000);
});
