import re
from fast_plate_ocr import LicensePlateRecognizer
import numpy as np
import onnxruntime as ort


class PlateOCR:

  def __init__(self):
    # Більше потоків тут сповільнює YOLO в 4 рази.
    options = ort.SessionOptions()
    options.intra_op_num_threads = 1
    self.recognizer = LicensePlateRecognizer(
        "cct-xs-v2-global-model", device="cpu", sess_options=options
    )

  def read_text(self, plate_bgr: np.ndarray):
    """
        Повертає (raw_text, ocr_confidence, char_confidences).
        raw_text: верхній регістр без пробілів і дефісів.
        """
    plate_rgb = np.ascontiguousarray(plate_bgr[:, :, ::-1])
    result = self.recognizer.run(plate_rgb, return_confidence=True)[0]

    chars = [
        (char.upper(), round(float(conf), 4))
        for char, conf in zip(result.plate, result.char_probs)
        if re.match(r"[A-Za-z0-9]", char)
    ]
    if not chars:
      return None, None, []

    raw_text = "".join(char for char, _ in chars)
    char_confs = [conf for _, conf in chars]
    return raw_text, round(sum(char_confs) / len(char_confs), 4), char_confs
