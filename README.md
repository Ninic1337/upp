# teamwork

Учебный проект на C# / .NET 9 с классами `Person`, `Student` и `Exam`.

## Состояние

Работа друга (классы `Person`, `Student`, `Exam`) подтянута в ветку `main`.
Файл `Main.cs` намеренно оставлен пустым: точка входа пока не заполняется.

## Запуск

Из папки `Person/teamwork`:

```bash
dotnet build
```

Либо откройте `Person/teamwork.sln` в Visual Studio.

## Структура

```
Person/
  teamwork.sln
  teamwork/
    Main.cs      — пустая точка входа
    Person.cs    — человек: имя, фамилия, дата рождения
    Student.cs   — студент: форма обучения, группа, экзамены, средний балл
    Exam.cs      — экзамен: предмет, оценка, дата
    teamwork.csproj
```

Build-артефакты (`bin/`, `obj/`, `.vs/`) не хранятся в репозитории — они игнорируются через `.gitignore`.
