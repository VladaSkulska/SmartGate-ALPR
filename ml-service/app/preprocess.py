import cv2
import numpy as np


def crop_and_enhance(image_bgr: np.ndarray, bbox: list[int]) -> np.ndarray:
  """
    Вирізає область номера за оригінальними координатами,
    трохи збільшує масштаб і вирівнює контраст для кращого OCR.
    """
  x1, y1, x2, y2 = bbox
  crop = image_bgr[y1:y2, x1:x2]

  if crop.size == 0:
    return image_bgr

  gray = cv2.cvtColor(crop, cv2.COLOR_BGR2GRAY)

  h, w = gray.shape[:2]
  if w < 220:
    scale = 220.0 / max(w, 1)
    gray = cv2.resize(
        gray, (int(w * scale), int(h * scale)), interpolation=cv2.INTER_CUBIC
    )

  clahe = cv2.createCLAHE(clipLimit=2.0, tileGridSize=(8, 8))
  enhanced = clahe.apply(gray)

  return enhanced