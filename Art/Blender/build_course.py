"""Original game-ready Toy Universe course props, exported to Unity FBX."""
import bpy, math, random, os
from math import sin,cos,pi
from mathutils import Vector
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..')); OUT=os.path.join(ROOT,'Assets/Resources/Art')
random.seed(42)
def clear():
 bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
def mat(n,c,r=.62):
 m=bpy.data.materials.new(n);m.diffuse_color=(*c,1);m.use_nodes=True;p=m.node_tree.nodes.get('Principled BSDF');p.inputs['Base Color'].default_value=(*c,1);p.inputs['Roughness'].default_value=r;return m
rock=mat('RockMain',(.56,.27,.18));rockhi=mat('RockLight',(.72,.41,.25));rocklo=mat('RockDark',(.39,.19,.17))
grass=mat('GrassMain',(.37,.59,.07));grasshi=mat('GrassLight',(.62,.76,.14));grasslo=mat('GrassDark',(.22,.42,.04))
wood=mat('Wood',(.53,.27,.10));cream=mat('Stucco',(.95,.74,.43));roof=mat('Roof',(.84,.28,.14));glass=mat('Window',(.07,.24,.40));gold=mat('Gold',(1,.53,.033),.28);flower=mat('Flower',(1,.42,.22));white=mat('CloudWhite',(.95,.94,1),.83);balloon=mat('BalloonCoral',(.98,.31,.40));balloont=mat('BalloonHoney',(1,.72,.22))
def mesh(n,vs,fs,ma,sm=False):
 me=bpy.data.meshes.new(n);me.from_pydata(vs,[],fs);me.update();o=bpy.data.objects.new(n,me);bpy.context.collection.objects.link(o);me.materials.append(ma)
 for p in me.polygons:p.use_smooth=sm
 return o
def bevel(o,w=.04):
 b=o.modifiers.new('Molded edges','BEVEL');b.width=w;b.segments=2;o.modifiers.new('Weighted normals','WEIGHTED_NORMAL');return o
def ball(n,at,sc,ma,seg=14,rings=10):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=seg,ring_count=rings,location=at);o=bpy.context.object;o.name=n;o.scale=sc;o.data.materials.append(ma)
 for p in o.data.polygons:p.use_smooth=True
 return o
def cube(n,at,sc,ma,be=.035,rot=None):
 bpy.ops.mesh.primitive_cube_add(size=1,location=at);o=bpy.context.object;o.name=n;o.scale=sc
 if rot:o.rotation_euler=rot
 bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);o.data.materials.append(ma);return bevel(o,be)
def cone(n,at,r1,r2,h,ma):
 bpy.ops.mesh.primitive_cone_add(vertices=16,radius1=r1,radius2=r2,depth=h,location=at);o=bpy.context.object;o.name=n;o.data.materials.append(ma);return bevel(o,.025)
def rockform(n,rx,ry,rings,ma,variant=False):
 N=16;v=[];f=[]
 for j,(z,r) in enumerate(rings):
  for k in range(N):
   a=k*2*pi/N;w=1+.055*sin(k*2.2+j*1.3)
   v.append((rx*r*cos(a)*w,ry*r*sin(a)*w,z+.018*sin(k*2.7+j)))
 for j in range(len(rings)-1):
  for k in range(N):
   a=j*N+k;b=j*N+(k+1)%N;f.append((a,b,b+N,a+N))
 f+=[tuple(reversed(range(N))),tuple(range((len(rings)-1)*N,len(rings)*N))]
 o=mesh(n,v,f,ma)
 if variant:
  o.data.materials.append(rockhi);o.data.materials.append(rocklo)
  for p in o.data.polygons:p.material_index=0 if random.random()<.65 else random.randint(1,2)
 return bevel(o,.036)
def turf(rx,ry,z):
 ball('Turf cap',(0,0,z),(rx,ry,.13),grass,24,12)
 for i in range(12):
  a=2*pi*i/12;ball('Turf scallop',(rx*.87*cos(a),ry*.87*sin(a),z-.07),(rx*.20,ry*.20,.13),grasshi if i%3==0 else grass)
def tree(x,y,z,s):
 cone('Tree trunk',(x,y,z+.25*s),.06*s,.045*s,.5*s,wood)
 for dx,dy,dz,r in [(0,0,.57,.24),(-.13,0,.48,.20),(.14,.02,.49,.20),(.02,.02,.70,.20)]:
  ball('Leaf canopy',(x+dx*s,y+dy*s,z+dz*s),(r*s,r*.82*s,r*s),grasshi if dz>.6 else grass)
def house(x,y,z,s):
 cube('Cottage',(x,y,z+.38*s),(.67*s,.54*s,.72*s),cream,.05*s)
 a=.43*s;h=.32*s;zz=z+.72*s
 vs=[(x-a,y-.36*s,zz),(x+a,y-.36*s,zz),(x,y-.36*s,zz+h),(x-a,y+.36*s,zz),(x+a,y+.36*s,zz),(x,y+.36*s,zz+h)]
 bevel(mesh('Roof tiles',vs,[(0,2,1),(3,4,5),(0,1,4,3),(0,3,5,2),(1,2,5,4)],roof),.045*s)
 for k in range(3):
  for side in [-1,1]:
   xx=x+side*(.10+k*.105)*s
   cube('Roof tile',(xx,y-.17*s,zz+h*(1-abs(xx-x)/a)+.027*s),(.15*s,.40*s,.048*s),roof,.018*s,(0,side*.62,0))
 cube('Door',(x,y-.286*s,z+.18*s),(.21*s,.07*s,.34*s),wood,.035*s)
 for k in [-1,1]:
  cube('Window casing',(x+k*.20*s,y-.285*s,z+.52*s),(.18*s,.07*s,.20*s),cream,.025*s)
  cube('Window glass',(x+k*.20*s,y-.325*s,z+.52*s),(.12*s,.03*s,.14*s),glass,.018*s)
 cone('Chimney',(x+.22*s,y+.10*s,z+.90*s),.085*s,.085*s,.28*s,cream)
def join_meshes(name,objects=None):
 obs=objects or [o for o in bpy.context.scene.objects if o.type=='MESH']
 bpy.ops.object.select_all(action='DESELECT')
 for o in obs:o.select_set(True)
 bpy.context.view_layer.objects.active=obs[0];bpy.ops.object.convert(target='MESH')
 bpy.ops.object.join();o=bpy.context.object;o.name=name
 # Bake the coordinate frame into mesh data so all FBX assets have predictable origins.
 bpy.context.scene.cursor.location=(0,0,0);bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
 return o
def export(name):
 bpy.ops.object.select_all(action='SELECT')
 bpy.ops.export_scene.fbx(filepath=os.path.join(OUT,name+'.fbx'),use_selection=True,axis_forward='-Z',axis_up='Y',apply_unit_scale=True,object_types={'MESH','EMPTY'},bake_anim=False,add_leaf_bones=False,path_mode='STRIP')
# Gate has a full-width body all along its length; Unity normalizes mesh bounds to the unchanged hitbox.
clear()
rockform('Carved gate',.51,.58,[(-2.5,.93),(-2.0,.99),(-1.35,.96),(-.7,1),(.05,.97),(.7,.98),(1.35,.97),(2.1,.98),(2.39,.94)],rock,True)
for j,z in enumerate([-1.75,-.55,.65,1.65]):
 for i in range(3):
  a=i*2*pi/3+.32*j
  ball('Rock stratum',(.40*cos(a),.46*sin(a),z),(.11,.13,.28),rockhi if (j+i)%2 else rocklo,10,8)
turf(.54,.60,2.42)
for x,y in [(-.25,-.19),(.14,-.29),(.25,.08)]:
 ball('Moss',(x,y,2.52),(.11,.09,.055),grasshi)
join_meshes('MoldedGate');export('CourseGate')
# Two varied silhouettes, one with an authored windmill rotor.
clear()
rockform('Garden rock',1.05,.72,[(-1.65,.12),(-1.3,.42),(-.92,.66),(-.52,.86),(-.13,1),(0,.95)],rock,True);turf(1.08,.75,.08)
house(.15,.02,.18,1.12);tree(-.65,.03,.18,.85);tree(.76,.18,.18,.58)
join_meshes('VillageGarden');export('CourseVillage')
clear()
rockform('Windmill rock',.92,.68,[(-1.45,.12),(-1.12,.42),(-.72,.65),(-.35,.92),(0,1)],rock,True);turf(.94,.70,.08)
cone('Mill tower',(0,0,.72),.31,.24,1.02,cream);cone('Mill roof',(0,0,1.36),.40,.03,.44,roof)
cube('Mill door',(0,-.307,.40),(.21,.07,.37),wood,.04);tree(-.62,.08,.18,.55)
body=join_meshes('MillGarden')
# Rotor has its own origin at hub; blades are raised and beveled.
hub=(0,-.38,1.03);bladeobjs=[]
for i in range(4):
 a=pi/4+i*pi/2;dx=sin(a);dz=cos(a)
 bladeobjs.append(cube('Wooden sail',(hub[0]+dx*.37,hub[1],hub[2]+dz*.37),(.20,.075,.63),wood,.026,(0,a,0)))
 bladeobjs.append(cube('Sail inset',(hub[0]+dx*.44,hub[1]-.044,hub[2]+dz*.44),(.145,.025,.45),cream,.018,(0,a,0)))
bladeobjs.append(ball('Rotor hub',hub,(.14,.085,.14),gold))
rot=join_meshes('WindmillRotor',bladeobjs);bpy.context.scene.cursor.location=hub;bpy.ops.object.origin_set(type='ORIGIN_CURSOR');export('CourseWindmill')
# Cloud shape: overlapping soft lobes joined as one mesh for one draw call.
clear()
for x,z,r in [(-.66,0,.38),(-.27,.19,.54),(.20,.26,.56),(.67,.03,.40),(.01,-.13,.46)]:
 ball('Cloud puff',(x,0,z),(r,r*.72,r*.64),white,20,14)
join_meshes('Cloud');export('CourseCloud')
# striped balloon and basket
clear()
N=28;R=20;v=[];f=[]
for j in range(R+1):
 phi=pi*j/R;rr=sin(phi)*(.78+.22*cos(phi))
 for i in range(N):
  a=i*2*pi/N;v.append((.40*rr*cos(a),.40*rr*sin(a),.55*cos(phi)))
for j in range(R):
 for i in range(N):
  a=j*N+i;b=j*N+(i+1)%N;f.append((a,a+N,b+N,b))
o=mesh('Striped balloon',v,f,balloon,True);o.data.materials.append(balloont)
for p in o.data.polygons:p.material_index=(p.index%N)//4%2
for x in [-.10,.10]:cube('Rope',(x,0,-.57),(.024,.024,.30),wood,.008)
cube('Basket',(0,0,-.76),(.23,.20,.19),wood,.035)
join_meshes('Balloon');export('CourseBalloon')
# Collectible star: bevelled physical token, no collider embedded.
clear();pts=[(cos(pi/2+i*pi/5)*(.50 if i%2==0 else .24),sin(pi/2+i*pi/5)*(.50 if i%2==0 else .24)) for i in range(10)]
v=[(x,y,z) for z in [-.10,.10] for x,y in pts];f=[tuple(reversed(range(10))),tuple(range(10,20))]+[(i,(i+1)%10,(i+1)%10+10,i+10) for i in range(10)]
s=bevel(mesh('Gold Star',v,f,gold),.06);s.rotation_euler.x=pi/2
join_meshes('StarToken');export('CourseStar')
# Display plinth for live cosmetic views
clear();cone('Plinth base',(0,0,-.11),.69,.73,.20,gold);cone('Plinth rim',(0,0,.02),.73,.68,.10,gold)
join_meshes('ToyPlinth');export('CollectionPlinth')
print('COURSE_EXPORT_COMPLETE')
