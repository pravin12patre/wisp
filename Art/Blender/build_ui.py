"""Original beveled WISP wordmark and control skins (Blender 4.3)."""
import bpy, os, math
from mathutils import Vector
from math import pi,cos,sin
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'));OUT=os.path.join(ROOT,'Assets/Resources/Art')
def clear():
 bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
def mat(name,c,rough=.35):
 m=bpy.data.materials.new(name);m.diffuse_color=(*c,1);m.use_nodes=True;p=m.node_tree.nodes.get('Principled BSDF');p.inputs['Base Color'].default_value=(*c,1);p.inputs['Roughness'].default_value=rough;return m
def aim(o,target):o.rotation_euler=(Vector(target)-o.location).to_track_quat('-Z','Y').to_euler()
def setup(w,h,scale,filepath):
 sc=bpy.context.scene;sc.render.engine='CYCLES';sc.cycles.samples=64;sc.cycles.use_denoising=False
 sc.render.resolution_x=w;sc.render.resolution_y=h;sc.render.resolution_percentage=100;sc.render.film_transparent=True
 sc.render.image_settings.file_format='PNG';sc.render.image_settings.color_mode='RGBA'
 sc.view_settings.view_transform='Standard';sc.view_settings.look='None';sc.view_settings.exposure=-.25
 sc.world.use_nodes=True;sc.world.node_tree.nodes.get('Background').inputs[0].default_value=(.42,.48,.65,1);sc.world.node_tree.nodes.get('Background').inputs[1].default_value=.42
 bpy.ops.object.camera_add(location=(0,0,9));cam=bpy.context.object;cam.data.type='ORTHO';cam.data.ortho_scale=scale;sc.camera=cam
 for name,loc,power,size,c in [('Key',(-3,5,6),580,4,(1,.87,.69)),('Fill',(4,0,5),260,5,(.75,.83,1)),('Edge',(0,-4,3),145,3,(1,.56,.28))]:
  bpy.ops.object.light_add(type='AREA',location=loc);o=bpy.context.object;o.name=name;o.data.energy=power;o.data.size=size;o.data.color=c;aim(o,(0,0,0))
 sc.render.filepath=os.path.join(OUT,filepath)
def solid(name,points,m,depth=.20,bevel=.08):
 n=len(points);vs=[(x,y,z) for z in [-depth/2,depth/2] for x,y in points]
 f=[tuple(reversed(range(n))),tuple(range(n,2*n))]
 for i in range(n):j=(i+1)%n;f.append((i,j,j+n,i+n))
 me=bpy.data.meshes.new(name);me.from_pydata(vs,[],f);me.update();o=bpy.data.objects.new(name,me);bpy.context.collection.objects.link(o);o.data.materials.append(m)
 b=o.modifiers.new('Rounded candy bevel','BEVEL');b.width=bevel;b.segments=5
 o.modifiers.new('Weighted normals','WEIGHTED_NORMAL');return o
clear()
ivory=mat('Cream logo',(.99,.78,.54),.32);star=mat('Warm golden star',(1,.53,.025),.32)
font=bpy.data.fonts.load(os.path.join(ROOT,'Assets/Resources/WispRounded.ttf'))
letters=[]
for i,c in enumerate('WISP'):
 if c=='W':
  cu=bpy.data.curves.new('Original rounded W','CURVE');cu.dimensions='3D';cu.bevel_depth=.112;cu.bevel_resolution=6;cu.use_fill_caps=True
  sp=cu.splines.new('BEZIER');sp.bezier_points.add(4)
  for point,co in zip(sp.bezier_points,[(-.41,.35,0),(-.25,-.36,0),(0,.12,0),(.24,-.36,0),(.43,.35,0)]):
   point.co=co;point.handle_left_type=point.handle_right_type='AUTO'
  o=bpy.data.objects.new('W',cu);bpy.context.collection.objects.link(o);o.data.materials.append(ivory);o.location=(-1.07,-.02,0);o.rotation_euler.z=math.radians(-7)
  bpy.context.view_layer.update()
  for co in [(-.41,.35,0),(.43,.35,0)]:
   bpy.ops.mesh.primitive_uv_sphere_add(segments=24,ring_count=16,radius=.112,location=o.matrix_world@Vector(co))
   cap=bpy.context.object;cap.name='Rounded W terminal';cap.data.materials.append(ivory)
   for face in cap.data.polygons:face.use_smooth=True
  continue
 cv=bpy.data.curves.new('WISP '+c,'FONT');cv.body=c;cv.font=font;cv.size=1.32;cv.align_x='CENTER';cv.align_y='CENTER';cv.extrude=.085;cv.bevel_depth=.027;cv.bevel_resolution=5
 o=bpy.data.objects.new(c,cv);bpy.context.collection.objects.link(o);o.data.materials.append(ivory)
 o.location=((-1.07,-.24,.39,1.02)[i],(-.03,.04,-.02,-.04)[i],0);o.rotation_euler.z=math.radians((-7,3,-3,7)[i]);letters.append(o)
pts=[(cos(pi/2+i*pi/5)*(.22 if i%2==0 else .105),sin(pi/2+i*pi/5)*(.22 if i%2==0 else .105)+.60) for i in range(10)]
solid('Logo star',pts,star,.14,.038)
setup(640,300,3.65,'WispLogo.png');bpy.ops.render.render(write_still=True)
clear()
gold=mat('Play honey',(1,.49,.035),.30)
# CCW capsule; deep bevel gives an actual molded edge rather than a CSS-like gradient.
pts=[]
for k in range(33):
 a=-pi/2+k*pi/32;pts.append((.88+.46*cos(a),.46*sin(a)))
for k in range(33):
 a=pi/2+k*pi/32;pts.append((-.88+.46*cos(a),.46*sin(a)))
solid('Play capsule',pts,gold,.25,.10)
setup(640,260,2.95,'PlayPill.png');bpy.ops.render.render(write_still=True)
clear()
navy=mat('Footer blue clay',(.075,.10,.21),.33)
pts=[(.48*cos(i*2*pi/64),.48*sin(i*2*pi/64)) for i in range(64)]
solid('Footer medallion',pts,navy,.18,.085)
setup(260,260,1.10,'NavMedallion.png');bpy.ops.render.render(write_still=True)
