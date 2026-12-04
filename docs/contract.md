# SmartGate ALPR — ML Service API Contract

Мікросервіс розпізнавання автомобільних номерних знаків (YOLOv8n + OpenCV + EasyOCR).

## Базова інформація
* **Base URL:** `http://localhost:8000`
* **Формат даних:** `multipart/form-data` (запит) / `application/json` (відповідь)

---

## 1. Перевірка стану сервісу
`GET /health`

**Відповідь (`200 OK`):**
```json
{
  "status": "ok"
}