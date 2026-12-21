// Original mono PCM effects for the lab. Run with node Tools/DrawSounds.cjs.
const fs = require('node:fs')
const path = require('node:path')
const dir = path.join(__dirname, '../Assets/Resources/Lab/Sounds')
fs.mkdirSync(dir, {recursive:true})
const rate = 44100
const tau = 2 * Math.PI

function write(name, samples) {
  const b = Buffer.alloc(44 + samples.length * 2)
  b.write('RIFF')
  b.writeUInt32LE(b.length - 8, 4)
  b.write('WAVEfmt ', 8)
  b.writeUInt32LE(16, 16)
  b.writeUInt16LE(1, 20)
  b.writeUInt16LE(1, 22)
  b.writeUInt32LE(rate, 24)
  b.writeUInt32LE(rate * 2, 28)
  b.writeUInt16LE(2, 32)
  b.writeUInt16LE(16, 34)
  b.write('data', 36)
  b.writeUInt32LE(b.length - 44, 40)
  samples.forEach((v,i) => b.writeInt16LE(Math.round(26000 * Math.tanh(v)), 44 + i*2))
  fs.writeFileSync(path.join(dir, name + '.wav'), b)
}

// Short attacks and a rounded triangle overtone give the UI a soft arcade timbre.
function phrase(name, notes, step, decay) {
  const samples = new Float32Array(Math.ceil(rate * (notes.length * step + decay)))
  notes.forEach((hz,n) => {
    const start = Math.round(n * step * rate)
    for (let i=0; i < decay*rate; i++) {
      const t = i/rate, p = tau * hz * t
      const envelope = Math.min(1,t/.005) * (1-t/decay)**3
      samples[start+i] += envelope * (.57*Math.sin(p) + .15*Math.sin(2*p) - .06*Math.sin(3*p))
    }
  })
  write(name,samples)
}

function impact(name, hz, duration) {
  const samples = new Float32Array(Math.round(rate*duration))
  let phase = 0, seed = 2341, noise = 0
  for (let i=0; i<samples.length; i++) {
    const t = i/rate
    seed = (Math.imul(seed,1664525)+1013904223)>>>0
    noise = .72*noise + .28*(seed/2147483648-1)
    phase += tau * hz * (1 + 3.8*Math.exp(-39*t)) / rate
    const pop = Math.sin(phase) + .32*Math.sin(1.53*phase)
    samples[i] = Math.min(1,t/.002) * (1-t/duration)**3 * (.72*pop + 1.4*noise)
  }
  write(name,samples)
}
phrase('Start',[392,494,587,784],.077,.38)
phrase('Terminal',[659,988],.045,.16)
phrase('Click',[880,1175],.023,.064)
phrase('Message',[659,988,880],.069,.24)
phrase('Correct',[523,659,784],.056,.25)
phrase('Retry',[330,247],.085,.24)
impact('Pear',105,.25)
impact('Ouch',70,.31)
phrase('Stage',[392,523,659,784,1047],.115,.5)
phrase('Win',[523,659,784,1047,988,1175,1568],.116,.57)
phrase('Loss',[392,330,294,247,196],.15,.6)

// Short, uneven chalk strokes with a soft band of grain.
const chalk = new Float32Array(rate)
let seed = 137, slow = 0, fast = 0
for (const [start,duration] of [[0,.17],[.22,.09],[.36,.2],[.64,.12],[.81,.14]]) {
  for (let i=0; i<rate*duration; i++) {
    seed = (Math.imul(seed,1664525)+1013904223)>>>0
    const noise = seed/2147483648-1
    fast += .55*(noise-fast)
    slow += .14*(noise-slow)
    const t = i/rate
    chalk[Math.round(rate*start)+i] = (fast-slow)*Math.sin(Math.PI*t/duration)*(.65+.2*Math.sin(120*t))
  }
}
write('Chalk',chalk)
