const clamp=(x,a,b)=>max(a,min(b,x)),mix=(a,b,t)=>a+(b-a)*t,bend=z=>1.32*sin(z*.32),symbols=['月','星','日','山','水','葉'],items=['書','鑰匙','杯','燈','相框'],levels=['簡易','中等','困難'];
let mode='main',name='',diff=0,phase=0,clock=0,minute=5,target=7,mt=11,fixed=false,freeze=0,tries=0,started=0,seconds=0,order=[0,1,2],goal=[1,0,2],select=-1,code=[0,1],dial=[0,0],pages=0,open=false,focus=0,zoom=false,book=false,help=false,msg='',until=0,player=[0,1.61,-3.53],yaw=0,pitch=0,t=0,move=[0,0],stickId=-1,turnId=-1,last,action=-1,dist=0,dir='',stageTime=0,road=0,gap=6.5,side=0,rear=false;
let running=false,cam=[0,2,-6],angle=0,up=0,fov=1,keys={};
const pts=[[[-2.6,1.52,.55],[1.63,2.13,3.17]],[[-1,1.93,.18],[2.95,1.63,1.23]],[[-2.26,1.65,2.56],[2.85,1.58,-.55]]];
const targets=[[.35,2.52,3.38],[-.18,1.39,1.03],[2.95,1.66,3.55]];
const choices=['拾取鑰匙','拾起殘頁','拾起殘頁','查看掛鐘','檢查書桌','檢查門鎖','開門'];
const rand=n=>Math.floor(Math.random()*n);
function shuffle(n){let a=Array.from({length:n},(_,i)=>i);for(let i=n-1;i;i--){let j=rand(i+1);[a[i],a[j]]=[a[j],a[i]]}return a}
function setMode(m){mode=m;move=[0,0];stickId=turnId=-1;stageTime=t;book=help=rear=false;msg='';render()}
function reset(){phase=tries=pages=focus=0;zoom=open=fixed=false;freeze=0;target=rand(12);mt=(target+1+rand(11))%12;clock=(target+4)%12;minute=(mt+5)%12;
 goal=shuffle(diff+3);order=shuffle(diff+3);if(String(goal)==String(order))order.push(order.shift());code=shuffle(diff+4).slice(0,2);dial=[code[0],code[0]];select=-1;player=[0,1.61,-3.53];yaw=pitch=0;started=performance.now();setMode('cage')}
function respawn(){player=[0,1.61,-3.25];yaw=pitch=0;setMode('room')}
function tell(s){msg=s;until=t+2.1}
function locate(){
 let distance=p=>hypot(p[0]-player[0],p[2]-player[2]),pair=pts[phase],j=pages==1?1:pages==2?0:distance(pair[0])<distance(pair[1])?0:1;
 action=mode=='cage'?0:open?6:pages!=3?j+1:phase+3;
 let obj=action==0?[-.55,1.36,-1.79]:action<3?pair[j]:targets[open?2:phase];
 dist=distance(obj);let a=Math.atan2(obj[0]-player[0],obj[2]-player[2])-yaw;
 dir=abs(sin(a))>abs(cos(a))?(sin(a)>0?'右方':'左方'):(cos(a)>0?'前方':'後方')
}
function near(){return dist<=(action===0?1.28:action===3?1.8:1.52)}
function interact(){locate();if(!near()||focus||book||zoom)return;
 if(!action){respawn();tell('牢籠已開，尋找兩張殘頁。');return}
 if(action<3){pages|=1<<(action-1);if(pages==3)book=true;else tell('還少一張殘頁。');render();return}
 if(open){setMode('door');return}zoom=true;render()
}
function pass(){open=true;zoom=false;tell('門上的雙環轉綠了。');render()}
function stop(){if(freeze>0||focus<1||!zoom||phase||open)return;freeze=.48;
 let n=Math.round(fixed?minute:clock)%12;if(fixed)minute=n;else clock=n;
 if(n!=(fixed?mt:target)){tries++;tell('停早或停晚了，再試一次。');return}
 if(!fixed){fixed=true;tell('時針已固定');render()}else{tries++;pass()}}
function choose(i){if(phase==1){if(select<0)select=i;else{[order[select],order[i]]=[order[i],order[select]];select=-1}}
 if(phase==2)dial[i]=(dial[i]+1)%(4+diff);render()}
function submit(){tries++;if(phase==1?String(order)==String(goal):String(dial)==String(code))pass();else tell('還有地方與記憶不符。')}
const btn=(label,id,style='')=>'<button class="'+style+'" data-id="'+id+'">'+label+'</button>',title='<h1>無限夢境</h1><small>R O O M　∞</small>',panel=s=>'<div class="panel">'+s+'</div>';
function stamp(sec){return String(Math.floor(sec/60)).padStart(2,'0')+':'+String(sec%60).padStart(2,'0')}
function note(){
 let intro=['先停黑色短針，\n再停藍色長針。','點兩件物品交換，\n排好後確認。','左邊時間，\n右邊位置。'][phase];
 let hints=['書架與牆邊相框','收音機與綠櫃','書架與地毯右邊'][phase];
 let line=pages!=3?hints:diff===0?intro:diff===1?['相片裡，兩道影子\n都不再移動。','桌面的舊印記\n比現在更可靠。','時間走在位置之前。'][phase]:['短影先落，長影隨後。','門在右邊。','初遇在左，重逢在右。'][phase];
 let text=pages!=3?(pages?'只剩半張，\n還缺另一半。':'兩張殘頁\n散落在書房。'):phase===0?(diff==2?'短影 '+(target||12)+' 格\n長影 '+(mt||12)+' 格':(target||12)+' 時 '+mt*5+' 分'):phase===1?(diff==2?'從右向左':'從左向右')+'\n'+(diff==2?[...goal].reverse():goal).map(i=>items[i]).join('・'):'時間　'+symbols[code[0]]+'\n位置　'+symbols[code[1]];
 return '<div class="shade"></div><div id="book"><div><b>第 '+(phase+1)+' 夜</b>'+line+'</div><div><b>殘頁</b>'+text+'</div></div><div class="bottom">'+btn('合上筆記','book')+'</div>'
}
function render(){
 move=[0,0];stickId=turnId=-1;
 let body='',home=btn('回首頁','home'),pad='<div id="pad"><div id="cap"></div></div>';
 if(mode=='main')body='<div class="deck">'+title+btn('開始夢境','start','primary')+btn('探索手冊','help')+'</div>';
 else if(mode=='help')body=panel('<strong>逃離夢境</strong><p>左下搖桿移動，右側滑動轉頭。先在牢籠裡找到金鑰匙。靠近目標，點右下方的提示。</p><p>每層拾取兩張殘頁，翻閱記憶筆記。校準時鐘、交換桌上物品、轉動門鎖。雙環變綠就能開門。</p><p>最後沿金邊階梯向前跑。夢魘抓到你就要從頭再來。</p>'+home);
 else if(mode=='info')body=panel('<strong>你還記得自己的名字嗎？</strong><input id="name" maxlength="20" placeholder="輸入暱稱" autocomplete="off"><p>手機版只在本次遊戲顯示成績。</p>'+btn('確認','confirm','primary')+home);
 else if(mode=='level')body=panel('<strong>選擇夢境深度</strong>'+levels.map((x,i)=>btn(x+'　'+(i+3)+' 件物品　'+['逐步指引','搜尋線索','解讀殘句'][i],'d'+i)).join('')+home);
 else if(mode=='win')body=panel('<strong>夢境修復完成</strong><p id="who"></p>'+levels[diff]+'　'+tries+' 次　'+stamp(seconds)+btn('再選難度','level')+home);
 else if(mode=='lost')body='<header>夢魘抓住了你</header><div class="bottom row">'+btn('從牢籠重來','retry','primary')+home+'</div>';
 else if(mode=='stairs')body='<header>最後的階梯<div id="tip"></div></header>'+pad+'<div id="act">'+btn('回頭看','rear')+'</div><div class="bottom">沿金色階梯向前跑，別讓夢魘追上。</div>';
 else if(mode=='door')body='<header>門後還有一段路…</header>';
 else if(mode=='return')body='<header>夢魘把你叼回了書房…</header>';
 else if(mode=='quit')body=panel('確定放棄這次夢境？'+btn('繼續探索','back')+home);
 else{
  body='<header><div id="stats"></div><div class="row">'+btn('提示','hint')+btn('筆記','book')+(zoom?btn('退後','leave'):'')+btn('放棄','quit')+'</div><div id="tip"></div></header>';
  if(!zoom)body+=pad+'<div id="act"><button class="primary" data-id="use" id="use"></button><div id="distance"></div></div>';
  let actions=phase===0?'<strong>照片　'+(target||12)+' 時 '+mt*5+' 分</strong><div class="row">'+btn(fixed?'停下分針':'停下時針','stop','primary')+'</div>':'<div class="row">'+(phase==1?order:dial).map((v,i)=>btn((phase==1?items:symbols)[v],'o'+i,i==select?'sel':'')).join('')+'</div><div class="row">'+btn('確認校準','submit','primary')+'</div>';
  body+='<div class="bottom">'+(zoom?actions:'「不尋常的事，或許是逃離這裡的鑰駛」')+'</div>';
  if(book)body+=note()
 }
 ui.innerHTML=body;if($('who'))$('who').textContent=name;if($('name'))$('name').value=name
}
ui.addEventListener('click',e=>{
 let id=e.target.dataset.id;if(!id)return;
 if(id=='home'){zoom=false;focus=0;phase=0;open=false;setMode('main')}
 else if(id=='start'){$('music').volume=.28;$('music').play().catch(()=>{});setMode('info')}
 else if(id=='help'||id=='level')setMode(id);
 else if(id=='confirm'){name=$('name').value.trim();if(!name){$('name').placeholder='請先輸入暱稱';return}setMode('level')}
 else if(/^d\d$/.test(id)){diff=+id[1];reset()}
 else if(id=='retry')reset();
 else if(id=='rear')rear=!rear;
 else if(id=='quit'){running=mode;setMode('quit')}
 else if(id=='back')setMode(running);
 else if(id=='book'){book=!book;render()}
 else if(id=='hint')help=!help;
 else if(id=='leave'){zoom=false;render()}
 else if(id=='use')interact();
 else if(!book&&focus>=1&&zoom){if(id=='stop')stop();if(id=='submit')submit();if(/^o\d/.test(id))choose(+id[1])}
});
function drag(e){
 if(e.pointerId==stickId&&$('pad')){
  let b=$('pad').getBoundingClientRect(),x=(e.clientX-b.left-b.width/2)/(b.width*.35),y=(b.top+b.height/2-e.clientY)/(b.height*.35),l=max(1,hypot(x,y));move=[x/l,y/l];$('cap').style.transform='translate('+move[0]*105+'%,'+(-move[1]*105)+'%)'
 }else if(e.pointerId==turnId){
  yaw+=(e.clientX-last[0])*3/innerWidth;pitch=clamp(pitch-(e.clientY-last[1])*2/innerHeight,-.86,.86);last=[e.clientX,e.clientY]
 }
}
window.onpointerdown=e=>{
 if(e.target.closest('#pad')){stickId=e.pointerId;drag(e)}
 else if(e.target==canvas&&!book){if(zoom&&phase==0){stop();return}
 if(zoom&&focus==1&&phase==2){choose(e.clientX<innerWidth*.5?0:1);return}
 if(zoom&&focus==1&&phase==1){choose(clamp(Math.floor(e.clientX/innerWidth*order.length),0,order.length-1));return}
 turnId=e.pointerId;last=[e.clientX,e.clientY]}
};
window.onpointermove=drag;window.onpointerup=window.onpointercancel=e=>{if(e.pointerId==stickId){move=[0,0];stickId=-1;if($('cap'))$('cap').style.transform=''}if(e.pointerId==turnId)turnId=-1};
window.onkeydown=e=>keys[e.key.toLowerCase()]=1;window.onkeyup=e=>keys[e.key.toLowerCase()]=0;window.onblur=()=>{keys={};move=[0,0];stickId=turnId=-1};

