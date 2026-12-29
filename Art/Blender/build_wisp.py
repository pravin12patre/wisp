"""Original WISP art source. Blender 4.3+; run: blender -b -t 8 -P Art/Blender/build_wisp.py"""
import bpy, math, random, os
from mathutils import Vector
from math import sin,cos,pi
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'))
OUT=os.path.join(ROOT,'Assets/Resources/Art')
os.makedirs(OUT,exist_ok=True)
random.seed(26)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
def mat(name,c,rough=.52,metal=0):
 m=bpy.data.materials.new(name);m.diffuse_color=(*c,1);m.use_nodes=True
 p=m.node_tree.nodes.get('Principled BSDF');p.inputs['Base Color'].default_value=(*c,1);p.inputs['Roughness'].default_value=rough;p.inputs['Metallic'].default_value=metal
 return m
blue=mat('FeatherBlue',(.028,.26,.82),.36)
dark=mat('WingBlue',(.019,.13,.53),.39)
cream=mat('Cream',(.97,.84,.69),.55)
white=mat('EyeWhite',(.99,.97,.93),.26)
iris=mat('Iris',(.034,.020,.035),.24)
black=mat('Pupil',(.006,.009,.018),.11)
glint=mat('Glint',(1,1,1),.18)
gold=mat('BeakGold',(1,.39,.035),.39)
orange=mat('BeakShade',(.58,.13,.014),.46)
pink=mat('Cheek',(.96,.43,.42),.6)
soil=mat('RockWarm',(.56,.27,.18),.76)
soil2=mat('RockShadow',(.37,.16,.16),.78)
soil3=mat('RockFace',(.66,.35,.23),.76)
farsoil=mat('DistanceLilac',(.37,.29,.47),.8)
grass=mat('Grass',(.31,.52,.049),.75)
grass2=mat('GrassSun',(.52,.69,.08),.7)
grass3=mat('GrassDark',(.16,.34,.045),.8)
leaf=mat('TreeLeaves',(.26,.48,.07),.62)
leaf2=mat('TreeTop',(.47,.64,.11),.65)
wood=mat('Wood',(.42,.20,.087),.68)
wall=mat('HoneyStucco',(.96,.71,.42),.58)
roof=mat('Terracotta',(.72,.24,.13),.54)
roof2=mat('RoofHighlights',(.91,.39,.18),.53)
window=mat('WindowBlue',(.085,.26,.38),.29)
cloud=mat('Cloud',(.93,.88,.93),.86)
cloud2=mat('CloudFar',(.69,.76,.92),.8)
flower=mat('PetalPeach',(1,.48,.19),.5)
flower2=mat('PetalCream',(1,.88,.47),.53)
def mesh(name,v,f,m,uv=None,smooth=True):
 me=bpy.data.meshes.new(name);me.from_pydata(v,[],f);me.update()
 o=bpy.data.objects.new(name,me);bpy.context.collection.objects.link(o)
 if m:o.data.materials.append(m)
 if uv:
  layer=me.uv_layers.new(name='UVMap')
  for poly in me.polygons:
   for loop in poly.loop_indices:
    layer.data[loop].uv=uv[me.loops[loop].vertex_index]
 for p in me.polygons:p.use_smooth=smooth
 return o
def uvball(name,pos,scale,m,seg=24,rings=16,rot=None,parent=None):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=seg,ring_count=rings,location=pos)
 o=bpy.context.object;o.name=name;o.scale=scale
 if rot:o.rotation_euler=rot
 o.data.materials.append(m)
 for p in o.data.polygons:p.use_smooth=True
 if parent:o.parent=parent
 return o
def cube(name,pos,scale,m,bevel=.08,rot=None):
 bpy.ops.mesh.primitive_cube_add(size=1,location=pos);o=bpy.context.object;o.name=name;o.scale=scale
 if rot:o.rotation_euler=rot
 bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
 o.data.materials.append(m);b=o.modifiers.new('Rounded toy edges','BEVEL');b.width=bevel;b.segments=3
 o.modifiers.new('Weighted corners','WEIGHTED_NORMAL')
 return o
def empty(name,loc=(0,0,0)):
 o=bpy.data.objects.new(name,None);bpy.context.collection.objects.link(o);o.location=loc;return o
def cone(name,pos,r1,r2,depth,m,n=32):
 bpy.ops.mesh.primitive_cone_add(vertices=n,radius1=r1,radius2=r2,depth=depth,location=pos);o=bpy.context.object;o.name=name;o.data.materials.append(m)
 bevel=o.modifiers.new('Soft edges','BEVEL');bevel.width=.035;bevel.segments=3
 for p in o.data.polygons:p.use_smooth=len(p.vertices)==4
 return o
def curve(name,points,r,m):
 cu=bpy.data.curves.new(name,'CURVE');cu.dimensions='3D';cu.resolution_u=16;cu.bevel_depth=r;cu.bevel_resolution=3
 sp=cu.splines.new('BEZIER');sp.bezier_points.add(len(points)-1)
 for p,co in zip(sp.bezier_points,points):p.co=co;p.handle_left_type=p.handle_right_type='AUTO'
 o=bpy.data.objects.new(name,cu);bpy.context.collection.objects.link(o);o.data.materials.append(m);return o
def profile(z,keys):
 for i in range(len(keys)-1):
  a,b=keys[i],keys[i+1]
  if z<=b[0]:
   t=max(0,min(1,(z-a[0])/(b[0]-a[0])));h=b[0]-a[0];out=[]
   for j in range(1,len(a)):
    p=keys[max(0,i-1)];q=keys[min(len(keys)-1,i+2)]
    m0=(b[j]-p[j])/(b[0]-p[0]);m1=(q[j]-a[j])/(q[0]-a[0])
    val=(2*t**3-3*t*t+1)*a[j]+(t**3-2*t*t+t)*h*m0+(-2*t**3+3*t*t)*b[j]+(t**3-t*t)*h*m1
    out.append(max(min(a[j],b[j]),min(max(a[j],b[j]),val)))
   return tuple(out)
 return keys[-1][1:]
# One continuous pear silhouette, with the cream facial mask painted into the surface UVs.
profile_keys=[(-.78,.02,.02,.06),(-.70,.32,.30,.04),(-.52,.48,.40,.025),(-.26,.54,.45,.02),(.00,.66,.52,0),(.28,.71,.56,0),(.54,.64,.50,.025),(.76,.40,.32,.04),(.83,.02,.02,.05)]
N=48;R=52
verts=[];faces=[];uv=[]
for j in range(R+1):
 z=-.78+1.61*j/R;rx,ry,cy=profile(z,profile_keys)
 for i in range(N+1):
  a=2*pi*(i/N-.5);verts.append((rx*sin(a),cy-ry*cos(a),z));uv.append((i/N,j/R))
for j in range(R):
 for i in range(N):
  a=j*(N+1)+i;faces.append((a,a+1,a+N+2,a+N+1))
# UV color artwork generated directly as a Blender image. Three cosmetic palettes use the same mapping.
import array
def face_texture(name,base):
 n=512;im=bpy.data.images.new(name,n,n,alpha=False);pixels=array.array('f')
 for j in range(n):
  v=(j+.5)/n;z=-.78+1.61*v
  for i in range(n):
   a=abs(2*pi*((i+.5)/n-.5))
   # One smooth bib, with double-lobed brow and a tiny blue central widow's peak.
   width=profile(z,[(-.78,0),(-.66,.44),(-.44,.93),(-.10,1.09),(.20,1.16),(.43,1.04),(.61,.66),(.72,0),(.83,0)])[0]
   notch=.13*math.exp(-((a-.03)/.16)**2)*math.exp(-((z-.60)/.13)**2)
   d=width-a-notch
   t=max(0,min(1,(d+.028)/.056));t=t*t*(3-2*t)
   # warm ivory and softly blushed cheeks, rather than separate floating cheek geometry
   b=math.exp(-((a-.74)/.22)**2-((z-.01)/.14)**2)*.36
   c=(.99,.88-.18*b,.77-.22*b)
   k=.90+.10*v
   col=tuple((base[q]*k)*(1-t)+c[q]*t for q in range(3))
   pixels.extend((*col,1))
 im.pixels.foreach_set(pixels);im.filepath_raw=os.path.join(OUT,name+'.png');im.file_format='PNG';im.save()
 return im
# The UV texture is exported for Unity runtime material assignment.
body_img=face_texture('WispBody',(.035,.29,.88))
face_texture('MintBody',(.18,.63,.31));face_texture('PipBody',(.91,.24,.45))
bodymat=mat('BodyPaint',(.035,.29,.88),.44)
nodes=bodymat.node_tree.nodes;tex=nodes.new('ShaderNodeTexImage');tex.image=body_img;bodymat.node_tree.links.new(tex.outputs['Color'],nodes.get('Principled BSDF').inputs['Base Color'])
bird=empty('Bird')
body=mesh('Body',verts,faces,bodymat,uv);body.parent=bird
# Cap the tiny poles, invisible from normal camera angles.
for side in (-1,1):
 # eye sockets integrated into the surface, with oriented elliptical ocular layers
 x=side*.292;y=-.478;z=.294
 # Normal angles face outward, not parallel discs pasted to front.
 ang=side*.31
 n=Vector((sin(ang),-cos(ang),.035))
 center=Vector((x,y,z))
 for name,offset,size,m in [('Socket',.005,(.222,.093,.260),cream),('EyeWhite',.035,(.208,.108,.245),white),('Iris',.098,(.168,.071,.196),iris),('Pupil',.142,(.129,.049,.161),black)]:
  p=center+n*offset+Vector((.022 if name in ('Iris','Pupil') else 0,0,0))
  uvball(name,p,size,m,32,20,(0,0,ang),bird)
 p=center+n*.194+Vector((-.033,0,.069));uvball('Catchlight',p,(.045,.019,.050),glint,16,12,(0,0,ang),bird)
 p=center+n*.190+Vector((.050,0,-.047));uvball('SmallCatchlight',p,(.018,.009,.020),glint,12,8,(0,0,ang),bird)
 # pivoted wing with a broad organic shape, sculpted feathers taper as they recede
 pivot=empty('Wing Left' if side<0 else 'Wing Right',(side*.47,-.02,-.21));pivot.parent=bird
 for i in range(3):
  o=uvball('WingFeather',(side*(.13+i*.04),.045+i*.028,-.018-i*.10),(.28-i*.035,.13,.122),blue if i==0 else dark,24,16,(0,side*(.30+i*.18),side*.15),pivot)
 # nested orange toes
 for toe in range(3):
  uvball('Toe',(side*.22+(toe-1)*.075,-.31-(.04 if toe==1 else 0),-.77),(.090,.145,.065),gold,20,12,(0,0,(toe-1)*.14),bird)
# sculpted beak with a visible mouth seam
uvball('UpperBeak',(0,-.569,.076),(.137,.175,.103),gold,32,18,(.16,0,0),bird)
uvball('LowerBeak',(0,-.570,-.008),(.111,.136,.057),orange,28,16,parent=bird)
uvball('BeakShine',(-.03,-.696,.103),(.038,.018,.024),mat('BeakHighlight',(1,.72,.21),.32),16,12,parent=bird)
for i in range(3):
 o=uvball('TailFeather',((i-1)*.11,.39,-.37+i*.015),(.105,.29,.105),dark,24,14,(.42,(i-1)*.18,0),bird)
# Two curved tapered crown feathers, modeled using ellipsoid deformation rather than a stick.
for i in range(2):
 o=uvball('Crest',(-.10-i*.12,.04+i*.04,.83+i*.005),(.108-i*.017,.105,.255-i*.05),blue,28,18,(.19,-.80-i*.25,-.08),bird)
# Export the actual game mesh in centered coordinates before posing the home illustration.
bpy.ops.object.select_all(action='DESELECT')
for o in [bird]+list(bird.children_recursive):o.select_set(True)
bpy.context.view_layer.objects.active=bird
bpy.ops.export_scene.fbx(filepath=os.path.join(OUT,'WispBird.fbx'),use_selection=True,axis_forward='-Z',axis_up='Y',apply_unit_scale=True,add_leaf_bones=False,bake_anim=False,object_types={'MESH','EMPTY'},path_mode='STRIP')
# Home environment: designed around a portrait composition; the center top stays clear for logo.
def island(name,x,y,z,r,depth,far=False,hero=False):
 n=18;v=[];f=[];rings=[(.10,-depth),(.38,-depth*.81),(.64,-depth*.56),(.87,-depth*.28),(1,-.10),(.95,.025)]
 for j,(rr,zz) in enumerate(rings):
  for i in range(n):
   a=2*pi*i/n;w=1+.08*sin(i*2.31+j*.82)+.035*cos(i*4.3+j)
   v.append((x+r*rr*w*cos(a),y+r*.72*rr*w*sin(a),z+zz+.05*sin(i*3.7+j)))
 for j in range(len(rings)-1):
  for i in range(n):a=j*n+i;b=j*n+(i+1)%n;f.append((a,b,b+n,a+n))
 f.append(tuple(reversed(range(n))));f.append(tuple(range((len(rings)-1)*n,len(rings)*n)))
 o=mesh(name,v,f,farsoil if far else soil,smooth=False)
 if not far:
  o.data.materials.append(soil2);o.data.materials.append(soil3)
  for p in o.data.polygons:p.material_index=0 if random.random()<.55 else (1 if random.random()<.4 else 2)
 bevel=o.modifiers.new('Weathered rounded edges','BEVEL');bevel.width=.055 if hero else .035;bevel.segments=3
 o.modifiers.new('Weighted normals','WEIGHTED_NORMAL')
 # sculpted grass overhang, unified top; varied lobes around its contour
 uvball(name+' Turf',(x,y,z+.04),(r*1.02,r*.77,.16 if hero else .12),grass2 if hero else grass,36,16)
 for i in range(12 if hero else 7):
  a=i*2*pi/(12 if hero else 7);rr=r*.87
  uvball('Turf scallop',(x+rr*cos(a),y+rr*.73*sin(a),z-.025),(r*.17,r*.13,.13),grass,16,10)
 if hero:
  for i in range(105):
   a=random.uniform(0,2*pi);rr=r*math.sqrt(random.random())*.93
   xx=x+rr*cos(a);yy=y+rr*.65*sin(a)
   if abs(xx-x)<.65 and abs(yy-y)<.55:continue
   for k in range(3):
    uvball('Grass blade',(xx+(k-1)*.030,yy,z+.16),(.026,.023,.085+random.random()*.060),grass2 if i%3 else grass,8,6,(0,(k-1)*.32,0))
 return o
def tree(x,y,z,s=1):
 cone('Tree trunk',(x,y,z+.29*s),.07*s,.045*s,.52*s,wood,12)
 for dx,dy,dz,sz in [(0,0,.62,.28),(-.14,0,.51,.22),(.16,.02,.54,.23),(.04,.03,.78,.24)]:
  uvball('Leaf canopy',(x+dx*s,y+dy*s,z+dz*s),(sz*s,sz*.84*s,sz*s),leaf2 if dz>.6 else leaf,18,12)
def flower_at(x,y,z,s=1):
 curve('Flower stem',[(x,y,z),(x+.02,y,z+.12*s)],.014*s,grass3)
 for i in range(5):
  a=i*2*pi/5
  uvball('Petal',(x+cos(a)*.052*s,y+sin(a)*.052*s,z+.14*s),(.047*s,.047*s,.025*s),flower if s>.8 else flower2,12,8)
 uvball('Flower heart',(x,y,z+.163*s),(.035*s,.035*s,.02*s),gold,12,8)
def house(x,y,z,s=1):
 # miniature storybook house with real roof volumes, beams, frame, door and dormer
 cube('Cottage walls',(x,y,z+.46*s),(.78*s,.66*s,.88*s),wall,.065*s)
 # roof gable from triangular prism, beveled tiles
 a=.52*s;h=.36*s;zz=z+.86*s
 v=[(x-a,y-.45*s,zz),(x+a,y-.45*s,zz),(x,y-.45*s,zz+h),(x-a,y+.45*s,zz),(x+a,y+.45*s,zz),(x,y+.45*s,zz+h)]
 o=mesh('Gabled terracotta roof',v,[(0,2,1),(3,4,5),(0,1,4,3),(0,3,5,2),(1,2,5,4)],roof,smooth=False)
 b=o.modifiers.new('Rounded tiles','BEVEL');b.width=.045*s;b.segments=3;o.modifiers.new('Weighted normals','WEIGHTED_NORMAL')
 for side in [-1,1]:
  for j in range(3):
   for k in range(4):
    px=x+side*(.10+j*.15)*s;py=y+(-.34+k*.22)*s;pz=zz+h*(1-abs(px-x)/a)+.025*s
    cube('Roof tile',(px,py,pz),(.18*s,.24*s,.052*s),roof2 if (j+k)%3==0 else roof,.025*s,(0,side*.60,0))
 cube('Door frame',(x,y-.35*s,z+.20*s),(.26*s,.075*s,.38*s),wood,.055*s)
 cube('Door',(x,y-.40*s,z+.20*s),(.17*s,.045*s,.31*s),roof2,.04*s)
 for side in [-1,1]:
  xx=x+side*.23*s
  cube('Window frame',(xx,y-.35*s,z+.61*s),(.21*s,.07*s,.24*s),cream,.035*s)
  cube('Window glass',(xx,y-.395*s,z+.61*s),(.14*s,.025*s,.17*s),window,.024*s)
  cube('Crossbar',(xx,y-.415*s,z+.61*s),(.15*s,.018*s,.025*s),wall,.008*s)
 cube('Chimney',(x+.27*s,y+.13*s,z+1.1*s),(.17*s,.17*s,.32*s),wall,.03*s)
 cube('Chimney cap',(x+.27*s,y+.13*s,z+1.27*s),(.22*s,.22*s,.09*s),roof,.025*s)
def balloon(x,y,z,s):
 cols=[mat('BalloonCoral'+str(s),(.95,.30,.31),.56),mat('BalloonGold'+str(s),(1,.70,.24),.56)]
 vs=[];fs=[];n=32;nr=20
 for j in range(nr+1):
  phi=pi*j/nr;rad=sin(phi)*(.74+.26*cos(phi))
  for i in range(n):
   a=2*pi*i/n;vs.append((x+.38*s*rad*cos(a),y+.38*s*rad*sin(a),z+.54*s*cos(phi)))
 for j in range(nr):
  for i in range(n):
   a=j*n+i;b=j*n+(i+1)%n;fs.append((a,a+n,b+n,b))
 o=mesh('Striped sky balloon',vs,fs,cols[0]);o.data.materials.append(cols[1])
 for p in o.data.polygons:p.material_index=(p.index%n)//4%2
 for side in [-1,1]:curve('Balloon rope',[(x+side*.14*s,y,z-.43*s),(x+side*.075*s,y,z-.70*s)],.012*s,wood)
 cube('Balloon basket',(x,y,z-.73*s),(.22*s,.18*s,.18*s),wood,.04*s)
def clouds(x,y,z,s,far=False):
 for i,(dx,dz,sz) in enumerate([(-.55,0,.38),(-.20,.13,.52),(.20,.19,.55),(.57,0,.42),(.06,-.09,.48)]):
  uvball('Cloud puff',(x+dx*s,y+random.uniform(-.06,.06)*s,z+dz*s),(sz*s,sz*.62*s,sz*.63*s),cloud2 if far else cloud,24,14)
# Layout camera coordinate: x horizontal, z vertical. Camera looks slightly down to show grass.
island('Hero garden',-1.13,-1.7,-1.46,2.84,4.45,hero=True)
bird.location=(-.76,-2.13,-.25);bird.rotation_euler[2]=math.radians(24);bird.scale=(1.28,)*3
for x,y,s in [(-2.30,-2.5,.83),(-1.95,-2.6,1),(.65,-2.0,.75),(-2.60,-1.5,.92)]:flower_at(x,y,-1.28,s)
tree(-2.75,-.75,-1.27,.9)
for i,(x,y,z) in enumerate([(-2.49,-2.55,-1.19),(-2.65,-2.21,-1.19),(1.14,-1.95,-1.19),(.93,-2.17,-1.19)]):
 uvball('Soft moss tuft',(x,y,z),(.24,.16,.12),grass if i%2 else grass2,20,12)

# Asymmetric vista; distinct silhouettes in middle and background.
island('Castle island',2.05,2.6,.05,1.58,2.3)
house(2.02,2.42,.22,1.35)
cone('Castle tower',(2.62,2.95,1.12),.28,.25,1.30,wall,32)
cone('Turret roof',(2.62,2.95,1.97),.41,.045,.52,roof,32)
uvball('Turret finial',(2.62,2.95,2.25),(.075,.075,.075),gold,20,12)
cube('Turret window frame',(2.62,2.69,1.46),(.20,.07,.30),cream,.045)
cube('Turret window',(2.62,2.65,1.46),(.13,.027,.22),window,.035)
tree(2.97,2.66,.19,.75);tree(1.25,2.88,.18,.54)
island('Lower village',2.30,3.7,-1.65,1.14,1.6)
house(2.47,3.6,-1.49,.54);tree(1.70,3.6,-1.49,.48)
island('Far gardens',-2.9,6.5,.03,1.02,2.05,far=True);tree(-2.93,6.45,.17,.55)
island('Distant spire',1.25,8.2,-.1,.8,2.2,far=True);house(1.15,8.2,.02,.64)
island('Lower foreground',2.82,-.55,-3.9,1.65,1.25);tree(2.76,-.55,-3.70,.68)
balloon(-2.22,2.8,2.12,.98);balloon(-1.25,5.3,1.10,.55)
clouds(-2.2,4.8,.62,1.55);clouds(2.7,5.7,2.2,.86);clouds(.70,7.8,-1.75,1.3,True)
clouds(2.65,1.4,-2.22,1.45);clouds(-2.4,1.9,-2.8,1.3);clouds(-1.2,9.6,2.65,.65,True)
# camera-aligned gradient world backdrop (emission panel behind set)
def aim(o,target):o.rotation_euler=(Vector(target)-o.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.camera_add(location=(0,-18,3.3));cam=bpy.context.object;aim(cam,(0,0,.0));cam.data.type='ORTHO';cam.data.ortho_scale=10.6
scene=bpy.context.scene;scene.camera=cam
# The distant atmosphere is painted onto a camera-facing card, not a flat solid clear color.
sky=mat('Sky gradient',(.18,.4,.93));nt=sky.node_tree;nt.nodes.clear()
out=nt.nodes.new('ShaderNodeOutputMaterial');em=nt.nodes.new('ShaderNodeEmission');texc=nt.nodes.new('ShaderNodeTexCoord');sep=nt.nodes.new('ShaderNodeSeparateXYZ');ramp=nt.nodes.new('ShaderNodeValToRGB')
ramp.color_ramp.elements[0].position=0;ramp.color_ramp.elements[0].color=(.39,.63,.91,1)
ramp.color_ramp.elements[1].position=1;ramp.color_ramp.elements[1].color=(.012,.085,.70,1)
mid=ramp.color_ramp.elements.new(.55);mid.color=(.085,.32,.89,1)
nt.links.new(texc.outputs['UV'],sep.inputs[0]);nt.links.new(sep.outputs['Y'],ramp.inputs[0]);nt.links.new(ramp.outputs[0],em.inputs['Color']);nt.links.new(em.outputs[0],out.inputs[0])
bpy.ops.mesh.primitive_plane_add(size=2,location=(0,13,-2.38));o=bpy.context.object;o.name='Atmosphere card';o.rotation_euler=cam.rotation_euler;o.scale=(6,5.5,1);o.data.materials.append(sky)
def area(name,loc,target,power,size,c):
 bpy.ops.object.light_add(type='AREA',location=loc);o=bpy.context.object;o.name=name;o.data.energy=power;o.data.shape='DISK';o.data.size=size;o.data.color=c;aim(o,target)
area('Warm sunlight',(-5,-8,8),(-.5,0,-1),1250,5,(1,.86,.73))
area('Cool softbox',(5,-6,3),(0,0,-1),440,7,(.68,.79,1))
area('Golden rim',(2,5,7),(-.5,0,-1),1300,4,(1,.75,.52))
scene.world.use_nodes=True;scene.world.node_tree.nodes.get('Background').inputs[0].default_value=(.30,.41,.70,1);scene.world.node_tree.nodes.get('Background').inputs[1].default_value=.38
scene.render.engine='CYCLES';scene.cycles.samples=128;scene.cycles.use_denoising=False
scene.render.resolution_x=720;scene.render.resolution_y=1440;scene.render.resolution_percentage=100
scene.view_settings.view_transform='Standard';scene.view_settings.look='None';scene.view_settings.exposure=-.18
scene.render.image_settings.file_format='JPEG';scene.render.image_settings.quality=87
scene.render.filepath=os.path.join(OUT,'HomeGarden.jpg')
bpy.ops.file.pack_all();bpy.ops.wm.save_as_mainfile(filepath=os.path.join(ROOT,'Art/Blender/WispHome.blend'),compress=True)
bpy.ops.render.render(write_still=True)
