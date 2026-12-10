# INSTALL — установка, запуск, тесты, сборка

## 

## Запуск приложения

Способ 1 - Откройте `Pis.slnx`, в обозревателе решений назначить Menu запускаемым файлом

способ 2 - готовый exe. Вставить в powershell следующую команду

```powershell
dotnet build Pis.slnx
.\\Menu\\bin\\Debug\\net10.0\\Menu.exe
```

## Запуск тестов

Все тесты:

```powershell
dotnet test
```

Только игровая логика:

```powershell
dotnet test --filter "FullyQualifiedName\~LoadMapTests"
```

Только отрисовка:

```powershell
dotnet test --filter "FullyQualifiedName\~ConsoleRenderTests"
```

Тесты работают с временными файлами карт в рабочей папке и удаляют их за собой,
поэтому репозиторий после прогона остаётся чистым.

## 

## Сборка и компиляция exe

Собрать проект:

```powershell
dotnet build Pis.slnx -c Release
```

Скомпилировать нативный exe (около 2 МБ, запускается без установленного .NET):

```powershell
dotnet publish Menu/Menu.csproj -c Release -r win-x64 -p:PublishAot=true -p:StripSymbols=true -o publish
```

Результат — `publish\\Menu.exe`. Рядом с ним должен лежать `map.txt`.

