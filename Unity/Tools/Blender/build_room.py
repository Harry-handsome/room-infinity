import bpy, math
from pathlib import Path
out = Path(__file__).resolve().parent / "Export"
out.mkdir(exist_ok=True)
scene = bpy.data.scenes.new("RoomInfinity")
previous = bpy.context.window.scene
bpy.context.window.scene = scene
oak, gold, wall, ink, cream = '985535','efba57','496877','332638','fff0c9'
def part(name, loc, dims, color=oak, round=False, pivot=None):
    if round:
        bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=.5, depth=1, location=loc)
    else:
        bpy.ops.mesh.primitive_cube_add(size=1, location=loc)
    o = bpy.context.object
    o.name = name
    o.dimensions = dims
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = [pow(x/255,2.2) for x in bytes.fromhex(color)]+[1]
    o.data.materials.append(mat)
    if pivot:
        scene.cursor.location = pivot
        bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
    bevel = o.modifiers.new('Soft edge','BEVEL')
    bevel.width = .012
    bevel.segments = 2
    return o
try:
    part('Floor',(0,0,-.08),(6,5,.16))
    part('BackWall',(0,2.5,1.5),(6,.1,3),wall)
    for s in (-1,1):
        part('SideWall',(3*s,0,1.5),(.1,5,3),wall)
        for y in (-.7,.3):
            part('Leg',(-.65+s*1.75,y,.45),(.13,.13,.9),ink)
    part('Desk',(-.65,-.2,.9),(4,1.25,.2))
    part('DoorFrame',(1.85,2.32,1.24),(1.62,.15,2.48),gold)
    part('DoorLeaf',(1.85,2.19,1.17),(1.44,.1,2.34),ink,pivot=(1.13,2.19,0))
    part('ClockFace',(-1.78,2.25,1.94),(1.58,1.58,.1),cream,True).rotation_euler.x=math.pi/2
    for i in range(12):
        a=i*math.pi/6
        part('Tick',(-1.78+.65*math.sin(a),2.17,1.94+.65*math.cos(a)),(.04,.04,.14),ink).rotation_euler.y=a
    part('ClockHand',(-1.78,2.1,2.2),(.08,.04,.6),ink,pivot=(-1.78,2.1,1.94))
    part('PhotoFrame',(0,2.32,2),(1,.12,1.2),gold)
    part('Book',(-2.15,0,1.08),(.5,.4,.16),'b52332')
    part('Key',(-1.4,0,1.06),(.5,.09,.12),gold)
    part('Cup',(-.65,0,1.18),(.32,.32,.36),cream,True)
    part('Lamp',(.1,0,1.27),(.08,.08,.54),ink,True)
    part('Shade',(.1,0,1.53),(.45,.45,.25),gold,True)
    part('Photo',(.85,0,1.26),(.42,.1,.52),ink)
    part('Radio',(2,-.4,.46),(1,.55,.8))
    bpy.ops.export_scene.fbx(filepath=str(out/'Room.fbx'),use_active_collection=False,object_types={'MESH'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,bake_anim=False)
finally:
    bpy.context.window.scene=previous
