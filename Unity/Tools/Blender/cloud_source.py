"""Run via Blender -b --factory-startup -P cloud_source.py. Create a separate editable preview."""
import bpy,struct,math
from pathlib import Path
from mathutils import Vector
root=Path(__file__).resolve().parent
with (root/'Study.bin').open('rb') as f:
 while key:=f.read(1):
  name=f.read(key[0]).decode()
  n,k=struct.unpack('<II',f.read(8))
  if name=='FxCloud':
   vertices=list(struct.iter_unpack('<6f4B',f.read(n*28)))
   faces=list(struct.iter_unpack('<III',f.read(k*4)))
   break
  f.seek(n*28+k*4,1)
 else:raise RuntimeError('Run detail.py first')
scene=bpy.data.scenes.new('Ember • Nightmare')
bpy.context.window.scene=scene
scene.world=bpy.data.worlds.new('Night')
scene.world.color=(.021,.016,.052)
scene.view_settings.view_transform='Standard'
mesh=bpy.data.meshes.new('Cloud and swept flames')
mesh.from_pydata([(p[0],p[2],p[1]) for p in vertices],[],faces)
mesh.update()
cloud=bpy.data.objects.new('Ember',mesh)
scene.collection.objects.link(cloud)
color=mesh.color_attributes.new(name='Ember tones',type='FLOAT_COLOR',domain='POINT')

for i,p in enumerate(vertices):
 color.data[i].color_srgb=(*[v/255 for v in p[6:9]],1)

mat=bpy.data.materials.new('Ember • hand tinted')
mat.use_nodes=True
tree=mat.node_tree
tex=tree.nodes.new('ShaderNodeVertexColor');tex.layer_name='Ember tones';tex.location=(-400,300)
glow=tree.nodes.new('ShaderNodeEmission');glow.location=(-120,300)
tree.links.new(tex.outputs['Color'],glow.inputs['Color'])
tree.links.new(glow.outputs[0],tree.nodes.get('Material Output').inputs['Surface'])
mesh.materials.append(mat)
weights=mesh.attributes.new(name='Flame sway',type='FLOAT',domain='POINT')
weights.data.foreach_set('value',[v[9]/255 if v[9]<215 else 0 for v in vertices])
cam=bpy.data.objects.new('Portrait',bpy.data.cameras.new('Portrait'))
scene.collection.objects.link(cam);scene.camera=cam
cam.location=(0,-4.6,.23);cam.rotation_euler=(math.pi/2,0,0);cam.data.lens=58
scene.render.resolution_x=scene.render.resolution_y=900
for area in bpy.context.screen.areas:
 if area.type=='VIEW_3D':
  space=area.spaces.active;space.shading.type='SOLID';space.shading.color_type='VERTEX'
  space.shading.light='FLAT';space.overlay.show_overlays=False
  space.region_3d.view_perspective='CAMERA'
bpy.context.view_layer.objects.active=cloud
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Ember.blend'),compress=True)
print('Saved cloud',len(mesh.vertices),len(mesh.polygons))
