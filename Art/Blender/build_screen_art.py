"""Author shared UI skins, sleeping character cutouts, and sunset result backdrop."""
import bpy, os, math
from mathutils import Vector
from math import sin,cos,pi
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'));OUT=os.path.join(ROOT,'Assets/Resources/Art')
# Reuse the existing authored UI lighting and bevel helpers without executing its render jobs.
src=open(os.path.join(ROOT,'Art/Blender/build_ui.py')).read()
# Functions are loaded as a module namespace so their global dependencies remain available.
ns={'__file__':os.path.join(ROOT,'Art/Blender/build_ui.py')};exec(src[:src.index('\nclear()\nivory=')],ns)
clear,mat,solid,setup,aim=[ns[k] for k in ('clear','mat','solid','setup','aim')]
def rounded_rect(w,h,r):
 pts=[]
 for cx,cy,start in [(w/2-r,h/2-r,0),(-w/2+r,h/2-r,pi/2),(-w/2+r,-h/2+r,pi),(w/2-r,-h/2+r,3*pi/2)]:
  for j in range(13):
   a=start+j*pi/24;pts.append((cx+r*cos(a),cy+r*sin(a)))
 return pts
def skin(file,w,h,r,c,px,py,depth=.17,b=.08):
 clear();m=mat(file,c,.34);solid(file,rounded_rect(w,h,r),m,depth,b)
 setup(px,py,max(w,h)*1.08,file+'.png');bpy.context.scene.cycles.samples=32;bpy.ops.render.render(write_still=True)
skin('BluePill',2.68,.92,.46,(.045,.24,.88),640,240,.24,.09)
skin('CreamPill',2.68,.92,.46,(.74,.70,.93),640,240,.24,.09)
skin('PausePanel',2.1,2.65,.34,(.73,.67,.91),420,540,.18,.10)
skin('CollectionTile',1.1,1.58,.22,(.11,.14,.42),280,400,.16,.055)
skin('SelectedTile',1.1,1.58,.22,(.94,.66,.22),280,400,.16,.055)
skin('HudChip',2.5,.86,.43,(.095,.16,.46),500,180,.15,.07)
# Golden star icon rendered from actual 3D asset.
clear()
bpy.ops.import_scene.fbx(filepath=os.path.join(OUT,'CourseStar.fbx'))
for o in bpy.context.scene.objects:
 if o.type=='MESH':
  o.rotation_euler=(0,0,0)
  # Reset the original export rotation for the face-on +Z UI camera.
setup(220,220,1.18,'GoldStarIcon.png');bpy.context.scene.cycles.samples=48;bpy.ops.render.render(write_still=True)
# Render asleep Wisp without the garden, using the exact existing body mesh and texture.
bpy.ops.wm.open_mainfile(filepath=os.path.join(ROOT,'Art/Blender/WispHome.blend'))
bird=bpy.data.objects['Bird'];bird.location=(0,0,0);bird.rotation_euler=(0,0,math.radians(20));bird.scale=(1,1,1)
keep=set([bird]+list(bird.children_recursive))
for o in bpy.context.scene.objects:
 if o.type in ('MESH','CURVE','FONT') and o not in keep:o.hide_render=True
for o in keep:
 if any(o.name.startswith(n) for n in ('EyeWhite','Iris','Pupil','Catchlight','SmallCatchlight')):o.hide_render=True
lidmat=mat('Sleep eyelids',(.06,.025,.08),.5)
for side in [-1,1]:
 cu=bpy.data.curves.new('Relaxed eyelid','CURVE');cu.dimensions='3D';cu.bevel_depth=.022;cu.bevel_resolution=4;cu.use_fill_caps=True
 sp=cu.splines.new('BEZIER');sp.bezier_points.add(4)
 for j,p in enumerate(sp.bezier_points):
  t=j/4; x=side*.287+(t-.5)*.28; p.co=(x,-.585+.065*abs(x),.30-.055*sin(pi*t));p.handle_left_type=p.handle_right_type='AUTO'
 o=bpy.data.objects.new('Sleep lid',cu);bpy.context.collection.objects.link(o);o.parent=bird;cu.materials.append(lidmat)
s=bpy.context.scene;cam=s.camera;cam.location=(0,-7,1.2);aim(cam,(0,0,.02));cam.data.ortho_scale=2.13
s.render.resolution_x=420;s.render.resolution_y=420;s.render.resolution_percentage=100;s.render.film_transparent=True
s.render.image_settings.file_format='PNG';s.render.image_settings.color_mode='RGBA';s.cycles.samples=64;s.cycles.use_denoising=False
for name,main,wing in [('Wisp',(.035,.29,.88),(.019,.13,.53)),('Mint',(.18,.63,.31),(.08,.34,.14)),('Pip',(.91,.24,.45),(.55,.085,.24))]:
 im=bpy.data.images.load(os.path.join(OUT,name+'Body.png'),check_existing=True)
 m=bpy.data.materials['BodyPaint'];next(n for n in m.node_tree.nodes if n.type=='TEX_IMAGE').image=im
 for key,c in [('FeatherBlue',main),('WingBlue',wing)]:
  bpy.data.materials[key].node_tree.nodes.get('Principled BSDF').inputs['Base Color'].default_value=(*c,1)
 s.render.filepath=os.path.join(OUT,'Sleep'+name+'.png');bpy.ops.render.render(write_still=True)
# Sunset world background (no baked UI or bird, so actual game values can change).
bpy.ops.wm.open_mainfile(filepath=os.path.join(ROOT,'Art/Blender/WispHome.blend'))
s=bpy.context.scene;bird=bpy.data.objects['Bird']
for o in bird.children_recursive:o.hide_render=True
ramp=next(n for n in bpy.data.materials['Sky gradient'].node_tree.nodes if n.type=='VALTORGB').color_ramp
for idx,c in enumerate([(.76,.27,.20,1),(.38,.17,.49,1),(.055,.039,.25,1)]):ramp.elements[idx].color=c
for o in bpy.data.objects:
 if o.type=='LIGHT':o.data.color=(1,.67,.46) if 'Warm' in o.name else (.62,.48,1);o.data.energy*=.70
s.render.resolution_x=720;s.render.resolution_y=1440;s.render.resolution_percentage=100;s.cycles.samples=64;s.cycles.use_denoising=False
s.render.filepath=os.path.join(OUT,'SunsetGarden.jpg');bpy.ops.render.render(write_still=True)
print('SCREEN_ART_COMPLETE')
