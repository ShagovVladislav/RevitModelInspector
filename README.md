# Revit Model Inspector

Учебный плагин для Autodesk Revit 2025, который проверяет BIM-модель и показывает найденные проблемы в modeless WPF-окне.

## Возможности

- поиск помещений без имени или номера;
- поиск повторяющихся номеров помещений;
- поиск неразмещённых помещений;
- переход к найденному элементу в Revit;
- исправление имени и номера помещения;
- обновление результатов без закрытия окна;
- корректная работа с Revit API через `ExternalEvent` и `Transaction`.

## Архитектура

- `RevitModelInspector.Core` — DTO, модели нарушений и правила, не зависящие от Revit;
- `RevitModelInspector` — интеграция с Revit API, WPF/MVVM и обработчики `ExternalEvent`;
- `RevitModelInspector.Core.Tests` — NUnit-тесты с FluentAssertions.

Разделение позволяет тестировать основную логику без запуска Revit.

## Требования

- Autodesk Revit 2025;
- .NET 8 SDK;
- Visual Studio 2022 или JetBrains Rider.

## Сборка и тесты

```powershell
dotnet build RevitModelInspector.sln
dotnet test RevitModelInspector.Core.Tests/RevitModelInspector.Core.Tests.csproj
```

Для подключения плагина скопируйте `RevitModelInspector.addin` в:

```text
%APPDATA%\Autodesk\Revit\Addins\2025
```

Перед запуском необходимо указать в поле `Assembly` файла `.addin` абсолютный путь к собранной `RevitModelInspector.dll`.

После сборки и перезапуска Revit команда появится на вкладке **Model Inspector**.
