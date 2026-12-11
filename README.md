# ChangeDBmod

**ChangeDBmod** — дополнение для nanoCAD и AutoCAD, которое позволяет переключать активную базу данных MultiCAD непосредственно из командной строки CAD.

В отличие от штатных команд `SPchangedb` и `MCchangedb`, команда ChangeDBmod доступна на уровне CAD-платформы и поддерживает пути к файлам с пробелами.

> [!WARNING]
> Проект находится в разработке. Перед использованием проверь совместимость со своей версией CAD. Используй дополнение на свой риск.

## Поддерживаемые CAD и выбор сборки

В релизе доступны отдельные сборки. Выбери DLL в соответствии с используемой CAD-платформой:

| Сборка | Для чего предназначена | Поддерживаемые версии |
| --- | --- | --- |
| `ChangeDBmod.NC.dll` | nanoCAD с MultiCAD | nanoCAD 23–27 |
| `ChangeDBmod.MC.dll` | nanoCAD или AutoCAD с СПДС CS | nanoCAD 23–26; AutoCAD 2025–2026 |
| `ChangeDBmod.AC.dll` | AutoCAD без зависимости от лицензии СПДС CS | AutoCAD 2025–2026 |

**Как выбрать:**

- Для nanoCAD 23–27 используй `ChangeDBmod.NC.dll`. Для nanoCAD 27 эта сборка обязательна: `ChangeDBmod.MC.dll` с ним несовместима.
- Для AutoCAD со СПДС CS можно использовать `ChangeDBmod.MC.dll`.
- Для AutoCAD без лицензии СПДС CS используй `ChangeDBmod.AC.dll`. Эта сборка привязана к AutoCAD.

Сборки используют разные API CAD-платформ. Не загружай DLL, предназначенную для другой платформы.

## Скачивание и установка

1. Открой раздел [Releases](https://github.com/doctorRaz/ChangeDBmod/releases).
2. Скачай ZIP-архив нужного релиза и распакуй его в отдельную папку.
3. Найди DLL, соответствующую своей CAD-платформе, по таблице выше.
4. В CAD выполни команду `NETLOAD` и укажи путь к выбранной DLL.
5. После загрузки вызови команду ChangeDBmod, соответствующую сборке.

Не перемещай DLL отдельно от остальных файлов распакованного релиза: рядом с ней должны оставаться необходимые зависимости.

## Использование

Команда зависит от выбранной сборки:

| Сборка | Команда |
| --- | --- |
| `ChangeDBmod.NC` | `drz_changedb` |
| `ChangeDBmod.AC` | `drz_changedb` |
| `ChangeDBmod.MC` | `drz_changedbMC` |

В командной строке CAD введи команду и укажи строку подключения или путь к базе данных.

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

Примеры с `vl-cmdf` приведены для команды `drz_changedb`. Для сборки `ChangeDBmod.MC` используй имя команды `drz_changedbMC`.

## Обратная связь

Если возникла проблема, сообщи о ней в [Issues](https://github.com/doctorRaz/ChangeDBmod/issues). Укажи версию CAD, выбранную сборку и текст сообщения об ошибке. Это поможет воспроизвести проблему.

## Лицензия

Проект распространяется по лицензии [MIT License](LICENSE).
