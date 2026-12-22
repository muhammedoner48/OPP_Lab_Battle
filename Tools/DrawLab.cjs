// Rebuild the campus backgrounds and pixel-art atlas with node Tools/DrawLab.cjs.
// Canvas coordinates run downwards. Room and sprite atlas use 24 pixels per Unity unit.
const fs = require('node:fs'), path = require('node:path'), { deflateSync } = require('node:zlib')
const dir = path.join(__dirname,'../Assets/Resources/Lab')
fs.mkdirSync(dir, {recursive:true})
let W,H,pixels,ox=0,oy=0,seed=907
function canvas(w,h) { W=w; H=h; pixels=Buffer.alloc(w*h*4); origin(0,0) }
function origin(x,y) { ox=x; oy=y }
const roll = n => ((seed = (Math.imul(1664525,seed)+1013904223)>>>0) / 4294967296 * n)|0
const pick = a => a[roll(a.length)]
function box(x,y,w,h,c,a=255) {
  x = Math.round(x+ox); y = Math.round(y+oy)
  const ex=Math.min(x+w,W), ey=Math.min(y+h,H)
  for(let j=Math.max(0,y); j<ey;j++) for(let i=Math.max(0,x); i<ex;i++) {
    const k=4*(j*W+i)
    pixels[k]=c>>16; pixels[k+1]=c>>8; pixels[k+2]=c; pixels[k+3]=a
  }
}
function line(x,y,u,v,c,w=1){
  const n=Math.max(Math.abs(u-x),Math.abs(v-y),1)
  for(let i=0;i<=n;i++) box(x+(u-x)*i/n,y+(v-y)*i/n,w,w,c)
}
function oval(x,y,rx,ry,c,alpha=255){
  for(let v=-ry;v<=ry;v++){
    const span=Math.round(rx*Math.sqrt(1-v*v/((ry+.2)*(ry+.2))))
    box(x-span,y+v,2*span+1,1,c,alpha)
  }
}
function light(x,y,rx,ry,c,intensity){
  for(let j=-ry;j<=ry;j++) for(let i=-rx;i<=rx;i++) {
    const d=i*i/(rx*rx)+j*j/(ry*ry)
    if(d>=1)continue
    const k=((y+oy+j)*W+x+ox+i)*4, a=Math.round((1-d)**3*intensity*32)/32
    if(pixels[k+3]) for(let b=0;b<3;b++) pixels[k+b]=Math.round(pixels[k+b]*(1-a)+((c>>(16-b*8))&255)*a)
  }
}
function save(name){
  function be(n){ const b=Buffer.alloc(4); b.writeUInt32BE(n>>>0);return b }
  function chunk(tag,content){
    const buf=Buffer.concat([Buffer.from(tag),content])
    let crc=-1
    for(const byte of buf){ crc^=byte;for(let i=0;i<8;i++) crc=(crc>>>1)^((crc&1)?0xedb88320:0) }
    return Buffer.concat([be(content.length),buf,be(~crc)])
  }
  const raw=Buffer.alloc((4*W+1)*H)
  for(let i=0;i<H;i++) pixels.copy(raw,i*(4*W+1)+1,i*4*W,(i+1)*4*W)
  fs.writeFileSync(path.join(dir,name+'.png'),Buffer.concat([
    Buffer.from([137,80,78,71,13,10,26,10]),
    chunk('IHDR',Buffer.concat([be(W),be(H),Buffer.from([8,6,0,0,0])])),
    chunk('IDAT',deflateSync(raw,{level:9})),chunk('IEND',Buffer.alloc(0))]))
}
const dark=0x0c1529, shade=0x132138, steel=0x344964, aqua=0x68f7df, gold=0xffc674
function star(x,y,c){box(x-2,y,5,1,c);box(x,y-2,1,5,c)}
function skyline(period){
  const day=period==='Morning', dusk=period==='Sunset'
  const sky=day ? [0x3f80b5,0x599dcc,0x88c8e3,0xb5e4ec,0xffedc2,0xffdaa0,0xf8ca9f,0xeab693] :
    dusk ? [0x292852,0x54407a,0x92578c,0xd47283,0xff9873,0xffbe70,0xffdb87,0xf2af72] :
    [0x081024,0x111834,0x1b224a,0x282e5a,0x383b70,0x524776,0x76597d,0x95667d]
  for(let y=0;y<H;y++){
    const f=Math.min(6.99,Math.floor(y/4)*4/63), a=sky[f|0],b=sky[1+(f|0)]
    let c=0
    for(let i=0;i<24;i+=8)c|=Math.round(((a>>i)&255)*(1-f%1)+((b>>i)&255)*(f%1))<<i
    box(0,y,W,1,c)
  }
  for(let i=0;i<860;i++){
    const x=roll(W),y=roll(386)
    // Consume the same random sequence to keep buildings aligned during the fade.
    const color=i%21===0 ? 0 : pick([0x8389b7,0xaac7e6,0x425383,0xffe3ac])
    if(day||dusk)continue
    if(!color) star(x,y,0x98c9ed)
    else box(x,y,1,1,color)
  }
  if(day||dusk){
    const x=day?514:1456, y=day?196:249
    light(x,y,225,200,0xffdd89,.52)
    oval(x,y,42,42,0xffdf97)
    oval(x,y-1,40,40,day?0xfffce0:0xfff1bb)
  }else{
    light(516,235,178,168,0x79a5ef,.34)
    oval(516,235,36,36,0xffebbc)
    oval(518,232,33,33,0xfff5d7)
    oval(506,218,6,4,0xfcedc7);oval(527,241,5,5,0xfcedc7);oval(499,237,3,3,0xfcedc7)
  }
  const clouds=day?[0xfffbda,0xe6f5ef,0xffedc9]:dusk?[0xffb77a,0xf68b7e,0xffda92]:[0x3a4372,0x4a4a79,0x64608c]
  for(let i=0;i<68;i++){
    const x=roll(W), y=roll(200)+211
    for(let j=0;j<4;j++)box(x+roll(55),y+roll(5)*2,12+roll(70),2,pick(clouds))
  }
  // Distant campus, towers, roof aerials and scattered lit windows.
  for(let layer=0;layer<4;layer++){
    const body=(day?[0x92b6c5,0x698ca9,0x486882,0x253d58]:dusk?[0xb16273,0x794963,0x473857,0x222744]:[0x39365f,0x252a50,0x161f3b,0x0b1428])[layer]
    const side=(day?[0x789db8,0x527693,0x375572,0x1a304e]:dusk?[0x9d546e,0x603d62,0x362d51,0x161d38]:[0x2e315a,0x1a2446,0x101a32,0x081123])[layer]
    const rim=(day?[0xc0d6da,0x96b1bd,0x668aa5,0x42617a]:dusk?[0xf09477,0xb05f6c,0x794962,0x423855]:[0x60517a,0x38426b,0x2a395a,0x192942])[layer]
    for(let x=-40;x<W;){
      const w=26+layer*17+roll(38+layer*11), y=314+layer*121+roll(157)-roll(56)
      box(x,y,w,H-y,body);box(x,y,Math.floor(w*.24),H-y,side)
      box(x,y,w,3,rim);box(x+8,y-7,Math.floor(w/3),7,body)
      if(roll(3)===0){
        box(x+12,y-47,2,43,side);box(x+8,y-22,10,2,side);box(x+12,y-48,2,2,0xff918c)
        light(x+13,y-48,10,10,0xed6081,.4)
      }
      const step=6+layer*3, tint=pick([0x5075a3,0x5a9abd,0x827aae,0xf4a676])
      for(let v=y+11;v<Math.min(y+230,H);v+=step+1){
        for(let u=x+5;u<x+w-6;u+=step){
          const lit=roll(100)
          box(u,v,step-4,layer+3,lit<16?tint:lit<20?0xffcc91:lit<60?rim:side)
          if(lit<8)box(u,v,step-4,1,0xffe1ac)
        }
      }
      x+=w-1
    }
  }
  // A few nearer power lines and rooftop silhouettes.
  for(const x of [311,560,1347,1596,1845]){
    box(x,543,9,321,dark);box(x-15,560,37,5,dark)
    for(const dy of [0,13,18])for(let i=0;i<250;i++)box(x+i,559+dy+24*Math.sin(Math.PI*i/249),1,2,dark)
  }
  for(let x=0;x<W;x+=4) {
    const h=roll(20)+35+Math.round(30*Math.cos(x/51))
    box(x,H-h,4,h,0x060e1e);oval(x,H-h,10,7,0x060e1e)
  }
}
function plant(x,y){
  oval(x,y+1,13,4,0x102032)
  box(x-7,y-10,15,12,dark);box(x-6,y-9,13,10,0xa35043);box(x-4,y-9,6,9,0xd98353)
  box(x-9,y-11,19,4,0x6c3940);box(x-8,y-11,17,2,0xf7b170)
  for(let i=0;i<14;i++){
    let u=x+roll(26)-13, v=y-15-roll(15)
    line(x,y-12,u,v,0x124752,2);oval(u,v,4,3,0x0e353e)
    oval(u,v-2,3,3,pick([0x267569,0x29987e,0x208677]));box(u-2,v-4,3,1,0x70dba3)
  }
}
function room(){
  origin(W/2,H/2)
  // Structural frame, maintenance rails and dim blue porcelain tiles.
  box(-322,-334,644,690,0x070f20)
  box(-317,-330,634,676,0x1e2c49)
  for(let s of [-1,1]){
    let x=s>0?294:-318
    box(x,-324,24,656,0x0c192d)
    for(let y=-315;y<312;y+=45){
      box(x+3,y,18,40,0x263958);box(x+5,y,4,40,0x385476)
      for(let j=0;j<5;j++)box(x+11,y+6+j*5,7,3,0x10213b)
    }
  }
  box(-288,-312,576,624,0x1a293e)
  for(let y=-312;y<312;y+=24)for(let x=-288;x<288;x+=24){
    box(x,y,23,23,pick([0x253850,0x273a52,0x263951,0x24374e]))
    box(x,y,23,1,0x2f455b);box(x,y,1,23,0x2b4057)
    if(roll(6)===1)box(x+2,y+19,5,1,0x2c4058)
  }
  for(const x of [-132,132]){
    box(x-34,-201,68,461,0x1c3047)
    for(let j=-199;j<256;j+=16){
      box(x-30,j,60,14,0x20344a);box(x-29,j,58,1,0x263b50)
      if((j+199)%64===0)for(let k=-1;k<=1;k+=2)box(x+k*28,j+3,2,9,0x588e98)
    }
    for(let k of [-1,1])box(x+32*k,-200,1,458,0x367482)
  }
  for(let y=-180;y<230;y+=56){
    light(0,y,119,80,0x60c6db,.09)
    for(let x of [-216,216])light(x,y,76,64,0x68bad0,.09)
  }
  // North wall, dark green blackboard, tray and two ceiling strips.
  box(-294,-320,588,36,dark);box(-292,-316,584,23,0x3a516a)
  box(-292,-314,584,3,0x698197);box(-292,-292,584,33,0x27384d)
  for(let x=-280;x<285;x+=40)box(x,-312,2,53,0x1c2b41)
  box(-116,-304,232,52,0x141f30);box(-113,-301,226,45,0xbd8a5c)
  box(-110,-299,220,41,0x113b43);box(-109,-296,218,37,0x195056)
  box(-116,-258,232,3,0xe5b977);box(70,-260,10,2,0xe4e8cf)
  box(88,-262,13,4,0xb66d45)
  for(const x of [-62,62]){
    box(x-44,-314,88,8,0x1d293c);box(x-40,-312,80,4,0xd0fff0)
    light(x,-306,80,57,0x65f6dc,.24)
  }
  // Chalk diagrams and a terminal prompt drawn by hand.
  const chalk=0xbde3cf
  line(-94,-287,-87,-281,chalk,2);line(-87,-281,-94,-275,chalk,2);box(-82,-274,12,2,chalk)
  for(let j=0;j<5;j++){
    let x=-54+(j===0||j===4?0:8)
    for(let i=0;i<3;i++) {
      let len=roll(12)+4;box(x,-290+j*6,len,2,pick([chalk,0x62b7ac,0xffcc83]));x+=len+4
    }
  }
  for(const [x,y] of [[62,-293],[41,-272],[83,-272]]){
    box(x-12,y,25,10,0x9dcabb);box(x-10,y+1,21,8,0x19484f)
    box(x-6,y+4,13,1,0x95d3c4)
  }
  box(62,-283,1,6,chalk);box(41,-278,43,1,chalk);box(41,-278,1,6,chalk);box(83,-278,1,6,chalk)
  oval(152,-285,14,14,dark);oval(152,-285,11,11,0xf3dba8)
  line(152,-285,152,-293,shade,2);line(152,-285,157,-282,shade,2)
  for(let x=192;x<=224;x+=16){
    box(x,-300,14,38,dark);box(x+1,-299,12,32,steel);box(x+2,-296,10,1,0x7596a9)
    box(x+3,-291,8,2,0x1a273a);box(x+3,-286,8,2,0x1a273a);box(x+3,-274,2,2,aqua)
  }
  plant(-251,-246);plant(247,-248)
  // Preserve the door opening at y=9.5..12 on the east wall.
  box(278,-288,47,60,0x172338);box(280,-287,42,57,0x96734e)
  for(let i=0;i<7;i++)box(282,-285+i*8,39,7,0xc39155)
  for(let side of [-1,1]){
    const x=side===1?280:-296
    for(let y=-320;y<319;y++){
      if(side===1&&y>=-288&&y<-228)continue
      box(x,y,16,1,dark);box(x+3,y,10,1,steel);box(x+5,y,2,1,0x617490)
      if(y%36===0)box(x,y,16,2,0x101f36)
    }
    for(let y=-196;y<284;y+=112){
      box(x+1,y,14,40,dark);box(x+4,y+2,8,36,0x357e91);box(x+6,y+4,4,32,0x99f3ea)
      light(x+8,y+18,67,56,0x5aedf5,.24)
    }
    plant(258*side,296)
  }
  box(-296,303,592,23,dark);box(-293,305,586,8,0x4b6578);box(-293,306,586,2,0x7995a9)
  for(let x=-287;x<284;x+=48){
    box(x,314,44,8,0x263953);box(x,314,44,1,0x52627b)
    box(x+3,317,4,2,0x101c2d);box(x+37,317,4,2,0x101c2d)
  }
  for(let x=-220;x<=220;x+=110){
    box(x-18,308,36,4,0xffb365);light(x,310,48,43,0xffac64,.17)
  }
}
canvas(1920,864)
skyline()
room()
save('NightCampus')

// Bake the two light directions into the floor, below all actors and UI.
const atlasSeed=seed
for(const period of ['Morning','Sunset']){
  seed=907
  canvas(1920,864)
  skyline(period)
  room()
  const morning=period==='Morning'
  const ambient=morning?[13,22,24]:[22,4,12]
  const beam=morning?[255,232,158]:[255,124,50]
  for(let y=-257;y<302;y++)for(let x=-279;x<280;x++){
    const k=((y+H/2)*W+x+W/2)*4
    const distance=morning?x+279:279-x
    const offset=y+196-Math.floor(distance*(morning ? .32 : .48))
    const throughWindow=offset>=0 && offset<488 && offset%112<38 && Math.abs(offset%112-19)>2
    const strength=Math.max(0,1-distance/(morning?282:392))
    const glow=strength*(throughWindow ? .23 : .055)
    for(let i=0;i<3;i++)pixels[k+i]=Math.min(255,pixels[k+i]+ambient[i]+glow*beam[i])
  }
  save(period+'Campus')
}
seed=atlasSeed

// Atlas. Desk centers coincide with the existing box colliders.
function desk(x,y,n,faculty=false) {
  const r=faculty?65:32,top=faculty?18:14,hero=n===5
  const screen=[0x4cd6cd,0x66b7fa,0xba9af7,0x7ed4bd,0x6fa7d5,0x8affbf][n]
  box(x-r+2,y-top+8,2*r,top*2,0x0a1121,155)
  box(x-r-1,y-top,2*r+2,2*top+2,dark)
  box(x-r+1,y-top+1,2*r-2,2*top,0x674237)
  box(x-r,y-top+1,2*r,2*top-5,hero?0xe1a565:0xb17652)
  box(x-r+1,y-top+1,2*r-2,2,hero?0xffdf97:0xe6a878)
  box(x-r+2,y-top+4,2*r-4,2*top-10,hero?0xc49258:0x975e47)
  for(let i=0;i<r;i++)box(x+roll(r*2-12)-r+3,y-top+4+roll(top*2-11),roll(7)+1,1,pick([0xb2734b,0x865240,0xbb8059]))
  box(x-r,y+top-5,2*r,2,hero?aqua:0xe3a471)
  box(x-r+2,y+top-1,2*r-4,1,0x462e33)
  for(const s of [-1,1])box(x+s*(r-5),y+top-3,3,4,0x382939)
  // Rubber mat, monitor foot, glass, code lines, keyboard and mouse.
  box(x-19,y+1,40,8,0x503544);box(x-18,y+1,38,7,0x314052)
  box(x-7,y+1,14,2,0x111727);box(x-2,y-3,4,5,0x526780)
  box(x-15,y-18,30,18,0x0b1427);box(x-14,y-19,28,1,0x50617e)
  box(x-13,y-16,26,13,0x0a3047);box(x-13,y-16,26,1,screen)
  box(x-12,y-14,3,10,0x175269)
  if(hero){
    line(x-5,y-13,x-2,y-10,aqua,2);line(x-2,y-10,x-5,y-7,aqua,2)
    box(x+2,y-7,7,2,0xeaffc7)
  } else {
    for(let j=0;j<4;j++){
      const dx=x-7+roll(3),a=3+roll(5)
      box(dx,y-14+j*3,a,1,screen);box(dx+a+2,y-14+j*3,2+roll(5),1,j%3?0x8fb0cf:gold)
    }
  }
  box(x+9,y-2,2,1,screen)
  light(x,y-9,29,23,screen,hero?.26:.12)
  box(x-11,y+3,23,5,dark)
  for(let j=0;j<2;j++) for(let k=0;k<7;k++)box(x-10+k*3,y+3+j*2,2,1,j?0x849aab:0xb1c0c7)
  box(x+15,y+2,4,5,0x9dabb9);box(x+16,y+2,2,2,0x506380)
  if(n%2||faculty){
    box(x-27,y-5,10,12,0x583848);box(x-26,y-6,9,11,0xeed9aa)
    box(x-25,y-5,7,2,0xef9163);box(x-25,y-1,5,1,0x9c937d);box(x-25,y+1,6,1,0x9c937d)
  }
  if(n===0||n===2||hero||faculty){
    box(x+19,y-7,9,4,0x673f3e);box(x+20,y-11,6,7,n===2?0xc35457:0xeac59c)
    box(x+21,y-11,4,2,0x412e3b);box(x+26,y-9,2,3,0xeac59c)
  }
  if(faculty){
    for(let j=0;j<4;j++) {
      const bx=x-51+(j%2)*3,by=y+4-5*j
      box(bx,by,18,5,[0xb45447,0x1c6d76,0xdf9952,0x344066][j])
      box(bx+3,by+1,14,2,0xffdfad)
    }
    plant(x+48,y+7)
  }
}
function person(x,y,n,pose={}){
  const hero=n===0
  const coats=[0x1bcabf,0x527cb1,0xb95a5b,0x725daf,0x388a89,0xd18b4e,0x506085,0x468964]
  const hair=[0x443048,0x242237,0x582f39,0x382f48,0x935442,0x25223b,0x503541,0x282336]
  const shine=[0x815061,0x444566,0x905247,0x64577c,0xe19255,0x48476b,0x815652,0x4c405d]
  const jacket=coats[n], skin=n===6?0xae6952:0xe79469
  const long=n===2||n===6,phones=hero||n===3
  oval(x,y+12,15,4,0x071024,152)
  box(x-10,y+7,20,6,dark);box(x-13,y+4,26,6,dark)
  // Bent arms resting on either side of the chair.
  for(let s of [-1,1]){
    const dx=x+(s>0?7:-12)
    box(dx,y-3,5,5,skin);box(dx-1,y,7,10,dark);box(dx,y,5,8,jacket)
    box(dx,y+6,4,2,hero?0xd9fff5:0x37496b)
  }
  box(x-9,y-1,18,13,dark);box(x-8,y,16,11,jacket)
  box(x-7,y-1,14,3,skin);box(x-6,y+2,12,2,dark)
  box(x-7,y+3,14,7,jacket)
  for(let i=0;i<4;i++)box(x-6+i,y+3+i,12-i*2,1,hero?0x71ffe3:0x354869)
  box(x-4,y-2,8,5,skin)
  const chairX=x,chairY=y
  if(pose.pen){
    // Cream notebook, blue ruled lines and a hand moving across the page.
    box(x+9,y-17,14,18,dark);box(x+10,y-16,12,16,0xffedbd)
    for(let row=0;row<4;row++)box(x+12,y-13+3*row,8,1,0x80adb8)
    const u=x+12+pose.pen, v=y-10+((pose.pen>>1)%2)
    box(x+11,y-14,8,1,steel);box(x+11,y-11,pose.pen,1,steel)
    line(x+9,y+3,u,y-5,dark,5);line(x+10,y+3,u+1,y-5,jacket,3)
    box(u-1,v+2,5,5,skin);line(u,v,u+3,v+4,dark,2);line(u+1,v,u+4,v+3,gold)
  }
  x-=pose.turn||0
  y-=pose.nod||0
  // Dark outline and layered locks of hair. Students face the monitors.
  oval(x,y-7,9,8,dark);box(x-9,y-9,18,8,dark)
  box(x-9,y-6,18,4,skin)
  oval(x,y-8,8,7,hair[n]);box(x-7,y-6,14,6,hair[n])
  if(n===4||n===7)oval(x+4,y-14,5,4,hair[n])
  if(n===1||hero||n===5){
    for(let d=-6;d<7;d+=3)line(x+d,y-11,x+d+2,y-15-roll(3),hair[n],3)
  }
  if(long) {
    box(x-8,y-4,16,9,hair[n]);box(x-6,y+4,12,2,hair[n]);box(x-6,y-4,2,7,shine[n])
  }
  box(x-6,y-12,12,2,shine[n]);box(x-4,y-14,7,2,shine[n])
  box(x-7,y-10,4,2,shine[n]);box(x+2,y-10,3,1,shine[n])
  if(phones) {
    for(let s of [-1,1]){
      box(x+8*s-2,y-9,5,8,dark);box(x+8*s-1,y-8,3,6,hero?gold:0xf48794)
      box(x+8*s-1,y-12,2,4,dark);box(x+6*s-1,y-14,3,3,dark)
    }
    box(x-6,y-15,13,2,dark);box(x-4,y-15,8,1,0x899ab3)
  }
  if(pose.turn){
    const w=pose.turn*2
    box(x-9,y-8,w+1,8,dark);box(x-8,y-8,w,7,skin)
    box(x-9,y-6,2,3,skin);box(x-8,y-7,2,3,dark)
    box(x-8,y-8,w,1,shine[n]);box(x-8,y-2,3,1,0x873949)
    if(w>4){box(x-9,y-7,6,4,dark);box(x-8,y-6,3,2,0xb0f5fc);box(x-3,y-6,3,1,dark)}
  }
  x=chairX;y=chairY
  box(x-10,y+8,20,7,dark);box(x-9,y+8,18,5,0x314669)
  box(x-8,y+8,16,1,hero?aqua:0x577289);box(x-4,y+13,8,2,0x1a293f)
  if(hero){box(x-3,y+10,6,2,0xfbde77);box(x-1,y+9,2,4,0xfbde77)}
}
canvas(512,256)
for(let i=0;i<6;i++)desk(40+80*i,24,i)
desk(72,80,0,true)
for(let i=0;i<8;i++)person(20+i*40,132,i)
oval(172,71,17,5,0x060e1b,141)
for(let i=0;i<2;i++){
  line(199,61+i*6,206,67+i*6,0x032a37,4);line(206,67+i*6,213,61+i*6,0x032a37,4)
  line(200,61+i*6,207,67+i*6,aqua,2);line(207,67+i*6,214,61+i*6,aqua,2)
}
box(240,49,8,60,dark);box(241,50,6,58,0xa25941);box(241,50,2,58,0xffba62)
box(243,52,3,53,0xdd8649);box(240,96,5,3,0xffdf91);box(240,50,8,3,0xffc778)
// Headset portrait for the status bar.
origin(366,102)
oval(0,19,20,17,0x0d807d);oval(0,20,16,13,0x27cdb1)
box(-6,4,12,11,0xb76958);box(-11,-12,22,20,0xf0ae7a);box(-8,7,16,4,0xed9767)
box(-14,-3,28,6,0xd98665);box(-10,-5,20,9,0xf5b17d)
for(let x of [-7,4]){
  box(x,-3,4,5,dark);box(x,-3,1,2,0xffffff);box(x-1,-5,6,1,0x582f36)
}
box(-2,6,5,1,0x7e3f3d);box(1,5,3,1,0x7e3f3d)
oval(0,-13,14,8,0x30233e);box(-12,-15,3,13,0x30233e);box(9,-15,3,13,0x30233e)
for(let i=-10;i<=7;i+=5)line(i,-8,i+4,-17-roll(5),0x473249,4)
box(-8,-16,13,2,0x875668);box(-10,-14,6,2,0x875668)
for(const s of [-1,1]){
  box(s*13-2,-7,5,11,dark);box(s*13-1,-6,3,9,gold)
  box(s*13-1,-15,2,8,dark);box(s*10-1,-18,4,4,dark)
}
box(-9,-20,19,2,dark);box(-6,-20,12,1,0x7487a4)

// Four 48px frames per classmate. Keep the chair fixed in every pose.
origin(0,0)
for(let i=0;i<4;i++){
  const x=24+i*48
  person(x,184,3,{nod:[0,2,4,5][i]})
  if(i>=2){
    const u=x+12,v=174-i*3
    box(u,v,9,2,aqua);line(u+7,v+1,u,v+7,aqua,2);box(u,v+8,9,2,aqua)
  }
  person(192+x,184,4,{pen:[1,3,5,7][i]})
  person(x,232,6,{turn:i})
}
// 24 px/unit like the rest of the atlas. Pear variants share a one-unit frame.
for(let ice of [true,false]){
  origin(ice?400:424,176)
  const rim=ice?0x0c3e76:0x821937, mid=ice?0x339fea:0xf14624
  const fill=ice?0x70e5ff:0xffa127,shine=ice?0xf6ffff:0xffef71
  line(12,8,15,2,dark,2);line(12,7,15,2,0xc88449)
  line(14,5,10,2,rim,2);box(9,2,4,2,fill)
  for(let j=0;j<15;j++){
    const r=[2,3,4,4,4,5,6,7,8,8,8,7,7,5,3][j]
    box(12-r,7+j,2*r+1,1,dark)
    if(j===0||j===14)continue
    box(13-r,7+j,2*r-1,1,rim)
    box(13-r,7+j,2*r-2,1,mid)
    if(j<12)box(13-r,7+j,r,1,fill)
  }
  if(ice){
    line(12,10,12,18,shine);line(9,12,15,16,shine);line(9,16,15,12,shine)
    star(6,8,shine);box(16,17,2,1,fill)
  }else{
    for(let x of [5,16]){line(x,13,x+1,6,mid,2);line(x,12,x+1,9,fill)}
    oval(12,17,4,3,fill);line(12,16,13,11,fill,2)
    oval(12,18,2,1,shine);box(12,15,1,3,shine)
  }
}
origin(0,0)
save('LabDetails')

// Lab desktop. The left shore stays dark behind the shortcuts.
seed=821
canvas(680,337)
const skyColors=[0x101733,0x172550,0x27376b,0x3f5287,0x6966a0,0xb979a3,0xee929c,0xffbd91]
function blend(a,b,t){
  let c=0
  for(let k=0;k<=16;k+=8)c|=Math.round(((a>>k)&255)*(1-t)+((b>>k)&255)*t)<<k
  return c
}
for(let y=0;y<222;y++){
  const h=Math.floor(y/3)*3/32,i=h|0
  box(0,y,W,1,blend(skyColors[i],skyColors[i+1],h-i))
}
for(let i=0;i<260;i++){
  const x=roll(W),y=roll(144)
  if(i%30===0)star(x,y,0xffdeb5)
  else box(x,y,1,1,pick([0xc7bedd,0x8eadcc,0x5f6e9c]))
}
light(414,138,137,122,0xffada0,.38)
oval(414,138,39,39,0xffcc91)
oval(414,136,38,37,0xffeac0)
for(let i=0;i<38;i++){
  const x=roll(W),y=104+roll(86)
  const c=blend(0x65609b,0xffac98,(y-104)/90)
  for(let j=0;j<5;j++)box(x+roll(42),y+roll(4)*2,8+roll(46),2,c)
}
function peak(x,y,w,c,shade){
  for(let i=-w;i<=w;i++){
    const top=y+Math.floor(Math.abs(i)*.63+Math.sin(i/5)*2+Math.sin(i/12)*5+roll(3))
    box(x+i,top,1,222-top,i<0?c:shade)
    if(Math.abs(i)<w*.25)box(x+i,top,1,roll(4)+2,i<0?0xe6a0ac:0x9f80a6)
  }
}
for(const [x,y,w] of [[80,96,170],[208,141,132],[318,119,150],[494,143,134],[602,88,158]])
  peak(x,y,w,0x77679a,0x57538a)
for(let x=0;x<W;x++){
  const y=183+Math.floor(15*Math.sin(x/51)-12*Math.cos(x/29))+roll(4)
  box(x,y,1,222-y,0x343d6a)
}
for(let y=222;y<H;y++){
  box(0,y,W,1,blend(0x766799,0x152748,(y-222)/115))
  for(let i=0;i<22;i++)box(roll(W),y,roll(21),1,pick([0x474f83,0x364975,0x293d66]))
  if(y%3!==0)box(414-roll(26),y,roll(38)+4,1,blend(0xffc095,0x37446d,(y-222)/115))
}
function pine(x,y,h,c){
  box(x-1,y-h,3,h,c)
  for(let d=0;d<4;d++)for(let j=0;j<h*.29;j++){
    const r=Math.floor(j*(.32+.065*d))
    box(x-r,y-h+Math.floor(.185*d*h)+j,r*2+1,1,c)
  }
}
for(let side of [0,1]){
  for(let u=0;u<340;u++){
    const x=side?W-1-u:u,y=188+Math.floor(u*.16+7*Math.sin(u/32))
    const shore=236+Math.floor(u/40)
    box(x,y,1,shore-y,0x1b2e56)
    if(roll(7)===0)pine(x,Math.min(y+2,shore),12+roll(38),0x1b2e56)
  }
}
// Lit cabin above the eastern shore.
box(523,202,43,24,0x482f50);box(523,202,43,3,0x111e38)
for(let i=0;i<17;i++)box(540-i,186+i,10+2*i,1,0x172440)
for(let x of [528,542,555]){box(x,208,7,9,0xffb873);box(x+3,208,1,9,0x633d59)}
light(545,213,44,29,0xffb067,.26)
for(let side of [0,1])for(let u=0;u<285;u++){
  const x=side?W-u-1:u, y=235+Math.floor(u*.35+9*Math.cos(u/25))
  box(x,y,1,H-y,0x0c1830)
  if(roll(10)===0)pine(x,y+5,26+roll(Math.max(5,138-u*.56)),0x0c1830)
}
for(let x=0;x<308;x++)for(let y=0;y<H;y++){
  const k=4*(y*W+x),a=.73*Math.min(1,(308-x)/140)
  for(let i=0;i<3;i++)pixels[k+i]=Math.round(pixels[k+i]*(1-a)+[7,14,37][i]*a)
}
save('Desktop')

canvas(288,32)
origin(32,0)
box(1,4,30,25,dark);box(2,5,28,22,aqua)
box(4,10,24,15,0x153344)
for(let j=0;j<3;j++)box(5+j*4,7,2,1,dark)
line(7,13,11,17,aqua,2);line(11,17,7,21,aqua,2);box(15,21,8,2,aqua)
origin(64,0)
box(4,2,24,29,dark);box(5,3,22,26,0xe5944f);box(8,3,18,24,0xffd489)
box(11,8,13,9,0xfff3cd);box(13,10,9,2,0x896070);box(13,14,6,1,0x896070)
for(let y=6;y<28;y+=5)box(3,y,5,2,0xe5e8fb)
origin(96,0)
box(5,7,22,23,dark);box(7,8,18,20,0x91a8cc);box(8,10,14,17,0xd5edff)
for(let x=10;x<23;x+=5)box(x,13,2,11,0x5c7397)
box(12,2,8,4,0xc9ddf4);box(3,5,26,5,dark);box(4,6,24,2,0xebf8ff)
origin(0,0)
for(let x of [3,17])for(let y of [3,17])box(x,y,11,11,x===y?aqua:0x93caff)
// Chat shortcut and matching headshots for the three animated seats.
origin(128,0)
oval(16,15,14,13,0xe6fff7);box(3,22,8,7,0xe6fff7)
oval(16,15,12,11,0x1abe86);box(5,21,7,5,0x1abe86)
for(let x of [9,15,21])box(x,14,3,3,0xffffff)
for(let i=0;i<3;i++){
  origin(192+32*i,0)
  const hair=[0x382f48,0x935442,0x503541][i], coat=[0x8364d0,0x36b6a1,0x507dc4][i]
  const skin=i===2?0xc07b5c:0xf3ae77
  box(0,0,32,32,[0x483971,0x316568,0x344b77][i])
  if(i===1)oval(21,6,5,5,hair)
  oval(16,14,11,11,hair)
  if(i===2)box(5,13,23,16,hair)
  oval(16,32,13,8,coat);box(13,21,6,6,skin)
  box(8,10,16,11,skin);box(10,21,12,3,skin)
  for(let x of [11,19]){
    box(x,14,2,3,dark);box(x,14,1,1,0xffffff)
    if(i===2){box(x-2,12,7,1,dark);box(x-2,13,1,5,dark);box(x+4,13,1,5,dark);box(x-2,18,7,1,dark)}
  }
  box(14,20,4,1,0x7b3840);box(8,9,5,3,hair);box(19,9,5,2,hair)
  box(11,6,10,2,[0x716197,0xe19255,0x815652][i])
  if(i===0){box(7,4,18,2,dark);for(let x of [4,24]){box(x,12,4,8,dark);box(x+1,13,2,6,0xf48794)}}
}
origin(160,0)
box(4,1,24,30,dark);box(5,3,22,27,0xffecd5);box(5,2,22,25,0xbc4556)
box(8,2,19,23,0xff806b);box(11,6,13,14,0xfff4db)
line(14,9,20,16,0xb3374d,2);line(20,9,14,16,0xb3374d,2)
for(let y=5;y<26;y+=5)box(3,y,5,2,0xdbeaff)
box(20,24,4,7,aqua)
save('DesktopIcons')

// One texture for the whole bezel. The transparent opening is exactly 1360 x 736 UI units.
canvas(708,406)
function bevel(inset,radius,color){
  for(let y=inset;y<H-inset;y++){
    const step=Math.max(0,radius-Math.min(y-inset,H-1-inset-y))
    const x=inset+step
    box(x,y,W-2*x,1,color)
  }
}
bevel(0,7,0x080e19)
bevel(2,6,0x536378)
bevel(3,5,0x303e51)
bevel(5,4,0x202c3b)
box(7,4,694,1,0x64788e)
box(4,10,1,382,0x45566b);box(702,10,2,386,0x142030)
box(9,10,690,377,0x0a101d)
box(12,12,684,372,0x020713)
box(14,14,680,368,0,0)
box(12,384,684,1,0x4b5e71)
box(9,386,690,1,0x344457)
box(7,400,694,3,0x111b28)
box(8,403,692,1,0x0b1320)
// Camera and mic above the screen.
box(339,3,30,8,0x152131);box(342,4,24,6,0x0a121f)
oval(354,7,3,3,0x415975);oval(354,7,2,2,0x121c2b)
box(353,6,2,1,0x95cae1);box(362,6,1,2,0x536e8b)
for(let start of [33,568])for(let i=0;i<36;i++){
  box(start+i*3,390,1,7,0x425268);box(start+i*3,390,1,6,0x0a1321)
}
// Recessed OPP wordmark and power LED.
for(let i=0;i<3;i++){
  let x=338+i*12
  box(x,389,9,3,0xb0c4d5);box(x,389,3,9,0xb0c4d5)
  box(x+6,389,3,i?6:9,0xb0c4d5);box(x,i?393:395,9,3,0xb0c4d5)
}
box(683,390,11,6,0x0b1421);box(685,392,7,2,aqua)
light(688,393,10,6,aqua,.43)
save('Monitor')

// Second course effects, kept on separate layers from the professor's sprite sheet.
canvas(192,128)
function prism(cx,cy,r){
  for(let y=-r;y<=r;y++){
    const span=Math.round((r-Math.abs(y))*.62)
    box(cx-span-1,cy+y,span*2+3,1,0x30194c)
    box(cx-span,cy+y,span+1,1,y<0?0xffdf99:0xf367bc)
    box(cx+1,cy+y,span,1,y<0?0xed76f7:0x8836de)
    if(Math.abs(y)<r*.64)box(cx,cy+y,1,1,0xfff8db)
  }
}
for(let y=-63;y<=63;y++)for(let x=-63;x<=63;x++){
  const d=Math.hypot(x,y), a=Math.atan2(y,x)
  const glow=Math.max(0,1-d/64)
  if(glow>0)box(64+x,64+y,1,1,0x521190,Math.round(172*Math.sqrt(glow)))
  if(d>40&&d<53)box(64+x,64+y,1,1,0x672fbb,Math.round(196*(1-Math.abs(46-d)/7)))
  if(Math.cos(8*a)<.94 && Math.abs(d-46)<1.4)box(64+x,64+y,1,1,0xc070ff)
  if(Math.cos(8*a)<.74 && Math.abs(d-48)<.55)box(64+x,64+y,1,1,0xffb6ea)
  if(Math.cos(8*a)>.11 && Math.abs(d-40)<.8)box(64+x,64+y,1,1,0x9a6aff)
  if(Math.cos(40*a)>.88 && d>=51 && d<54)box(64+x,64+y,1,1,0xe8a2ff)
}
for(let j=0;j<8;j++){
  const a=j*Math.PI/4
  prism(64+Math.round(46*Math.cos(a)),64+Math.round(46*Math.sin(a)),j%2?4:6)
}
origin(128,0)
prism(12,12,10)
for(let y=-10;y<=10;y++)for(let x=-31;x<=31;x++){
  const d=Math.hypot(x/31,y/10)
  if(d<1)box(32+x,42+y,1,1,0x41115d,150)
  if(d<1&&d>.86)box(32+x,42+y,1,1,0xcd75ff)
  if(d<.71&&d>.61)box(32+x,42+y,1,1,0xff96e0)
}
origin(128,64)
for(let j=0;j<3;j++){
  const c=[0x241231,0x942ad6,0xdb51fd][j]
  oval(16,21,11-j,10-j,c);oval(16,14,7-j,8-j,c)
}
oval(13,18,3,5,0xffa2dc);box(12,16,2,3,0xfff7da)
line(16,9,19,2,0x402144,2);line(17,8,20,2,0xffc464)
line(17,5,10,2,0x9f2cd6,3);line(17,5,10,2,0xff86ff)
box(21,19,2,6,0xffd68f);box(19,21,6,2,0xffd68f)
save('BossDusk')

// Two-line arcade wordmark, with a stepped shadow and a bright top edge.
canvas(310,130)
const glyphs = {
  O:[14,17,17,17,17,17,14], P:[30,17,17,30,16,16,16],
  L:[16,16,16,16,16,16,31], A:[14,17,17,31,17,17,17],
  B:[30,17,17,30,17,17,30], T:[31,4,4,4,4,4,4], E:[31,16,16,30,16,16,31]
}
function wordmark(word,y,scale,top,base){
  for(const [dx,dy,pad,color] of [[1,6,3,0x070c20],[0,3,2,0x17365a],[0,0,2,0x070c20],[0,0,0,0]]){
    let x=5
    for(const ch of word){
      if(ch===' '){x+=scale*3;continue}
      glyphs[ch].forEach((bits,row)=>{
        for(let j=0;j<5;j++)if(bits & (16>>j))
          box(x+dx+j*scale-pad,y+dy+row*scale-pad,scale+2*pad,scale+2*pad,color||(row<4?top:base))
      })
      x+=6*scale
    }
  }
}
wordmark('OPP LAB',4,7,0xfff8df,0xffd8a0)
wordmark('BATTLE',63,8,0x86ffdc,0x45d3c6)
save('LabTitle')
