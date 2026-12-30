from pathlib import Path
import base64
src=Path(__file__).resolve().parent
r=src.parents[1] if src.name=='Mobile' else src.parent/'outputs/ROOM_INFINITY'
res=r/'Assets/RoomInfinity/Resources'
html='\n'.join((src/p).read_text(encoding='utf-8-sig') for p in ['portal.html','game.js','frame.js'])+'\n</script></html>'
for k,p in [('DIARY_DATA',res/'Diary.png'),('MUSIC_DATA',res/'Theme.wav'),('MESH_DATA',r/'Tools/Blender/Study.bin')]:
 html=html.replace(k,base64.b64encode(p.read_bytes()).decode())
(r.parent/'ROOM_INFINITY_Mobile.html').write_text(html,encoding='utf-8')
