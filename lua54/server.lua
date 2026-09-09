RegisterCommand('benchmark_server', function()
    TriggerEvent('bench')
end, false)

local CancelEvent = CancelEvent
local GetNumResources = GetNumResources
local GetGameName = GetGameName

local function bench()
    print('lua started')

    local iterationCount = GetConvarInt("benchmark_iterationCount", 1000000)

    do
        ProfilerEnterScope("Cfx Natives: Void Return Type")
        for _ = 0, iterationCount do
            CancelEvent()
        end
        ProfilerExitScope()
    end

    do
        ProfilerEnterScope("Cfx Natives: Number Return Type")
        for _ = 0, iterationCount do
            local _ = GetNumResources()
        end
        ProfilerExitScope()
    end

    do
        ProfilerEnterScope("Cfx Natives: String Return Type")
        for _ = 0, iterationCount do
            local _ = GetGameName()
        end
        ProfilerExitScope()
    end

    do
        ProfilerEnterScope("String Concatenation (Simple)")
        local str = ''
        for _ = 0, iterationCount do
            str = str .. 'a'
        end
        ProfilerExitScope()
    end

    do
        ProfilerEnterScope("String Concatenation (Optimized)")
        local strs = {}
        for i = 1, iterationCount + 1 do
            strs[i] = 'a'
        end
        local _ = table.concat(strs)
        ProfilerExitScope()
    end

    do
        local pos1 = vector2(123, 123)
        local pos2 = vector2(321, 321)
        ProfilerEnterScope("Vector2 Math")
        for _ = 1, iterationCount do
            local _ = #(pos1 - pos2)
        end
        ProfilerExitScope()
    end

    do
        local pos1 = vector3(123, 123, 123)
        local pos2 = vector3(321, 321, 321)
        ProfilerEnterScope("Vector3 Math")
        for _ = 1, iterationCount do
            local _ = #(pos1 - pos2)
        end
        ProfilerExitScope()
    end

    print('lua ended')
end

AddEventHandler('bench', bench)
