import re
import easyocr
import numpy as np


class PlateOCR:

  def __init__(self):
    self.reader = easyocr.Reader(["en"], gpu=False, verbose=False)

  def read_text(self, plate_img: np.ndarray):
    """
        Повертає (raw_text, ocr_confidence).
        raw_text: верхній регістр без пробілів і дефісів, без виправлень O/0 чи кирилиці.
        """
    results = self.reader.readtext(plate_img, detail=1)
    if not results:
      return None, None

    texts = []
    confs = []
    for _, text, conf in results:
      cleaned = re.sub(r"[^A-Za-zА-Яа-яІіЇїЄє0-9]", "", text).upper()
      if cleaned:
        texts.append(cleaned)
        confs.append(float(conf))

    if not texts:
      return None, None

    raw_text = "".join(texts)
    avg_conf = sum(confs) / len(confs)
    return raw_text, round(avg_conf, 4)