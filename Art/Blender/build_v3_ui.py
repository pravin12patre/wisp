"""Original molded enamel control surfaces and sleeping V3 character art."""
import bpy,os,math
from math import sin,cos,pi
from mathutils import Vector
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'));OUT=os.path.join(ROOT,'Assets/Resources/Art')
src=open(os.path.join(ROOT,'Art/Blender/build_ui.py')).read();ns={'__file__':__file__};exec(src[:src.index('\nclear()\nivory=')],ns)
clear,mat,solid,setup,aim=[ns[k] for k in ('clear','mat','solid','setup','aim')]
def shape(w,h,r):
 p=[]
 for cx,cy,start in [(w/2-r,h/2-r,0),(-w/2+r,h/2-r,pi/2),(-w/2+r,-h/2+r,pi),(w/2-r,-h/2+r,3*pi/2)]:
  for j in range(15):
   a=start+j*pi/28;p.append((cx+r*cos(a),cy+r*sin(a)))
 return p
def skin(name,w,h,r,base,face,px,py):
 clear()
 m=mat('Molded edge',base,.42);f=mat('Soft enamel',face,.48)
 solid('Lower molded rim',shape(w,h,r),m,.20,.075)
 o=solid('Raised enamel face',shape(w*.95,h*.88,min(r*.91,h*.42)),f,.12,.055);o.location.z=.105
 setup(px,py,max(w,h)*1.07,name+'.png');bpy.context.scene.cycles.samples=48;bpy.ops.render.render(write_still=True)
skin('AtelierPlay',2.7,.89,.43,(.62,.24,.016),(1,.59,.09),640,220)
skin('AtelierBlue',2.7,.89,.43,(.035,.095,.22),(.075,.32,.52),640,220)
skin('AtelierCream',2.7,.89,.43,(.48,.35,.22),(.95,.79,.55),640,220)
skin('AtelierNav',1,1,.5,(.022,.075,.16),(.045,.20,.31),280,280)
skin('AtelierChip',2.5,.86,.40,(.022,.075,.16),(.045,.20,.31),500,180)
skin('AtelierCard',2.1,2.65,.33,(.53,.38,.25),(.94,.83,.67),420,540)
skin('AtelierTile',1.1,1.58,.20,(.018,.065,.15),(.075,.24,.36),280,400)
skin('AtelierSelected',1.1,1.58,.20,(.67,.33,.06),(.96,.73,.29),280,400)
# Render sleeping character from the exact new editable sculpt.
bpy.ops.wm.open_mainfile(filepath=os.path.join(ROOT,'Art/Blender/WispAtelier.blend'))
bird=bpy.data.objects['Bird'];bird.location=(0,0,0);bird.scale=(1,1,1);bird.rotation_euler=(0,0,math.radians(-12));keep={bird,*bird.children_recursive}
for o in bpy.context.scene.objects:
 if o.type in ('MESH','CURVE','FONT') and o not in keep:o.hide_render=True
for o in keep:
 if o.name.startswith(('Iris','Pupil','Catchlight','SmallCatchlight')):o.hide_render=True
lid=mat('Gentle closed eye',(.07,.05,.045),.54)
for side in [-1,1]:
 cu=bpy.data.curves.new('Relaxed eyelid','CURVE');cu.dimensions='3D';cu.bevel_depth=.023;cu.bevel_resolution=6;cu.use_fill_caps=True
 sp=cu.splines.new('BEZIER');sp.bezier_points.add(4)
 for j,p in enumerate(sp.bezier_points):
  t=j/4;p.co=(side*.30+(t-.5)*.29,-.693+.075*abs(side*.30+(t-.5)*.29),.24-.055*sin(pi*t));p.handle_left_type=p.handle_right_type='AUTO'
 ob=bpy.data.objects.new('Sleeping eye',cu);bpy.context.collection.objects.link(ob);ob.parent=bird;cu.materials.append(lid)
s=bpy.context.scene;cam=s.camera;cam.location=(0,-7,.8);aim(cam,(0,0,.055));cam.data.ortho_scale=2.18
s.render.resolution_x=480;s.render.resolution_y=480;s.render.resolution_percentage=100;s.render.film_transparent=True;s.render.image_settings.file_format='PNG';s.render.image_settings.color_mode='RGBA';s.cycles.samples=64
for name,color in [('Wisp',(.055,.38,.73)),('Mint',(.12,.60,.39)),('Pip',(.83,.28,.43))]:
 t=next(n for n in bpy.data.materials['Body paint'].node_tree.nodes if n.type=='TEX_IMAGE');t.image=bpy.data.images.load(os.path.join(OUT,name+'V3Body.png'),check_existing=True)
 for key,mult in [('Porcelain blue',1),('Satin blue',.65),('Sky blue',1.18)]:
  m=bpy.data.materials[key];m.node_tree.nodes.get('Principled BSDF').inputs['Base Color'].default_value=(*(min(1,c*mult) for c in color),1)
 s.render.filepath=os.path.join(OUT,'AtelierSleep'+name+'.png');bpy.ops.render.render(write_still=True)
print('ATELIER_UI_COMPLETE')
