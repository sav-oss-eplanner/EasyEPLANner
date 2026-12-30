-- Чтение описания main.io.lua для межпроектного обмена
-- folderName - имя каталога, из которого прочитан файл
-- exchangeName - имя, под которым проект записан в обмене (shared.lua)
init_io_file = function(folderName, exchangeName)
    if (devices == nil or nodes == nil or PAC_name == "") then
        return
    end

    if (PAC_name ~= folderName) then
        WarningProjectNameInIOFile(PAC_name, folderName)
    end

    -- Проект уже есть в обмене, но под другим именем: читаем устройства в его
    -- модель, иначе для того же проекта появится вторая.
    if (GetModel(PAC_name) == nil and exchangeName ~= nil and
        GetModel(exchangeName) ~= nil) then
        PAC_name = exchangeName
    end

    local isMainModel = false
    local model = GetModel(PAC_name)
    if (model == nil) then
        if(GetMainProjectName() == PAC_name) then
            model = CreateMainModel()
            isMainModel = true
        else
            model = CreateModel()
            isMainModel = false
        end
    end

    add_nodes(model, isMainModel)
    add_devices(model)
end

-- Добавление информации об узле
add_nodes = function(model, isMainModel)
    for key, value in pairs(nodes) do
        -- Контроллер PXC и WAGO
        if (value.ntype == 201 or value.ntype == 202 or value.ntype == 203 or value.ntype == 2) then
            local IP = value.IP or ""

            if(isMainModel == true) then
                model:AddPLCData(IP, PAC_name)
            else
                local mainModel = GetModel(GetMainProjectName())
                mainModel:AddPLCData(IP,PAC_name)
                model:AddPLCData(PAC_name)
            end
        end
    end
end

-- Добавление информации об устройствах
add_devices = function(model)
    for key, value in pairs(devices) do
        local name = value.name or ""
        local descr = value.descr or ""
        local dtype = value.dtype or -1
        local subtype = value.subtype or 0
        model:AddDeviceData(name, descr, dtype, subtype)
    end
    model:SortDeviceData()
end 