import os

os.environ["FASTAPI_NATIVE_TELEMETRY"] = "0"

from pathlib import Path
import time
from app.detector import PlateDetector
from app.ocr import PlateOCR
from app.preprocess import crop_plate
import cv2
from fastapi import FastAPI, File, UploadFile
from fastapi.responses import JSONResponse
import numpy as np

app = FastAPI(title="SmartGate ALPR ML Service")

BASE_DIR = Path(__file__).resolve().parent.parent
WEIGHTS_PATH = BASE_DIR / "weights" / "best.pt"

detector = None
ocr_engine = None


@app.on_event("startup")
def load_models():
  global detector, ocr_engine
  detector = PlateDetector(str(WEIGHTS_PATH))
  ocr_engine = PlateOCR()
  warm_up()


def warm_up():
  blank = np.zeros((640, 640, 3), np.uint8)
  detector.detect(blank)
  ocr_engine.read_text(blank)


@app.get("/health")
def health():
  return {"status": "ok"}


@app.post("/recognize")
async def recognize(image: UploadFile = File(...)):
  start_time = time.perf_counter()

  if not image.content_type or not image.content_type.startswith("image/"):
    return JSONResponse(
        status_code=400, content={"error": "Uploaded file must be an image"}
    )

  try:
    contents = await image.read()
    np_arr = np.frombuffer(contents, np.uint8)
    img_bgr = cv2.imdecode(np_arr, cv2.IMREAD_COLOR)

    if img_bgr is None:
      return JSONResponse(
          status_code=400, content={"error": "Corrupted or unreadable image"}
      )

    bbox, det_conf = detector.detect(img_bgr)
    if bbox is None:
      elapsed_ms = int((time.perf_counter() - start_time) * 1000)
      return {
          "found": False,
          "raw_text": None,
          "bounding_box": None,
          "det_confidence": None,
          "ocr_confidence": None,
          "char_confidences": [],
          "inference_time_ms": elapsed_ms,
      }

    cropped = crop_plate(img_bgr, bbox)
    raw_text, ocr_conf, char_confs = ocr_engine.read_text(cropped)

    elapsed_ms = int((time.perf_counter() - start_time) * 1000)

    if not raw_text:
      return {
          "found": False,
          "raw_text": None,
          "bounding_box": None,
          "det_confidence": det_conf,
          "ocr_confidence": None,
          "char_confidences": [],
          "inference_time_ms": elapsed_ms,
      }

    return {
        "found": True,
        "raw_text": raw_text,
        "bounding_box": bbox,
        "det_confidence": det_conf,
        "ocr_confidence": ocr_conf,
        "char_confidences": char_confs,
        "inference_time_ms": elapsed_ms,
    }

  except Exception as e:
    return JSONResponse(status_code=500, content={"error": str(e)})