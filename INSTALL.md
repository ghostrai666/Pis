# INSTALL — установка, запуск, тесты, сборка

## Запуск приложения

Способ 1 - Откройте `Pis.slnx`, в обозревателе решений назначить Menu запускаемым файлом

способ 2 - готовый exe. Скачать архив из Releases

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


Или скачайте во вкладке релизов 
