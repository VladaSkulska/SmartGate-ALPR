from pathlib import Path
import numpy as np
from ultralytics import YOLO


class PlateDetector:

  def __init__(self, weights_path: str):
    path = Path(weights_path)
    if not path.exists():
      raise FileNotFoundError(f"Model weights not found at {weights_path}")
    self.model = YOLO(str(path))

  def detect(self, image_bgr: np.ndarray):
    """
        Знаходить номерний знак на зображенні.
        Повертає (bbox [x1, y1, x2, y2], det_confidence) з найвищою впевненістю,
        або (None, None), якщо номер не знайдено.
        """
    results = self.model.predict(source=image_bgr, conf=0.25, verbose=False)
    if not results or len(results[0].boxes) == 0:
      return None, None

    boxes = results[0].boxes
    best_idx = int(boxes.conf.argmax().item())
    best_conf = float(boxes.conf[best_idx].item())
    x1, y1, x2, y2 = boxes.xyxy[best_idx].tolist()

    h, w = image_bgr.shape[:2]
    bbox = [
        max(0, int(round(x1))),
        max(0, int(round(y1))),
        min(w, int(round(x2))),
        min(h, int(round(y2))),
    ]
    return bbox, round(best_conf, 4)