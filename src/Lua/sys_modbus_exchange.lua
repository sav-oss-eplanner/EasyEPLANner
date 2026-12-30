function init ( model )
    if gate == nil then
        return
    end

    model.IP = gate.ip or ''
    model.Port = gate.port or 0

    init_main_group( model.Read, gate.read or { } )
    init_main_group( model.Write, gate.write or { } )
end

function init_main_group( model_group, group )
    local main_offset = group.offset or 0
    model_group.offset = main_offset
    for _, subgroup in ipairs( group ) do
        local name = subgroup.name or ''
        local g = GetGroup( model_group, name )
        g.offset = subgroup.offset or 0
        if name == '' then
            -- Сигналы вне групп хранятся в самой области. В старых файлах
            -- отступ области записан здесь, а в области указан 0.
            g.offset = main_offset + ( subgroup.offset or 0 )
        end
        for _, signal in ipairs( subgroup ) do
            local word, bit, data_type, device_name, description =
                signal[1], signal[2], signal[3], signal[4], signal[5]

            AddSignal( g, description, device_name, data_type, word, bit )
        end
    end
end