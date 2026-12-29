"""Render a portrait course composition using shipped FBX meshes. Not a Unity capture."""
import bpy,os,math
from mathutils import Vector,Matrix
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'));A=os.path.join(ROOT,'Assets/Resources/Art')
bpy.ops.wm.open_mainfile(filepath=os.path.join(ROOT,'Art/Blender/WispAtelier.blend'))
bird=bpy.data.objects['Bird'];keep={bird,*bird.children_recursive}
for o in list(bpy.context.scene.objects):
 if o not in keep and o.type not in ('CAMERA','LIGHT'):o.hide_render=True
for o in list(bpy.context.scene.objects):
 if o.type=='LIGHT':bpy.data.objects.remove(o,do_unlink=True)
bird.location=(-1.7,0,.35);bird.rotation_euler=(0,0,math.radians(-15));bird.scale=(.60,.60,.60)
def prop(asset,x,z,depth,w,h,d,flip=False):
 before=set(bpy.context.scene.objects);bpy.ops.import_scene.fbx(filepath=os.path.join(A,asset+'.fbx'))
 new=set(bpy.context.scene.objects)-before
 pts=[o.matrix_world@Vector(v) for o in new if o.type=='MESH' for v in o.bound_box]
 low=Vector([min(v[i] for v in pts) for i in range(3)]);high=Vector([max(v[i] for v in pts) for i in range(3)]);center=(low+high)*.5;size=high-low
 root=bpy.data.objects.new(asset,None);bpy.context.collection.objects.link(root)
 for o in new:
  if o.parent not in new:
   m=o.matrix_world.copy();o.parent=root;o.matrix_world=m
 scale=Vector((w/max(size.x,.001),d/max(size.y,.001),h/max(size.z,.001)))
 rot=Matrix.Rotation(math.pi if flip else 0,4,'Y')
 root.matrix_world=Matrix.Translation(Vector((x,depth,z)))@rot@Matrix.Diagonal((*scale,1))@Matrix.Translation(-center)
# World values use the same gate gap as runtime; framing is an illustrative sample.
for x,z,dep,w,h,d in [(-2.4,3.6,8,2.2,.85,1),(1.5,4.1,8,2.8,1.0,1),(-1.2,-2.6,8,3.2,1.0,1),(2.3,-4.3,8,2.7,1,1)]:
 prop('CourseCloud',x,z,dep,w,h,d)
prop('CourseWindmill',-2.65,-3.9,5,2.6,3.1,1.6)
prop('CourseVillage',2.2,3.75,5,2.9,3.2,1.8)
prop('MeadowV3Mobile',2.6,-5.0,5,3.2,3.5,1.8)
prop('CourseBalloon',-1.5,4.4,6,.7,1.25,.7)
prop('CourseGateV3',1.45,3.8,0,.95,5.2,1.5,True)
prop('CourseGateV3',1.45,-4.8,0,.95,5.2,1.5)
prop('CourseStar',1.45,-.50,0,.68,.68,.20)
# Gradient emission plane, separate from physical objects.
bpy.ops.mesh.primitive_plane_add(size=2,location=(0,14,0),rotation=(math.pi/2,0,0));o=bpy.context.object;o.scale=(8,8,8)
m=bpy.data.materials.new('Course sky');m.use_nodes=True;n=m.node_tree.nodes;n.clear();out=n.new('ShaderNodeOutputMaterial');e=n.new('ShaderNodeEmission');t=n.new('ShaderNodeTexCoord');sep=n.new('ShaderNodeSeparateXYZ');r=n.new('ShaderNodeValToRGB');r.color_ramp.elements[0].color=(.44,.70,.80,1);r.color_ramp.elements[1].color=(.045,.23,.56,1);m.node_tree.links.new(t.outputs['Generated'],sep.inputs[0]);m.node_tree.links.new(sep.outputs['Y'],r.inputs[0]);m.node_tree.links.new(r.outputs['Color'],e.inputs[0]);m.node_tree.links.new(e.outputs[0],out.inputs[0]);o.data.materials.append(m)
def aim(o,p):o.rotation_euler=(Vector(p)-o.location).to_track_quat('-Z','Y').to_euler()
for name,loc,power,size,color in [('Sun',(-5,-8,8),2400,7,(1,.84,.66)),('Fill',(5,-6,2),1000,6,(.61,.79,1)),('Rim',(0,2,7),1500,5,(1,.72,.45))]:
 bpy.ops.object.light_add(type='AREA',location=loc);l=bpy.context.object;l.name=name;l.data.energy=power;l.data.size=size;l.data.color=color;aim(l,(0,0,0))
s=bpy.context.scene;cam=s.camera;cam.location=(0,-20,0);aim(cam,(0,0,0));cam.data.type='ORTHO';cam.data.ortho_scale=12.0
s.render.engine='CYCLES';s.cycles.samples=32;s.cycles.use_denoising=False;s.render.film_transparent=False;s.render.resolution_x=720;s.render.resolution_y=1440;s.render.resolution_percentage=100;s.render.image_settings.file_format='JPEG';s.render.image_settings.quality=90;s.view_settings.view_transform='Standard';s.view_settings.look='None';s.render.filepath=os.path.join(ROOT,'Docs/Preview/Atelier-Gameplay-Art.jpg');bpy.ops.render.render(write_still=True)
