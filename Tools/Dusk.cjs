// Alper II. 32 bars, 150 BPM. Times are sixteenths and pitches are MIDI notes.
module.exports = function dusk(rate) {
  const tau = 2 * Math.PI, step = rate * 60 / (150 * 4)
  const mix = new Float32Array(32 * 16 * step)
  const hz = key => 440 * 2 ** ((key - 69) / 12)
  const put = (i, value) => { mix[i % mix.length] += value }

  // Roll off the upper harmonics instead of hard switching the pulse at high notes.
  function pulse(duty, partials) {
    const table = new Float32Array(2048)
    for (let h = 1; h <= partials; h++) {
      const gain = 2 * Math.sin(Math.PI * h * duty) * (1 - h / (partials + 1)) / (Math.PI * h)
      for (let i = 0; i < table.length; i++) table[i] += gain * Math.cos(tau * h * i / table.length)
    }
    return p => table[Math.floor(p * table.length) & 2047]
  }
  const square = pulse(.5, 9), narrow = pulse(.25, 8), growl = pulse(.32, 23)
  const triangle = p => Math.round(15 * (4 * Math.abs(p % 1 - .5) - 1)) / 15
  function voice(at, pitch, length, volume, wave, vibrato = false) {
    const start = Math.round(at * step), n = Math.round(length * step), freq = hz(pitch) / rate
    let phase = 0
    for (let i = 0; i < n; i++) {
      const t = i / rate
      const env = Math.min(1, i / 92, (n - i) / 260) * (.68 + .32 * Math.exp(-24 * t))
      const bend = vibrato ? Math.min(.005, Math.max(0, t - .12) * .04) * Math.sin(tau * 5.8 * t) : 0
      phase += freq * (1 + bend)
      put(start + i, volume * env * wave(phase))
    }
  }
  let noise = 0x6b91
  function drum(at, kind, strength) {
    const start = at * step, kick = kind === 'kick', snare = kind === 'snare'
    const decay = kick ? 17 : snare ? 21 : kind === 'open' ? 29 : 77
    let last = 0
    for (let i = 0; i < rate * 7 / decay; i++) {
      const t = i / rate
      noise = (noise >>> 1) | (((noise ^ (noise >>> 1)) & 1) << 14)
      const sample = (noise & 1) * 2 - 1
      const hiss = sample - last * .81
      last = sample
      const hit = kick ? .69 * Math.sin(tau * (49*t + 3.5*(1-Math.exp(-48*t)))) + .11*hiss*Math.exp(-360*t)
        : snare ? .24*sample + .27*triangle(172*t + .55*(1-Math.exp(-68*t)))
          : .094*hiss
      put(start+i, strength * hit * Math.exp(-decay*t) * Math.min(1, i/16))
    }
  }

  // D minor, flattened second against the tonic, C sharp leading back from A7.
  const chords = {
    d:[38,53,57,62], e:[39,55,58,63], b:[34,53,58,62], a:[33,52,55,61],
    g:[31,50,55,58], c:[36,52,55,60], f:[41,53,57,60]
  }
  const chart = 'ddbe' + 'dgba' + 'bdgc' + 'bgea' + 'dedb' + 'gbaa' + 'ddbe' + 'gfba'
  // [onset, key, gate]. The rest after the opening three notes is part of the hook.
  const hook = [
    [[0,74,1.6],[2,75,.8],[3,74,2.3],[7,69,.85],[8,65,2.6],[11,69,.8],[12,72,1.6],[14,69,1.6]],
    [[0,74,2.8],[4,77,1.7],[6,76,1.7],[8,74,3.5],[13,65,.9],[14,67,.9],[15,69,.9]],
    [[0,70,2.6],[3,65,.9],[4,74,3.1],[8,70,1.6],[10,69,1.6],[12,65,3.1]],
    [[0,67,2.6],[3,70,1.6],[6,75,1.6],[8,74,2.6],[11,70,.8],[12,67,1.5],[14,63,1.5]],
    [[0,62,1.6],[2,63,.85],[3,62,2.5],[6,65,1.6],[8,69,2.5],[11,72,.8],[12,74,3.4]],
    [[0,70,3.5],[4,67,1.5],[6,62,1.6],[8,67,1.6],[11,69,.8],[12,70,1.6],[14,74,1.6]],
    [[0,77,3.5],[4,74,1.7],[6,70,3.1],[10,69,1.6],[12,65,1.6],[14,62,1.6]],
    [[0,64,1.6],[2,67,1.6],[4,73,3.2],[8,76,1.5],[10,73,1.5],[12,69,1.5],[14,61,.85],[15,64,.85]]
  ]
  const answer = [
    [77,74,70,69],[74,69,65,62],[67,70,74,79],[76,72,67,64],
    [65,70,74,77],[79,74,70,67],[75,70,67,63],[64,67,73,76]
  ]
  for (let bar = 0; bar < 32; bar++) {
    const start = bar * 16, row = bar % 8, section = bar >> 3
    const [root, lo, mid, hi] = chords[chart[bar]]
    const breakdown = section === 2 && row < 4
    const last = bar === 31
    const kicks = breakdown ? [0,6,10] : bar%2 ? [0,3,6,8,11,14] : [0,2,6,8,10,15]
    for (const tick of kicks) drum(start+tick,'kick',tick%4 ? .74 : 1)
    for (const tick of breakdown ? [8] : [4,12]) drum(start+tick,'snare',.94)
    if (row === 7 || bar === 19) {
      for (const tick of [10,13,14,15]) drum(start+tick,'snare',.35+(tick-10)*.09)
    }
    for (let tick = 0; tick < 16; tick += breakdown ? 4 : 2)
      drum(start+tick,tick===6 || tick===14 ? 'open' : 'hat',tick%4 ? .77 : .48)

    const bass = breakdown ? [[0,0,5],[6,12,1],[9,0,3],[14,7,1.6]]
      : [[0,0,1.7],[2,0,.8],[3,12,.8],[5,0,.8],[6,7,1.6],[8,0,1.7],[10,0,.8],[11,12,.8],[13,7,1.4],[15,0,.8]]
    for (const [tick,offset,len] of bass) {
      voice(start+tick,root+offset,len,.35,triangle)
      voice(start+tick,root+offset+12,len,.19,growl)
    }
    // Interlocking broken chords leave the strong beats to the bass drum.
    const arp = [lo,mid,hi,mid,lo+12,hi,mid,hi]
    for (let i = 0; i < 16; i++) {
      if (breakdown || (last && i >= 12) || (section === 0 && i%2===0)) continue
      voice(start+i,arp[i%8]+12,.67,i%4===2 ? .14 : .088,narrow)
    }
    let melody = hook[row]
    if (section === 1) {
      const [a,b,c,d] = answer[row]
      melody = [[0,a,4.5],[5,b,1.6],[7,c,3.6],[11,d,1.6],[13,b,2.5]]
    }
    if (section === 2) {
      melody = breakdown ? [[0,hi,5.8],[6,mid,1.6],[10,lo,3.8]] :
        [[0,lo,1.6],[2,mid,1.6],[4,hi,2.8],[8,lo+12,1.8],[10,mid+12,1.8],[12,hi+12,3]]
    }
    if (bar===28) melody=hook[5]
    if (bar===29) melody=[[0,77,3.4],[4,72,1.6],[6,69,3.6],[10,65,1.8],[12,69,1.6],[14,72,1.6]]
    for (const [tick,key,len] of melody) {
      voice(start+tick,key,len,.32,section===1 ? narrow : square,true)
      voice(start+tick+3,key,len,.065,square)
      if (section===3 || breakdown) voice(start+tick,key-12,len,.115,narrow)
    }
  }
  return mix
}
