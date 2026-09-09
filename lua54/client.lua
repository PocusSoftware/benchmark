RegisterCommand('benchmark_client', function()
    TriggerEvent('bench')
end, false)

local MARKER_TYPE <const> = 28

local DrawMarker = DrawMarker
local PlayerPedId = PlayerPedId
local GetPlayerName = GetPlayerName
local GetEntityCoords = GetEntityCoords
local CancelEvent = CancelEvent
local GetNumResources = GetNumResources
local GetGameName = GetGameName

local function bench()
    print('lua started')

    local iterationCount = GetConvarInt("benchmark_iterationCount", 1000000)
    local playerPed = PlayerPedId()

    do
        local coords = GetEntityCoords(playerPed, false)
        local cx = coords.x
        local cy = coords.y
        local cz = coords.z
        ProfilerEnterScope("Game Natives: Void Return Type")
        for _ = 0, iterationCount do
            DrawMarker(MARKER_TYPE, cx, cy, cz, 0.0, 0.0, 0.0, 0.0, 0.0, 0, 0.3, 0.2, 0.15, 30, 150, 30, 222, false, false, 0, true, nil, nil, false)
        end
        ProfilerExitScope()
    end

    do
        ProfilerEnterScope("Game Natives: Number Return Type");
        for _ = 0, iterationCount do
            local _ = PlayerPedId()
        end
        ProfilerExitScope();
    end

    do
        ProfilerEnterScope("Game Natives: String Return Type")
        for _ = 0, iterationCount do
            local _ = GetPlayerName(-1)
        end
        ProfilerExitScope()
    end

    do
        ProfilerEnterScope("Game Natives: Vec Return Type");
        for _ = 0, iterationCount do
            local _ = GetEntityCoords(playerPed, true);
        end
        ProfilerExitScope();
    end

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
