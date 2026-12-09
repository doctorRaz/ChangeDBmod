# ChangeDBmod

Дополнение для nanoCAD и AutoCAD + СПДС CS / Механика CS, позволяющее переключать базы данных MultiCAD из командной строки.

> [!CAUTION]
> проект находится в разработке.\
> Используйте на свой риск и проверяйте совместимость со своей версией CAD.

## [Описание от Deepwiki](https://deepwiki.com/doctorRaz/ChangedbMod) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/doctorRaz/ChangedbMod) 

## Описание

**ChangeDBmod** добавляет команду:

`drz_changedb` — переключение базы данных MultiCAD.

В отличие от штатных команд `SPchangedb` и `MCchangedb`, команда доступна непосредственно из платформы. Также поддерживаются пути с пробелами.

## Поддерживаемые CAD

В текущем решении находятся отдельные проекты для поддерживаемых CAD-платформ:

| Проект              | Назначение                                                         |
| ------------------- | ------------------------------------------------------------------ |
| `ChangeDBmod.MC`    | переключение баз MultiCAD для nanoCAD 23+  и AutoCAD+ СПДС  CS     |
| `ChangeDBmod.NC`    | переключение баз MultiCAD для nanoCAD 23-27  (nanoCAD 27 не работает с `ChangeDBmod.MC`)     |
| `ChangeDBmod.AC`    | переключение баз MultiCAD для AutoCAD                              |
| `ChangeDBmod.Tests` | автоматические тесты                                               |
| `MulticadInterop`   | общая вспомогательная библиотека для взаимодействия с API MultiCAD |

Проект `ChangeDBmod.Tests` используется для сборки и запуска тестов и не входит в публикуемые CAD-сборки.

### nanoCAD 23-26

`ChangeDBmod.MC` использует API MultiCAD напрямую. Вызовы специфичных методов MultiCAD, для которых требуется совместимость между версиями API, вынесены в `MulticadInterop`.

Проект собирается под `.net6.0-windows` и использует пакет `MultiCAD.NET Version=23.1.6324.4405`.


### nanoCAD 23-27

`ChangeDBmod.NC` использует API MultiCAD и nanoCAD. Вызовы специфичных методов MultiCAD, для которых требуется совместимость между версиями API nanoCAD23-27, вынесены в `MulticadInterop`.

Проект собирается под `.net6.0-windows` и использует пакет `nanoCAD.Platform.NET Version=23.1.6324.4405`. 

### AutoCAD

`ChangeDBmod.AC` использует штатный API AutoCAD для регистрации команды и получения строки из командной строки. Взаимодействие с MultiCAD выполняется через `MulticadInterop`.

Проект собирается под `.NET Framework 4.8` и использует пакет `AutoCAD.NET Version=22.0.0`.

Команда проверена на AutoCAD 2025 и 2026. Для использования `ChangeDBmod.MC` в AutoCAD требуется действующая лицензия СПДС CS. 

`ChangeDBmod.AC` работает без лицензии СПДС (Механика), но привязан к AutoCAD. 

На AutoCAD других версий работоспособность не подтверждена.

## MultiCAD Interop

`MulticadInterop` — отдельная вспомогательная библиотека для взаимодействия с API MultiCAD.

Она содержит общий для CAD-сборок код, связанный с вызовами MultiCAD, которые нельзя надёжно использовать напрямую из-за различий API между версиями nanoCAD.

В частности, через Interop выполняются вызовы параметров MultiCAD и уведомлений. Основная логика команд при этом остаётся в соответствующем CAD-проекте.

## Использование

Команда для: `ChangeDBmod.NC`, `ChangeDBmod.AC`

`drz_changedb`

для: `ChangeDBmod.MC`
`drz_changedbMC`

### Примеры

Локальная SQL-база:

```lisp
(vl-cmdf "drz_changedb" "z:\\BD SQL\\nana\\std.mdf")
```

PostgreSQL:

```lisp
(vl-cmdf "drz_changedb" "pgsql:nspds240")
```

MS SQL:

```lisp
(vl-cmdf "drz_changedb" "SQL:SERVER:mc_spds9")
```

## Сборка из исходников

Решение: `ChangeDBmod.sln`.

В решении находятся два CAD-проекта, вспомогательная библиотека `MulticadInterop` и тестовый проект `ChangeDBmod.Tests`.

Запуск тестов:

```powershell
dotnet test ChangeDBmod.Tests/ChangeDBmod.Tests.csproj
```

Сборка всего решения:

```powershell
dotnet build ChangeDBmod.sln
```

Для сборки CAD-проектов должны быть доступны соответствующие зависимости и средства сборки .NET Framework.

## Автоматические сборки и публикация

В репозитории используются GitHub Actions:

- `ci.yml` — восстановление зависимостей, сборка всего решения и запуск тестов;
- `create-release-tag.yml` — создание release tag после слияния PR;
- `release.yml` — сборка и публикация релиза.

Все проекты решения участвуют в обычных `restore/build/test`. При публикации используются только проекты, явно указанные в секции `publish` файла `.github/release-settings/release.config.json`.

Таким образом, наличие проекта в решении само по себе не означает его публикацию. Например, `ChangeDBmod.Tests` и `MulticadInterop` участвуют в сборке, но в релиз как отдельные публикуемые проекты не включены.

### Запуск публикации

Публикация может быть запущена двумя способами:

1. **Через PR с label `publish`.**
   
   После слияния PR в одну из веток `master`, `develop` или `test/master` workflow `create-release-tag.yml` проверяет наличие label `publish`. Если PR был действительно слит и label присутствует, workflow автоматически создаёт release tag и явно запускает `release.yml` для этого тега.

2. **Push release tag.**
   
   Workflow `release.yml` запускается при push тега, соответствующего шаблонам:
   
   ```text
   *-release*
   *-mandatory*
   ```
   
   Дополнительно workflow проверяет имя продукта и формат тега. Имя продукта берётся из свойства `solution` в `.github/release-settings/release.config.json`. Для текущего проекта используются теги вида:
   
   ```text
   <Product>_<Major.Minor>-release<number>
   <Product>_<Major.Minor>-mandatory<number>
   ```
   
   Например:
   
   ```text
   ChangeDBmod_0.6-release1
   ChangeDBmod_0.7-mandatory1
   ```
   
   Тег должен указывать на нужный commit. При ручном push подходящего тега `release.yml` выполняет полный цикл проверки, сборки, тестирования и публикации.

В штатном сценарии тег создаётся автоматически после слияния PR с label `release`. Тип тега (`release` или `mandatory`) и его номер определяются workflow на основании версии проекта и существующих release-тегов.

Готовые опубликованные версии доступны в разделе [Releases](https://github.com/doctorRaz/ChangeDBmod-dev/releases).

## Лицензия

Проект распространяется по лицензии [MIT License](LICENSE).
