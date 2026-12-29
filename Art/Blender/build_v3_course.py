"""Mobile geometry pass. Simplify the meadow and author a smooth collision-aligned gate."""
import bpy,os,math
from math import sin,cos,pi
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'));A=os.path.join(ROOT,'Assets/Resources/Art')
def clear():
 bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
def export(name):
 bpy.ops.object.select_all(action='SELECT');bpy.ops.export_scene.fbx(filepath=os.path.join(A,name+'.fbx'),use_selection=True,axis_forward='-Z',axis_up='Y',apply_unit_scale=True,bake_anim=False,add_leaf_bones=False,object_types={'MESH'},path_mode='STRIP')
clear();bpy.ops.import_scene.fbx(filepath=os.path.join(ROOT,'Art/Blender/MeadowV3.fbx'))
obs=[o for o in bpy.context.scene.objects if o.type=='MESH']
for o in obs:o.select_set(True)
bpy.context.view_layer.objects.active=obs[0];bpy.ops.object.join();o=bpy.context.object;o.name='MeadowGarden'
bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
m=o.modifiers.new('Mobile silhouette preservation','DECIMATE');m.ratio=.15;bpy.ops.object.modifier_apply(modifier=m.name)
export('MeadowV3Mobile')
clear()
def mat(n,c):
 m=bpy.data.materials.new(n);m.diffuse_color=(*c,1);return m
rock=mat('RockMain',(.49,.28,.20));light=mat('RockLight',(.63,.37,.24));dark=mat('RockDark',(.39,.22,.16));grass=mat('GrassMain',(.30,.55,.12));grasshi=mat('GrassLight',(.45,.67,.18));wood=mat('Wood',(.46,.22,.11))
N=48;R=36;v=[];f=[]
for j in range(R+1):
 t=j/R;z=-2.6+t*5.10
 for i in range(N):
  a=2*pi*i/N;radius=.47*(.975+.017*cos(5*a+3*t)+.014*sin(3*a-4*t));rad=radius*(.95+.05*sin(pi*t))
  v.append((rad*cos(a),rad*1.3*sin(a),z))
for j in range(R):
 for i in range(N):k=j*N+i;l=j*N+(i+1)%N;f.append((k,l,l+N,k+N))
f+=[tuple(reversed(range(N))),tuple(range(R*N,(R+1)*N))]
me=bpy.data.meshes.new('Molded sandstone');me.from_pydata(v,[],f);me.update();o=bpy.data.objects.new('Molded sandstone',me);bpy.context.collection.objects.link(o)
for m in [rock,light,dark]:me.materials.append(m)
for p in me.polygons:
 p.use_smooth=True
 # Nearly monochrome strips of weathered clay.
 if p.index<R*N:
  j=p.index//N;k=p.index%N
  if abs(j-(12+1.5*sin(k*2*pi/N)))<.55:p.material_index=1
  if abs(j-(25+1.4*sin(k*2*pi/N+1)))<.55:p.material_index=2
def ball(n,loc,scale,m):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=24,ring_count=14,location=loc);o=bpy.context.object;o.name=n;o.scale=scale;o.data.materials.append(m)
 for p in o.data.polygons:p.use_smooth=True
ball('Living grass cap',(0,0,2.54),(.49,.63,.14),grasshi)
for i in range(16):
 a=2*pi*i/16;ball('Soft moss edge',(.43*cos(a),.55*sin(a),2.48),(.095,.09,.105),grass)
obs=[o for o in bpy.context.scene.objects if o.type=='MESH'];bpy.ops.object.select_all(action='SELECT');bpy.context.view_layer.objects.active=obs[0];bpy.ops.object.join();bpy.context.object.name='AtelierGate';export('CourseGateV3')
print('MOBILE_MESH_COMPLETE')
