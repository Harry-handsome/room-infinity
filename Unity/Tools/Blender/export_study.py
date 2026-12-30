"""Run in Blender background with ROOM_INFINITY_Study.blend open. No file changes to source."""
import bpy,struct,collections
from pathlib import Path
from mathutils import Vector
scene=bpy.context.scene
scene.frame_set(1)
dg=bpy.context.evaluated_depsgraph_get()
groups=collections.defaultdict(lambda:[bytearray(),bytearray()])
pivots={'Door':(2.07,3.84,0),'Lamp':(.85,1.43,1.21),'Pad':(-.9,.78,1.21)}
for key in ['Key','Cup','Book']:
 pivots[key]=bpy.data.objects[key].matrix_world.translation
for obj in scene.objects:
 if obj.type not in {'MESH','FONT','CURVE'} or obj.hide_render:continue
 n=obj.name.split('.')[0]
 if n in ['Hour hand','Minute hand','Photo hand','Photo hand 2','Photo inscription','Slot label','Moon disk','Moon cutout','Star dial','Journal moon','Journal star']:continue
 if n=='Memory brass slot' and obj.name!=n:continue
 role='Shell'
 if obj.parent and obj.parent.name in ['Book','Cup','Key']:role=obj.parent.name
 elif obj.parent and obj.parent.name=='Door hinge':role='Door'
 elif n in ['Lamp foot','Lamp stand','Cone']:role='Lamp'
 elif n=='Memory brass slot':role='Pad'
 elif n.startswith('Clock') or n=='Roman index':role='Clock'
 elif n.startswith(('Memory frame','Photo','Picture')):role='Photo'
 elif 'radio' in n.lower():role='Radio'
 base=Vector(pivots.get(role,(0,0,0)))
 ev=obj.evaluated_get(dg)
 mesh=ev.to_mesh()
 if not mesh:continue
 mesh.calc_loop_triangles()
 mat=obj.active_material
 color=mat.diffuse_color[:3] if mat else (.35,.18,.07)
 glow=255 if n in ['Threshold light plane','Candle flame','Cone','Dust fragment'] else 0
 vert,idx=groups[role]
 offset=len(vert)//28
 norm=ev.matrix_world.to_3x3().inverted_safe().transposed()
 for v in mesh.vertices:
  p=ev.matrix_world@v.co-base
  a=(norm@v.normal).normalized()
  vert.extend(struct.pack('<6f4B',p.x,p.z,p.y,a.x,a.z,a.y,*[round(min(1,x)**.4545*255) for x in color],glow))
 for tri in mesh.loop_triangles:
  i,j,k=tri.vertices
  idx.extend(struct.pack('<3I',offset+i,offset+k,offset+j))
 ev.to_mesh_clear()
with (Path(__file__).parent/'BaseStudy.bin').open('wb') as f:
 for key,(v,i) in groups.items():
  print(key,len(v)//28,len(i)//12)
  f.write(struct.pack('<B',len(key))+key.encode()+struct.pack('<II',len(v)//28,len(i)//4)+v+i)


import runpy
runpy.run_path(str(Path(__file__).with_name('detail.py')))
