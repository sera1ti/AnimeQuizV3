# AnimeQuizMAUI — Аниме-тест на .NET MAUI

## Требования
- Visual Studio 2022 17.8+
- Воркло уд **.NET MAUI** (включает Android SDK)
- .NET 8 SDK

## Как открыть и запустить

1. Открой `AnimeQuizMAUI.csproj` в Visual Studio 2022
2. Дождись восстановления NuGet-пакетов (`CommunityToolkit.Mvvm`)
3. Выбери целевую платформу: `net8.0-android`
4. Запусти на эмуляторе или реальном устройстве (F5)

## Сборка подписанного APK для RuStore

1. В меню: `Build → Publish → Publish to a folder`
   - Или через `Build → Archive...`

2. Альтернативно через командную строку:
```bash
dotnet publish -f net8.0-android -c Release \
  /p:AndroidSigningKeyStore=путь\к\animequiz.jks \
  /p:AndroidSigningKeyAlias=animequiz-key \
  /p:AndroidSigningKeyPass=ТвойПароль \
  /p:AndroidSigningStorePass=ТвойПаролькейстора
```

Готовый APK появится в:
`bin\Release\net8.0-android\publish\com.yourname.animequiz-Signed.apk`

## Структура проекта

```
AnimeQuizMAUI/
├── Models/
│   ├── Character.cs       — модель персонажа
│   ├── Question.cs        — модели вопроса и ответа
│   └── QuizData.cs        — все данные: 8 героев, 10 вопросов
├── ViewModels/
│   └── QuizViewModel.cs   — вся логика теста (MVVM)
├── Views/
│   ├── SplashPage.xaml    — стартовый экран
│   ├── QuizPage.xaml      — экран с вопросами
│   └── ResultPage.xaml    — экран результата
└── Resources/
    └── Styles/
        ├── Colors.xaml    — цветовая палитра
        └── Styles.xaml    — переиспользуемые стили
```

## App ID
Не забудь поменять `ApplicationId` в `.csproj`:
```xml
<ApplicationId>com.Seralt.animequiz</ApplicationId>
```
