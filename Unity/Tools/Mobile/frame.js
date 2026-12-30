function update(dt){
 let x=move[0]+(keys.d||0)-(keys.a||0),z=move[1]+(keys.w||0)-(keys.s||0),l=max(1,hypot(x,z));x/=l;z/=l;
 const age=t-stageTime;
 if(mode=='door'&&age>1.35){
  if(phase<2){phase++;pages=0;open=false;respawn()}
  else{road=side=0;gap=6.5;setMode('stairs')}return
 }
 if(mode=='stairs'){
  let old=road;road=max(0,road+z*dt*4.9);side+=x*dt*3.6;
  if(abs(side-bend(road))>1.5){road=max(0,road-1.45);side=bend(road)}
  gap+=road-old-(age>2?2.55+.41*diff:0)*dt;
  $('tip').textContent='出口 '+max(0,26-road).toFixed(1)+' m　夢魘 '+gap.toFixed(1)+' m';
  if(gap<=.88)setMode('lost');else if(road>=26){seconds=Math.floor((performance.now()-started)/1000);setMode('win')}return
 }
 if(mode=='return'){if(age>1.5)respawn();return}
 if(!['room','cage'].includes(mode))return;
 freeze=max(0,freeze-dt);
 if(!freeze&&!book){
  if(!fixed)clock=(clock+dt*(1.15+.33*diff))%12;
  if(!open&&!phase)minute=(minute+dt*(1.75+.37*diff))%12
 }
 focus=clamp(focus+(zoom?1:-1)*dt*1.28,0,1);
 if(!focus&&!zoom&&!book){
  let a=player[0]+(x*cos(yaw)+z*sin(yaw))*3.1*dt,b=player[2]+(z*cos(yaw)-x*sin(yaw))*3.1*dt;
  if(mode=='cage'){a=clamp(a,-1.1,1.1);b=clamp(b,-3.89,-1.68)}
  else{
   if(abs(a)>4||b< -4.1||b>3.75){setMode('return');return}
   if(a> -1.82&&a<1.46&&b>-.01&&b<2.02){if(player[2]<=-.01||player[2]>=2.02)b=player[2];else a=player[0]}
   if(b>2.7&&a<-.44)b=2.7;if(b>-.26&&a>3.23)a=3.23
  }
  player=[a,1.61,b]
 }
 locate();
 $('stats').textContent=levels[diff]+'　'+(mode=='cage'?'牢籠':'第 '+(phase+1)+' 夜　殘頁 '+((pages&1)+(pages>>1))+'/2')+'　'+stamp(Math.floor((performance.now()-started)/1000));
 $('tip').textContent=t<until?msg:help?(mode=='cage'?'金光透過欄杆。':open?'走向門上的綠光。':pages!=3?'找會發光的殘頁，線索記在筆記裡。':['短針先停，長針隨後。','兩兩交換，復原記憶。','讓符號回到各自的位置。'][phase]):zoom?['輕觸停止轉動','選兩件物品交換','輕觸左右轉盤'][phase]:'左側移動　右側滑動轉頭';
 if($('use')){$('use').hidden=!near()||focus>0;$('use').textContent=choices[action];$('distance').textContent=dir+'　'+dist.toFixed(1)+' m'}
}
function hands(x,y,z,h,m,s){
 for(let j of [0,1]){
 let a=(j?m:h)*PI/6,r=(j?.45:.28)*s;
 box([x+sin(a)*r/2,y+cos(a)*r/2,z-.026*j],[s*(j?.043:.069),r,.022],j?0x1458ac:0x221628,-a)}
 orb([x,y,z-.06],[.095*s,.095*s,.055],0xbb7031)
}
const glyphs=[
   [6,15,-6,13,-13,4,-11,-8,0,-15,11,-10,1,-8,-4,1,-2,10,6,15],
   [0,16,4,5,16,5,6,-2,10,-14,0,-7,-10,-14,-6,-2,-16,5,-4,5,0,16],
   [0,14,10,10,14,0,10,-10,0,-14,-10,-10,-14,0,-10,10,0,14],
   [-17,-12,-6,12,0,1,6,15,17,-12,-17,-12],
   [-16,7,-8,1,0,7,8,1,16,7,16,-5,8,-11,0,-5,-8,-11,-16,-5],
   [-12,-13,-12,1,-5,10,13,15,11,-1,3,-11,-12,-13,5,7]
 ];
function room(age){
 gl.uniform1f(U.crack,1);draw('Shell');gl.uniform1f(U.crack,0);
 for(let i=0;i<25;i++)box([3.87*sin(i*8),4.18+.64*cos(i*4)+.12*sin(t+i),3.75+.43*cos(i)],[.37,.18,.24],i%2?0xa37471:0x704758,i+.15*t);
 box([0,-.11,-2.56],[8.15,.16,3.45],0x603a40);
 for(let m of ['Radio','Photo','Clock'])draw(m);
 hands(.35,2.52,3.30,clock,minute,1);hands(1.55,2.96,3.67,target,mt,.32);
 let swinging=mode=='door'?-min(1,age)*1.49:0;
 draw('Door',[2.07,0,3.84],unit,0,0,swinging);
 if(!swinging)for(let j=0;j<2;j++){
 let x=2.74+.43*j,c=open?0x49ffad:0xff483f;
 ring(x,1.66,3.55,.17,c);
 let path=glyphs[phase===2?dial[j]:j];
 for(let k=2;k<path.length;k+=2){
  let a=path[k-2],b=path[k-1],dx=path[k]-a,dy=path[k+1]-b;
  box([x+(a+dx*.5)*.0058,1.66+(b+dy*.5)*.0058,3.51],[hypot(dx,dy)*.0058+.008,.016,.015],0xffde88,Math.atan2(dy,dx))
 }}
 for(let i=0;i<order.length;i++){
  let x=-.18+(i-(order.length-1)/2)*[.68,.585,.51][diff],y=1.22+(select==i?.15:0);
  draw('Pad',[x,1.21,.78]);
  draw(['Book','Key','Cup','Lamp','FxFrame'][order[i]],[x,y,.78])
 }
 if(!diff)draw('Lamp',[.85,1.21,1.43]);
 if(mode=='room'&&!zoom)pts[phase].forEach(([x,y,z],i)=>{
  if(pages&(1<<i))return;y+=.08*sin(2*t+i);
  box([x,y,z],[.28,.36,.025],0xffdf97,.16);draw("FxSeal",[x,y,z],unit,0,.16);
  for(let n of [-1,1])for(let j=0;j<3;j++)box([x,y+j*.044+.01,z+n*.019],[.18,.014,.006],0x934928,.16);
  for(let k=0;k<6;k++)orb([x+.25*sin(t+k),y+.32*cos(t+k),z+.1*sin(k)],[.03,.03,.03],0xffefac)
 });
 if(mode=='cage'){
  for(let d of [-1,1]){
   for(let i=-4;i<=4;i++){
    draw('FxBar',[.34*i,1.53,-2.77+1.35*d]);
    draw('FxBar',[1.35*d,1.53,-2.77+.34*i])}
   for(let y of [.21,2.88]){
    box([0,y,-2.77+1.35*d],[2.79,.09,.115],0xc18c50);
    box([1.35*d,y,-2.77],[.115,.09,2.79],0xc18c50)}
  }
  draw('FxCageKey',[-.55,1.36+.05*sin(t*3),-1.79],unit,0,.32+.09*sin(t*2))
 }
 if(mode=='return')pet(cam[0],1.53,cam[2]+2.51-.2*sin(age*2));
}
function stairs(){
 for(let i=-8;i<=32;i++){
  let z=i*.83,y=i*.165,x=bend(z);
  draw('FxStep',[x,y,z])
 }
 draw('FxGate',[bend(26.56),5.28,26.56]);
 let z=road-(mode=='lost'?2.25:gap);
 pet(mix(side,bend(z),mode=='lost'?0:clamp(gap/3,0,1)),1.58+z*.199+.1*sin(t*5),z,-1)
}
let prev;
function frame(ms){
 let dt=prev?min(.1,(ms-prev)/1000):0;prev=ms;t+=dt;update(dt);
 let ratio=min(2,devicePixelRatio,1550/max(innerHeight,innerWidth)),w=Math.round(innerWidth*ratio),h=Math.round(innerHeight*ratio);
 if(canvas.width!=w||canvas.height!=h){canvas.width=w;canvas.height=h;gl.viewport(0,0,w,h)}
 let age=t-stageTime,run=mode=='stairs'||mode=='lost',k=focus*focus*(3-2*focus);
 fov=min(1.24,(mode=="cage"?1.82:2.2)*w/h);angle=up=0;
 if(run){cam=[side,1.56+road*.199,road];angle=rear||mode=='lost'?PI:0;up=angle?-.19:-.13}
 else if(['main','info','help','level','win'].includes(mode)){cam=[.32*sin(t*.18),2.3,-6.8];up=.19;fov=1.35}
 else if(mode=='return'){cam=player.map((v,i)=>mix(v,[0,1.61,-3.25][i],min(age/1.5,1)))}
 else{
 let dst=[[.35,2.52,1.42],[-.18,2.85,-1.12],[2.95,1.66,1.55]][phase];
 cam=player.map((v,i)=>mix(v,dst[i],k));angle=Math.atan2(sin(yaw),cos(yaw))*(1-k);up=mix(pitch,phase==1?-.56:0,k);
 fov=mix(fov,min([2.3,1.43,2.75][phase],[2.38,1.54,3.8][phase]*w/h),k);
 if(mode=='door'){cam=[2.92,1.6,1.85+age*1.29];angle=up=0}
 }
 gl.disable(gl.DEPTH_TEST);gl.useProgram(sky);gl.bindBuffer(gl.ARRAY_BUFFER,quad);gl.vertexAttribPointer(0,2,gl.FLOAT,false,0,0);gl.enableVertexAttribArray(0);gl.disableVertexAttribArray(1);gl.disableVertexAttribArray(2);gl.uniform1f(gl.getUniformLocation(sky,'time'),t);gl.drawArrays(gl.TRIANGLES,0,3);
 gl.clear(gl.DEPTH_BUFFER_BIT);gl.enable(gl.DEPTH_TEST);gl.useProgram(pr);gl.enableVertexAttribArray(1);gl.enableVertexAttribArray(2);bound='';
 gl.uniform1f(U.seconds,t);gl.uniform3fv(U.eye,cam);gl.uniform3f(U.cam,angle,up,fov*h/w);gl.uniform1f(U.scaleY,fov);gl.uniform3fv(U.tint,[[1.17,1,.93],[.92,1.08,1.21],[1.12,.88,1.19]][phase]);
 if(run)stairs();else room(age);
 requestAnimationFrame(frame)
}
render();requestAnimationFrame(frame);
