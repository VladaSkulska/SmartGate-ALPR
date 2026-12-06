import numpy as np


def crop_plate(image_bgr: np.ndarray, bbox: list[int]) -> np.ndarray:
  """Вирізає область номера за оригінальними координатами."""
  x1, y1, x2, y2 = bbox
  crop = image_bgr[y1:y2, x1:x2]
  return crop if crop.size else image_bgr
