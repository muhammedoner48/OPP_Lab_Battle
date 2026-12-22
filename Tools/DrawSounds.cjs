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

// Original eight-bar electric piano loops. Wrap note tails around the loop point.
function score(name, bpm, chords, tune, lesson = false, once = false) {
  const beat = 60/bpm, data = new Float32Array(Math.round(rate*beat*4*chords.length))
  function note(key, start, length, gain, bell = false) {
    const hz = 440*2**((key-69)/12), off = Math.round(start*beat*rate)
    const duration = length*beat
    for(let i=0;i<duration*rate;i++){
      const t = i/rate, p = tau*hz*t, index = off+i
      if(once && index>=data.length) break
      const env = Math.min(1,t/.014,(duration-t)/.15)*Math.exp(-(bell?3.4:1.45)*t/duration)
      data[index%data.length] += gain*env*(Math.sin(p+.38*Math.exp(-6*t)*Math.sin(2*p))
        + (bell?.27:.09)*Math.sin(2.002*p)+.045*Math.sin(3*p))
    }
  }
  chords.forEach(([bass,...voicing],bar)=>{
    const b = bar*4
    note(bass,b,3.8,.21)
    voicing.forEach((key,i)=>note(key,b+i*.045,4.5,.085))
    if(!lesson && !once) {
      note(bass+12,b+2.5,1.35,.12)
      note(voicing[1],b+1.5,.72,.075,true)
    }
    tune[bar].forEach(([at,key,len])=>note(key,b+at,len,.24,true))
  })
  if(once) for(let i=0;i<rate*.35;i++) data[data.length-1-i]*=i/(rate*.35)
  write(name,data)
}
const harmony = [[41,57,60,64],[43,55,59,62],[40,55,59,64],[45,55,60,64],
  [38,53,57,60],[43,53,59,62],[36,52,55,59],[36,52,57,62]]
score('Welcome',96,harmony,[
  [[0,69,1.4],[1,72,1],[1.75,76,2.2]],[[.5,74,1.7],[2,71,1],[3,67,1.4]],
  [[0,64,2],[2,67,1],[2.75,71,1.2]],[[0,72,2.8],[3.5,69,.6]],
  [[0,65,1.5],[1,69,1.5],[2,72,2.3]],[[.5,71,1.2],[1.5,69,1],[2.5,67,2]],
  [[0,64,1.5],[1,67,1],[2,72,2.6]],[[1,69,1.5],[2.5,67,1.4]]])
score('Study',72,harmony,[
  [[1.5,64,2.6]],[],[[.5,67,2.2],[2.5,64,1.5]],[[1,60,2.5]],
  [],[[2,62,2.7]],[[1,64,2],[3,67,1.8]],[]],true)
score('NextCourse',144,[[41,57,60,64],[36,55,60,64]],
  [[[0,65,1],[1,69,1],[1.5,72,1],[2.5,74,1.5]],[[0,76,2],[1,79,3]]],false,true)
write("Dusk",require("./Dusk.cjs")(rate))

const keys = new Float32Array(Math.round(rate*.69))
for(const start of [0,.09,.23,.46,.54]){
  const pitch=580+start*390
  for(let j=0;j<rate*.058;j++){
    seed=(Math.imul(seed,1664525)+1013904223)>>>0
    const t=j/rate
    keys[Math.round(start*rate)+j] = Math.min(1,t/.001)*Math.exp(-99*t)*
      (.36*(seed/2147483648-1)+.45*Math.sin(tau*pitch*t)+.22*Math.sin(tau*213*t))
  }
}
write('Keys',keys)
