local SetWaypointOff = SetWaypointOff
local PlayerPedId = PlayerPedId
local GetPlayerName = GetPlayerName
local GetEntityCoords = GetEntityCoords
local CancelEvent = CancelEvent
local GetInstanceId = GetInstanceId
local GetGameName = GetGameName

local function benchmark(iterationCount)
    print('benchmark started')

    local playerPed = PlayerPedId()

    do
        ProfilerEnterScope('Game Natives: Void Return Type')
        for _ = 0, iterationCount do
            SetWaypointOff()
        end
        ProfilerExitScope()
    end

    do
        ProfilerEnterScope('Game Natives: Number Return Type');
        for _ = 0, iterationCount do
            local _ = PlayerPedId()
        end
        ProfilerExitScope();
    end

    do
        ProfilerEnterScope('Game Natives: String Return Type')
        for _ = 0, iterationCount do
            local _ = GetPlayerName(-1)
        end
        ProfilerExitScope()
    end

    do
        ProfilerEnterScope('Game Natives: Vector Return Type');
        for _ = 0, iterationCount do
            local _ = GetEntityCoords(playerPed, true);
        end
        ProfilerExitScope();
    end

    do
        ProfilerEnterScope('Cfx Natives: Void Return Type')
        for _ = 0, iterationCount do
            CancelEvent()
        end
        ProfilerExitScope()
    end

    do
        ProfilerEnterScope('Cfx Natives: Number Return Type')
        for _ = 0, iterationCount do
            local _ = GetInstanceId()
        end
        ProfilerExitScope()
    end

    do
        ProfilerEnterScope('Cfx Natives: String Return Type')
        for _ = 0, iterationCount do
            local _ = GetGameName()
        end
        ProfilerExitScope()
    end

    do
        ProfilerEnterScope('String Concatenation (Simple)')
        local str = ''
        for _ = 0, iterationCount do
            str = str .. 'a'
        end
        ProfilerExitScope()
    end

    do
        ProfilerEnterScope('String Concatenation (Optimized)')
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
        ProfilerEnterScope('Vector2 Math')
        for _ = 0, iterationCount do
            local _ = #(pos1 - pos2)
        end
        ProfilerExitScope()
    end

    do
        local pos1 = vector3(123, 123, 123)
        local pos2 = vector3(321, 321, 321)
        ProfilerEnterScope('Vector3 Math')
        for _ = 0, iterationCount do
            local _ = #(pos1 - pos2)
        end
        ProfilerExitScope()
    end

    print('benchmark ended')
end

RegisterCommand('benchmark_client_lua54_oal', function(_, args)
    if IsGameEnhancedVersion() then
        print('this benchmark is for fivem legacy')
        return
    end

    local iterationCount = tonumber(args[1])
    benchmark((iterationCount ~= nil and iterationCount > 0) and iterationCount or 1000000)
end, false)
