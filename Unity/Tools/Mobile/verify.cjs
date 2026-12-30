const { chromium }=require(process.env.PLAYWRIGHT_MODULE||'playwright-core');
(async()=>{
const browser=await chromium.launch({channel:'msedge',args:['--enable-unsafe-swiftshader']});
try{
const p=await browser.newPage({viewport:{width:390,height:844},isMobile:true,hasTouch:true});p.setDefaultTimeout(17000);
p.on('pageerror',e=>{console.log('ERROR',e.message.slice(0,300));process.exitCode=1});
await p.goto(require('url').pathToFileURL(require('path').resolve('outputs/ROOM_INFINITY_Mobile.html')).href);
let shot=async i=>{await p.waitForTimeout(400);await p.screenshot({path:'work/web'+i+'.png'})};
let tap=id=>p.locator('[data-id="'+id+'"]').tap();
await p.evaluate(()=>{window.sightings=[];const d=draw;draw=function(id,...args){if(id==='FxCloud')window.sightings.push(mode);d(id,...args)}});
await shot(0);console.log(await p.evaluate(()=>[Object.keys(models),t,gl.getError()]));
await tap('start');await p.fill('#name','小夢');await tap('confirm');await tap('d0');await shot(1);
const touch=await p.context().newCDPSession(p);
const pad=await p.locator('#pad').boundingBox();
await touch.send('Input.dispatchTouchEvent',{type:'touchStart',touchPoints:[{x:pad.x+pad.width*.36,y:pad.y+8}]});
await p.waitForSelector('#use:visible');
await touch.send('Input.dispatchTouchEvent',{type:'touchEnd',touchPoints:[]});
await tap('use');console.log('touch',await p.evaluate(()=>mode));
await p.evaluate(()=>{move=[0,-1]});await p.waitForFunction(()=>mode=='return');await shot(8);await p.waitForFunction(()=>mode=='room');await shot(9);
console.log(await p.evaluate(()=>{
function assert(x){if(!x)throw Error(mode+' '+phase+' '+action+' '+dist)}
for(diff=0;diff<3;diff++){
 reset();move=[-.35,.93];for(let i=0;i<4;i++)update(.08);interact();assert(mode=='room');
 move=[0,-1];for(let i=0;i<5;i++)update(.09);assert(mode=='return');t+=2;update(.05);
 for(let j=0;j<3;j++){
 for(let point of pts[phase]){player=point.slice();interact()}assert(book);book=false;render();player=targets[phase].slice();interact();update(1);
 if(!j){clock=target;freeze=0;stop();assert(fixed&&!open);minute=mt;freeze=0;stop()}
 else if(j==1){for(let i=0;i<order.length;i++){let k=order.indexOf(goal[i]);choose(i);choose(k)}submit()}
 else{while(dial[1]!=code[1])choose(1);submit()}
 assert(open);update(1);player=targets[2].slice();interact();assert(mode=='door');t+=2;update(.05)
 }
 assert(mode=='stairs');for(let i=0;i<110&&mode=='stairs';i++){move=[0,diff==2?0:1];t+=.08;update(.08)}
 assert(mode==(diff==2?'lost':'win'))
}
diff=2;return 'PASS 3'
}));await shot(2);await tap('retry');await p.evaluate(()=>{diff=0;reset();respawn();phase=0;zoom=true;focus=1;render()});await shot(3);await p.evaluate(()=>{gap=6.5;road=side=0;setMode('stairs')});await shot(4);await tap('rear');await shot(10);
for(let i=1;i<=2;i++){await p.evaluate(j=>{diff=2;reset();respawn();phase=j;focus=1;zoom=true;render()},i);await shot(4+i)}
await p.evaluate(()=>{book=true;pages=3;render()});await shot(7);
const modes=await p.evaluate(()=>[...new Set(window.sightings)].sort());
const assert=require('node:assert/strict');
assert.deepEqual(modes,['lost','return','stairs']);assert.equal(await p.evaluate(()=>gl.getError()),0);console.log('Verified cloud states',modes);
}finally{await browser.close()}
})().catch(e=>{console.log(String(e).slice(0,450));process.exitCode=1})
