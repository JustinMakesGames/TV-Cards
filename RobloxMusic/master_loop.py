import sys
import wave

import numpy as np

src, dst, loop_seconds = sys.argv[1], sys.argv[2], float(sys.argv[3])

with wave.open(src, "rb") as w:
    rate = w.getframerate()
    channels = w.getnchannels()
    width = w.getsampwidth()
    raw = w.readframes(w.getnframes())

dtype = {2: np.int16, 4: np.int32}[width]
audio = np.frombuffer(raw, dtype=dtype).astype(np.float64).reshape(-1, channels)
audio /= float(np.iinfo(dtype).max)

loop = int(round(loop_seconds * rate))
tail = audio[loop:]
out = audio[:loop].copy()
n = min(len(tail), loop)
out[:n] += tail[:n]

peak = np.max(np.abs(out))
target = 10 ** (-1.0 / 20)
drive = 1.35
out = np.tanh(out / peak * drive) / np.tanh(drive) * target

rms = np.sqrt(np.mean(out ** 2))
print(f"rate={rate} channels={channels} loop={loop / rate:.2f}s tail={n / rate:.2f}s peak_in={peak:.3f} rms_out={20 * np.log10(rms):.1f}dBFS")

pcm = (np.clip(out, -1, 1) * 32767).astype(np.int16)
with wave.open(dst, "wb") as w:
    w.setnchannels(channels)
    w.setsampwidth(2)
    w.setframerate(rate)
    w.writeframes(pcm.tobytes())

bar = 4 * 60 / 104
for name, a, b in (("A", 0, 8), ("A2", 8, 16), ("B", 16, 24), ("A3", 24, 32)):
    seg = out[int(a * bar * rate):int(b * bar * rate)]
    print(f"  {name}: {20 * np.log10(np.sqrt(np.mean(seg ** 2))):.1f}dBFS")
seam = np.abs(out[-1] - out[0])
print(f"seam jump: {np.max(seam):.4f}")
