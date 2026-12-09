import random
import struct
import sys

random.seed(7)

TPQ = 480
BPM = 104
BEATS_PER_BAR = 4

F2, C3 = 41, 48

CHORDS = {
    "F": [53, 57, 60],
    "C": [48, 52, 55],
    "C/E": [52, 55, 60],
    "Dm": [50, 53, 57],
    "Bb": [46, 50, 53],
    "F/A": [57, 60, 65],
    "Gm7": [55, 58, 62, 65],
    "C7": [48, 52, 55, 58],
    "Am7": [57, 60, 64, 67],
    "Bbmaj7": [46, 50, 53, 57],
    "Csus": [48, 53, 55],
}
ROOTS = {
    "F": 41, "C": 36, "C/E": 40, "Dm": 38, "Bb": 46, "F/A": 45,
    "Gm7": 43, "C7": 36, "Am7": 45, "Bbmaj7": 46, "Csus": 36,
}
FIFTHS = {"F": 48, "C": 43, "C/E": 43, "Dm": 45, "Bb": 41, "F/A": 48, "Gm7": 50, "C7": 43, "Am7": 40, "Bbmaj7": 41, "Csus": 43}

A_CHORDS = [["F"], ["C/E"], ["Dm"], ["Bb"], ["F/A"], ["Bb", "C"], ["F", "Dm"], ["Gm7", "C"]]
A2_CHORDS = [["F"], ["C/E"], ["Dm"], ["Bb"], ["F/A"], ["Bb", "C"], ["Gm7", "C7"], ["F"]]
B_CHORDS = [["Bb"], ["C"], ["Am7"], ["Dm"], ["Gm7"], ["C"], ["Bbmaj7"], ["Csus", "C7"]]
A3_CHORDS = [["F"], ["C/E"], ["Dm"], ["Bb"], ["F/A"], ["Bb", "C"], ["Gm7", "C7"], ["F", "C7"]]

R = None
A_MEL = [
    [(R, .5), (72, .5), (77, .5), (79, .5), (81, 1), (84, 1)],
    [(82, .5), (81, .5), (79, 1), (76, 1), (72, 1)],
    [(74, .5), (77, .5), (81, 1), (86, 1.5), (84, .5)],
    [(82, 1), (81, .5), (79, .5), (77, 1), (74, 1)],
    [(72, .5), (77, .5), (81, .5), (84, .5), (89, 1), (88, .5), (86, .5)],
    [(86, 1), (84, .5), (82, .5), (84, 1), (79, 1)],
    [(81, 1.5), (79, .5), (77, 1), (81, 1)],
    [(79, 1), (82, .5), (81, .5), (79, 2)],
]
A2_TAIL = [
    [(72, .5), (77, .5), (81, .5), (84, .5), (89, 1), (88, .5), (86, .5)],
    [(86, .5), (88, .5), (89, 1), (88, 1), (84, 1)],
    [(82, 1), (81, .5), (82, .5), (79, 1), (76, 1)],
    [(77, 2), (R, 1), (72, .5), (74, .5)],
]
A2_MEL = A_MEL[:4] + A2_TAIL
B_MEL = [
    [(74, 1.5), (77, .5), (82, 2)],
    [(81, 1.5), (79, .5), (76, 2)],
    [(76, 1), (79, 1), (84, 1.5), (81, .5)],
    [(77, 3), (76, .5), (77, .5)],
    [(79, 1.5), (82, .5), (86, 2)],
    [(84, 1), (82, .5), (81, .5), (79, 2)],
    [(81, 1), (77, 1), (74, 1), (77, 1)],
    [(79, 1.5), (77, .5), (76, 1), (72, 1)],
]
A3_MEL = A_MEL[:4] + A2_TAIL[:3] + [[(77, 2), (76, .5), (79, .5), (82, .5), (R, .5)]]
COUNTER = [
    [(69, 2), (72, 2)], [(67, 2), (64, 2)], [(65, 2), (69, 2)], [(65, 2), (62, 2)],
    [(65, 2), (69, 2)], [(65, 2), (64, 2)], [(65, 2), (64, 2)], [(65, 3), (R, 1)],
]

SECTIONS = [
    ("A", A_CHORDS, A_MEL),
    ("A2", A2_CHORDS, A2_MEL),
    ("B", B_CHORDS, B_MEL),
    ("A3", A3_CHORDS, A3_MEL),
]

FLUTE, OBOE, CLARINET, PIZZ, GUITAR, BASS, STRINGS, GLOCK, DRUMS = range(9)
PROGRAMS = {FLUTE: 73, OBOE: 68, CLARINET: 71, PIZZ: 45, GUITAR: 24, BASS: 32, STRINGS: 48, GLOCK: 9}
PAN = {FLUTE: 72, OBOE: 70, CLARINET: 46, PIZZ: 88, GUITAR: 38, BASS: 64, STRINGS: 60, GLOCK: 96, DRUMS: 64}
REVERB = {FLUTE: 70, OBOE: 70, CLARINET: 65, PIZZ: 55, GUITAR: 50, BASS: 25, STRINGS: 80, GLOCK: 85, DRUMS: 35}
VOLUME = {FLUTE: 104, OBOE: 100, CLARINET: 84, PIZZ: 92, GUITAR: 84, BASS: 108, STRINGS: 76, GLOCK: 62, DRUMS: 82}
NAMES = {FLUTE: "Flute", OBOE: "Oboe", CLARINET: "Clarinet", PIZZ: "Pizzicato", GUITAR: "Nylon Guitar", BASS: "Bass", STRINGS: "Strings", GLOCK: "Glockenspiel", DRUMS: "Percussion"}

events = {ch: [] for ch in range(9)}


def human(t, amount=10):
    return max(0, int(t * TPQ + random.randint(-amount, amount)))


def note(ch, pitch, start, dur, vel, legato=0.92, jitter=10):
    if pitch is None:
        return
    s = human(start, jitter)
    e = max(s + 30, int((start + dur * legato) * TPQ))
    v = max(1, min(127, int(vel + random.randint(-6, 6))))
    events[ch].append((s, 1, 0x90 | ch, pitch, v))
    events[ch].append((e, 0, 0x80 | ch, pitch, 0))


def accent(beat_in_bar):
    if beat_in_bar == 0:
        return 10
    if beat_in_bar == 2:
        return 5
    if beat_in_bar % 1 == 0:
        return 2
    return -4


def melody(ch, bars, bar0, base_vel, octave=0, legato=0.9):
    for i, bar in enumerate(bars):
        t = (bar0 + i) * BEATS_PER_BAR
        pos = 0
        for pitch, dur in bar:
            if pitch is not None:
                v = base_vel + accent(pos) + (6 if dur >= 1.5 else 0)
                note(ch, pitch + octave, t + pos, dur, v, legato)
            pos += dur


def chord_slots(chords):
    if len(chords) == 1:
        return [(chords[0], 0, 4)]
    return [(chords[0], 0, 2), (chords[1], 2, 2)]


def voice(chord, center):
    notes = CHORDS[chord]
    out = []
    for n in notes:
        best = min((n + 12 * k for k in range(-2, 3)), key=lambda x: abs(x - center))
        out.append(best)
    return sorted(out)


def bass(bars, bar0, vel):
    for i, chords in enumerate(bars):
        t = (bar0 + i) * 4
        slots = chord_slots(chords)
        for j, (c, off, length) in enumerate(slots):
            root = ROOTS[c]
            note(BASS, root, t + off, 1, vel + 8, 0.85)
            if length == 4:
                note(BASS, FIFTHS[c], t + 2, 1, vel, 0.85)
                nxt = bars[i + 1][0] if i + 1 < len(bars) else "F"
                walk = ROOTS[nxt] + (2 if ROOTS[nxt] < root else -2)
                note(BASS, FIFTHS[c] if random.random() < 0.5 else root + 12, t + 3, .5, vel - 8, 0.8)
                note(BASS, walk, t + 3.5, .5, vel - 6, 0.8)
            else:
                note(BASS, FIFTHS[c], t + off + 1, 1, vel - 6, 0.8)


def pizz(bars, bar0, vel):
    for i, chords in enumerate(bars):
        t = (bar0 + i) * 4
        for c, off, length in chord_slots(chords):
            v = voice(c, 62)
            beats = [1, 3] if length == 4 else [off + 1]
            for b in beats:
                for k, p in enumerate(v):
                    note(PIZZ, p, t + b + k * 0.012, .35, vel, 1, 6)
            if length == 4:
                note(PIZZ, v[-1], t + 3.5, .3, vel - 14, 1, 6)


def guitar(bars, bar0, vel):
    pattern = [0, 2, 3, 1, 2, 3, 1, 2]
    for i, chords in enumerate(bars):
        t = (bar0 + i) * 4
        for c, off, length in chord_slots(chords):
            v = voice(c, 58)
            tones = [ROOTS[c] + 12 if ROOTS[c] + 12 < v[0] else ROOTS[c]] + v
            steps = int(length * 2)
            for s in range(steps):
                p = tones[pattern[(s + int(off * 2)) % 8] % len(tones)]
                note(GUITAR, p, t + off + s * .5, .9, vel + (6 if s % 2 == 0 else -4), 1, 8)


def strings(bars, bar0, vel):
    for i, chords in enumerate(bars):
        t = (bar0 + i) * 4
        for c, off, length in chord_slots(chords):
            for p in voice(c, 60):
                note(STRINGS, p, t + off, length, vel, 1.0, 4)
            note(STRINGS, ROOTS[c] + 12, t + off, length, vel - 10, 1.0, 4)


def drums(bar0, count, kick=True, stick=False, vel=1.0):
    for i in range(count):
        t = (bar0 + i) * 4
        for s in range(8):
            note(DRUMS, 82, t + s * .5, .25, (44 if s % 2 == 0 else 30) * vel, 1, 12)
        if kick:
            note(DRUMS, 36, t, .5, 62 * vel, 1, 4)
            note(DRUMS, 36, t + 2.5 if i % 2 else t + 2, .5, 50 * vel, 1, 4)
        if stick:
            note(DRUMS, 37, t + 1, .25, 38 * vel, 1, 6)
            note(DRUMS, 37, t + 3, .25, 42 * vel, 1, 6)
        if i % 4 == 3:
            note(DRUMS, 54, t + 3.5, .25, 40 * vel, 1, 6)


bar = 0
melody(FLUTE, A_MEL, bar, 72)
bass(A_CHORDS, bar, 70)
pizz(A_CHORDS, bar, 60)
drums(bar, 8, kick=False, vel=0.8)
bar += 8

melody(FLUTE, A2_MEL, bar, 78)
melody(CLARINET, COUNTER, bar, 58, legato=0.98)
bass(A2_CHORDS, bar, 76)
pizz(A2_CHORDS, bar, 62)
guitar(A2_CHORDS, bar, 50)
drums(bar, 8, kick=True)
bar += 8

melody(OBOE, B_MEL, bar, 76, legato=0.97)
strings(B_CHORDS, bar, 52)
guitar(B_CHORDS, bar, 52)
bass(B_CHORDS, bar, 72)
drums(bar, 8, kick=True, vel=0.85)
for i in range(8):
    if i in (6, 7):
        note(GLOCK, [93, 91][i - 6], (bar + i) * 4 + 2, 1, 46)
bar += 8

melody(FLUTE, A3_MEL, bar, 84)
melody(GLOCK, A3_MEL, bar, 44, octave=12, legato=0.5)
bass(A3_CHORDS, bar, 80)
pizz(A3_CHORDS, bar, 66)
guitar(A3_CHORDS, bar, 54)
strings(A3_CHORDS, bar, 46)
drums(bar, 8, kick=True, stick=True)
bar += 8

TOTAL_BARS = bar
PAD_BARS = int(sys.argv[2]) if len(sys.argv) > 2 else 0


def vlq(n):
    out = [n & 0x7F]
    n >>= 7
    while n:
        out.append((n & 0x7F) | 0x80)
        n >>= 7
    return bytes(reversed(out))


def track(chunks):
    data = b"".join(chunks)
    return b"MTrk" + struct.pack(">I", len(data)) + data


def meta_track():
    tempo = int(60_000_000 / BPM)
    chunks = [
        vlq(0) + b"\xff\x03" + vlq(len(b"Meadow Theme")) + b"Meadow Theme",
        vlq(0) + b"\xff\x51\x03" + tempo.to_bytes(3, "big"),
        vlq(0) + b"\xff\x58\x04\x04\x02\x18\x08",
        vlq(0) + b"\xff\x59\x02\xff\x00",
        vlq(TOTAL_BARS * 4 * TPQ) + b"\xff\x2f\x00",
    ]
    return track(chunks)


def channel_track(ch):
    name = NAMES[ch].encode()
    chunks = [vlq(0) + b"\xff\x03" + vlq(len(name)) + name]
    if ch != DRUMS:
        chunks.append(vlq(0) + bytes([0xC0 | ch, PROGRAMS[ch]]))
    for cc, val in ((7, VOLUME[ch]), (10, PAN[ch]), (91, REVERB[ch]), (93, 18 if ch in (STRINGS, FLUTE, OBOE) else 0)):
        chunks.append(vlq(0) + bytes([0xB0 | ch, cc, val]))
    evs = sorted(events[ch], key=lambda e: (e[0], e[1]))
    last = 0
    for t, _, status, a, b in evs:
        chunks.append(vlq(t - last) + bytes([status, a, b]))
        last = t
    end = max(last, (TOTAL_BARS + PAD_BARS) * 4 * TPQ)
    chunks.append(vlq(end - last) + b"\xff\x2f\x00")
    return track(chunks)



DRUM_CHANNEL = 9
fixed = {}
for ch in range(9):
    target = DRUM_CHANNEL if ch == DRUMS else ch
    fixed[target] = [(t, o, (s & 0xF0) | target, a, b) for t, o, s, a, b in events[ch]]

NAMES[DRUM_CHANNEL] = NAMES[DRUMS]
PAN[DRUM_CHANNEL] = PAN[DRUMS]
REVERB[DRUM_CHANNEL] = REVERB[DRUMS]
VOLUME[DRUM_CHANNEL] = VOLUME[DRUMS]
events = fixed
DRUMS = DRUM_CHANNEL

order = [FLUTE, OBOE, CLARINET, PIZZ, GUITAR, BASS, STRINGS, GLOCK, DRUMS]
header = b"MThd" + struct.pack(">IHHH", 6, 1, len(order) + 1, TPQ)
out = sys.argv[1] if len(sys.argv) > 1 else "meadow_theme.mid"
with open(out, "wb") as f:
    f.write(header + meta_track() + b"".join(channel_track(ch) for ch in order))
seconds = TOTAL_BARS * 4 * 60 / BPM
print(f"wrote {out}: {TOTAL_BARS} bars, {seconds:.1f}s loop")
