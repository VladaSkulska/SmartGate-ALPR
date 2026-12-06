# SmartGate ALPR

Система для шлагбаума: за фото авто знаходить номерний знак, читає його, звіряє з білим списком і вирішує, чи відкривати.

| Частина | Що робить | Технології |
|---|---|---|
| `ml-service/` | знаходить номер на фото й читає символи | FastAPI, YOLOv8n (донавчена), fast-plate-ocr (готова модель) |
| `backend/` | перевіряє номер, ухвалює рішення, веде журнал, вебінтерфейс | ASP.NET Core, EF Core, PostgreSQL |

Як сервіси спілкуються між собою: [docs/contract.md](docs/contract.md).

## Запуск (Windows)

Потрібні Python 3.12, .NET SDK 10 і PostgreSQL.

**1. ML-сервіс**

```powershell
cd ml-service
python -m venv venv
.\venv\Scripts\python.exe -m pip install -r requirements.txt
.\venv\Scripts\python.exe -m uvicorn app.main:app --port 8000
```

Під час першого запуску потрібен інтернет: завантажується модель читання номерів. Перевірка: http://127.0.0.1:8000/health

**2. Бекенд** (в окремому вікні термінала)

Створіть файл `backend/SmartGate/SmartGate.Api/appsettings.Local.json` зі своїм паролем до PostgreSQL:

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=smartgate;Username=postgres;Password=ВАШ_ПАРОЛЬ"
  },
  "MlService": {
    "UseMock": false
  }
}
```

З `"UseMock": true` бекенд працює без ML-сервісу, із заглушкою.

```powershell
cd backend/SmartGate/SmartGate.Api
dotnet tool update -g dotnet-ef --version 10.0.15
dotnet ef database update
dotnet run --launch-profile http
```

Сайт: http://localhost:5175, API: http://localhost:5175/swagger

## Коли доступ заборонено

1. ML-сервіс недоступний.
2. Номер на фото не знайдено.
3. Текст не відповідає формату: 2 літери, 4 цифри, 2 літери.
4. Модель невпевнена хоча б в одному символі (менше 60%).
5. Номера немає в білому списку.
6. Запис у білому списку вимкнено.
7. Термін доступу ще не почався або вже минув.

## Результати

30 випадкових фото з тестової частини датасету, на яких номер може прочитати людина:

| | EasyOCR + виправлення тексту | fast-plate-ocr |
|---|---|---|
| Номер прочитано повністю правильно | 5 з 30 | **28 з 30** |
| Дозволені авто пропущено | 4 з 22 | **18 з 22** |
| Чужі авто пропущено | 0 з 8 | 0 з 8 |

Щоб повторити: додайте до білого списку номери з `expected_access = true` у `test-images/test/labels.csv` і запустіть сторінку «Оцінка».

## Обмеження

- Лише стандартні українські номери.
- Фото в датасеті мають розмір 640×640.