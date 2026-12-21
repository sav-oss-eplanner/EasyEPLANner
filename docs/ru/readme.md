# EasyEPLANner - Open Source

### Репозиторий

Данный репозиторий (хранилище) представляет собой проект с открытым исходным кодом - EasyEPLANner. Мы не только работаем над проектом, но и решаем различные задачи, связанные с жизнью и развитием проекта.

### EPLAN

[EPLAN Electric P8](https://www.eplan-software.com/solutions/eplan-electric-p8/) — модульное и масштабируемое решение для электротехнического проектирования, автоматического создания проектной и рабочей документации.

[EPLAN API Help](https://www.eplan.help/en-us/Infoportal/Content/api/2.9/index.html) — описание и примеры использования API EPLAN (версия 2.9, которая используется надстройкой).

Примеры по автоматизации EPLAN Electric P8 на языке программирования C# можно найти у
[Suplanus](https://github.com/Suplanus).

### EasyEPLANner

<img src="../user_manual/images/EasyEplannerPreview.png">

Надстройка EasyEPLANner разработана как Add-In к EPLAN, на данный момент используется версия EPLAN 2.9. Надстройка используется при разработке проектов в EPLAN и позволяет автоматизировать работу инженера по автоматизации, а так же инженера-программиста, который описывает проект на языке программирования LUA.

С помощью EasyEPLANner описываются технологические объекты (Танк, Бойлер и др.), операции этих объектов, шаги операций, устанавливаются ограничения для операций, а так же множество других свойств технологического объекта. В конечном итоге EasyEPLANner генерирует LUA файлы, которые загружаются в контроллер. В данный момент поддерживаются контроллеры следующих производителей:

1. [Phoenix Contact - PLCNext](https://github.com/plcnext);
2. [WAGO - PFC200](https://github.com/WAGO).

### Как собрать
Вы можете клонировать репозиторий этой командой:

```bash
git clone --recurse-submodules https://github.com/sav-oss-eplanner/EasyEPLANner.git
```

или, если вы склонировали без инициализации и обновления подмодулей, попробуйте это:

```bash
git submodule update --init --recursive
```

Для сборки решения нужны:

1. Windows с Visual Studio 2022 или Build Tools for Visual Studio 2022 (MSBuild), .NET Framework 4.7.2 Developer Pack, NuGet CLI и .NET SDK (для запуска тестов).
2. Библиотеки EPLAN API (`Eplan.EplApi.*.dll`) из EPLAN Electric P8 2.9. Они есть на компьютере с установленным EPLAN. Без EPLAN их нужно скопировать перед сборкой в `src/bin/<Конфигурация>` и `submodule/EplanIdleTimeModule/EplanIdleTimeModule/bin/<Конфигурация>`, как это делает CI.

Сборка решения (конфигурация `Debug`, `Release` или `ReleaseSigned`):

```bash
nuget restore src/EasyEPlanner.sln
msbuild /m /p:Configuration=Release src/EasyEPlanner.sln
```

Запуск юнит-тестов после сборки:

```bash
cd EasyEplanner.Tests
dotnet test --no-build --configuration Release
```

Подробнее о сборке, подписи и отладке надстройки - в [документации разработчика](../developer_manual/ReadMe.md#3-Сборка-проекта-и-подписывание-библиотек-ключом-EPLAN).

### Пользовательская документация

По [этой](../user_manual/ReadMe.md) ссылке вы можете найти последнюю версию пользовательской документации к проекту.

### Документация разработчика

По [этой](../developer_manual/ReadMe.md) ссылке вы можете найти последнюю версию документации для разработчиков.

### Содействие (Contributing)

Если вы хотите посодействовать в разработке нашего проекта, то перед началом ознакомьтесь с тем, [как лучше всего это сделать](../contributing.md).

### Обратная связь (Feedback)

Если вы хотите связаться с нами, можно использовать Slack:

* Канал в [Slack](https://slack.com) - EasyEPLANner.slack.com.

### Нормы поведения (Code of conduct)

Мы [используем](../CODE_OF_CONDUCT.md) стандартные нормы поведения (общения), которые предоставляет сервис GitHub.

### Правила кодирования (Code style)

Для разработки используется язык программирования - C#, а так же Lua. У нас есть [собственный набор соглашений](../codestyle.md), которого нужно придерживаться, чтобы код был удобным и читабельным.

### Лицензия

Проект лицензирован под [MIT](../../LICENSE.txt) лицензией.
