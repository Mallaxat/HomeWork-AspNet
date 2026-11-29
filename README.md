# DZ6 — статические файлы ASP.NET Core

Проект использует .NET 10. Запускайте один профиль за раз на порту 5168. Примеры запросов находятся в [HomeWork.http](HomeWork/HomeWork.http).

| Задание | Профиль запуска | Адрес |
| --- | --- | --- |
| Task_1 | `Task_1` | `/` или `/Task_1` |
| Task_1 с обратным порядком | `Task_1_Reversed` | `/` и `/index.html` |
| Task_2 | `Task_2` | `/Task_2` |
| Task_3 | Любой из профилей | `/Task_3` и `/shared/readme.txt` |

~~~powershell
dotnet run --project HomeWork --launch-profile Task_1
~~~

## Task_1

`UseDefaultFiles` переписывает запрос к `/` на `/index.html`. Следом `UseStaticFiles` читает файл из `wwwroot`. В профиле `Task_1_Reversed` статические файлы обрабатываются до переписывания адреса, поэтому `/` даёт 404, а прямой запрос к `/index.html` даёт 200.

## Task_2

В профиле `Task_2` web root указывает на `Public`. В проекте файлы из `Public/Task_2` связаны с логическим путём `wwwroot/Task_2`, чтобы SDK включил их в манифест. При публикации файлы задания и их сжатые версии попадают в `Public/Task_2`.

`UseStaticFiles` читает каталог при запросе, поэтому видит файл, добавленный после сборки. `MapStaticAssets` регистрирует маршруты по манифесту SDK и может отдавать заранее сжатые версии. Для этого задания подхват новых файлов во время разработки отключён. Чтобы новый файл появился у `MapStaticAssets`, пересоберите проект и перезапустите приложение.

Для проверки опубликованного приложения запустите из каталога публикации:

~~~powershell
dotnet HomeWork.dll --Task_2 --urls http://localhost:5168 --SharedFilesPath "D:/rider/HomeWork/SharedFiles"
~~~

## Task_3

`SharedFiles` находится рядом с каталогом проекта `HomeWork`. `PhysicalFileProvider` читает эту папку, а `StaticFileOptions.RequestPath` задаёт префикс `/shared`. При развёртывании укажите фактический путь к папке через `--SharedFilesPath`. Этот каталог размещается отдельно от результата `dotnet publish`.

- `/shared/readme.txt` и `/shared/sample.json` возвращают 200.
- `/shared/missing.txt`, `/readme.txt` и `/shared/appsettings.json` возвращают 404.
