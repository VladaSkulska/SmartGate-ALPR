# SmartGate ALPR — ML Service API Contract

Мікросервіс розпізнавання автомобільних номерних знаків (YOLOv8n + OpenCV + fast-plate-ocr).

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
```

---

## 2. Розпізнавання номера
`POST /recognize`

**Запит:** `multipart/form-data`, поле `image` (фото JPEG або PNG). `Content-Type` цього поля має починатися з `image/`.

**Номер знайдено й прочитано (`200 OK`):**
```json
{
  "found": true,
  "raw_text": "AA0055BP",
  "bounding_box": [175, 231, 287, 256],
  "det_confidence": 0.8951,
  "ocr_confidence": 0.9999,
  "char_confidences": [1.0, 0.9999, 1.0, 0.9999, 0.9997, 0.9998, 0.9999, 1.0],
  "inference_time_ms": 55
}
```

**Номер не знайдено (`200 OK`):**
```json
{
  "found": false,
  "raw_text": null,
  "bounding_box": null,
  "det_confidence": null,
  "ocr_confidence": null,
  "char_confidences": [],
  "inference_time_ms": 51
}
```
Якщо номер знайдено, але не прочитано жодного символу, відповідь така сама, лише `det_confidence` заповнено.

**Помилки:** тіло `{ "error": "опис" }`
* `400`: файл не є зображенням або пошкоджений
* `500`: внутрішня помилка сервісу

**Поля:**
* `raw_text`: лише літери й цифри, верхній регістр, без пробілів. Формат номера перевіряє бекенд.
* `bounding_box`: `[x1, y1, x2, y2]` у пікселях оригінального фото. Якщо номерів кілька, повертається той, у якого найвищий `det_confidence`.
* `char_confidences`: впевненість у кожному символі `raw_text`, від 0 до 1. Бекенд відмовляє в доступі, якщо хоча б одне значення менше за `Access:MinCharConfidence` (0.6).
* `ocr_confidence`: середнє значення `char_confidences`.
* `inference_time_ms`: час обробки фото всередині сервісу.
