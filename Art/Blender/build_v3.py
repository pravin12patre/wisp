"""WISP Toy Atelier: original sculpted character and a miniature garden. Blender 4.3."""
import bpy,math,random,os,array
from mathutils import Vector
from math import sin,cos,pi
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'));OUT=os.path.join(ROOT,'Assets/Resources/Art')
random.seed(37)
# Reuse small mesh utilities only, not the former character or scene.
prefix=open(os.path.join(ROOT,'Art/Blender/build_wisp.py')).read()
ns={'__file__':__file__};exec(prefix[:prefix.index('# One continuous pear silhouette')],ns)
mat,mesh,uvball,cube,empty,cone,curve,profile=[ns[k] for k in ('mat','mesh','uvball','cube','empty','cone','curve','profile')]
def material(n,c,r=.52):
 m=mat(n,c,r);p=m.node_tree.nodes.get('Principled BSDF');p.inputs['Coat Weight'].default_value=.09;p.inputs['Coat Roughness'].default_value=.45;return m
bodyblue=material('Porcelain blue',(.04,.37,.66),.46)
wingblue=material('Satin blue',(.032,.22,.44),.48)
wingtip=material('Sky blue',(.11,.48,.67),.48)
ivory=material('Warm porcelain',(.97,.87,.72),.44)
white=material('Eye porcelain',(.98,.97,.89),.24)
iris=material('Honey iris',(.24,.075,.025),.28)
irisedge=material('Iris edge',(.07,.035,.025),.24)
pupil=material('Deep pupil',(.009,.017,.025),.10)
glint=material('Soft reflection',(1,.98,.91),.16)
gold=material('Honey enamel',(1,.52,.07),.33)
goldshade=material('Golden seam',(.57,.18,.025),.52)
# Sculpted continuous silhouette: fuller forehead, rounded cheek and flattened foot area.
keys=[(-.78,.025,.025,.04),(-.715,.32,.29,.035),(-.58,.49,.42,.015),(-.32,.61,.49,-.01),(-.03,.69,.55,-.02),(.23,.76,.61,0),(.46,.71,.57,.04),(.65,.55,.45,.07),(.78,.34,.27,.10),(.84,.015,.015,.11)]
N=96;R=76;vs=[];fs=[];uv=[]
for j in range(R+1):
 z=-.78+1.62*j/R;rx,ry,cy=profile(z,keys)
 for i in range(N+1):
  a=2*pi*(i/N-.5);vs.append((rx*sin(a),cy-ry*cos(a),z));uv.append((i/N,j/R))
for j in range(R):
 for i in range(N):
  k=j*(N+1)+i;fs.append((k,k+1,k+N+2,k+N+1))
def texture(name,col):
 n=512;im=bpy.data.images.new(name,n,n,alpha=False);pixels=array.array('f')
 for j in range(n):
  v=(j+.5)/n;z=-.78+1.62*v
  for i in range(n):
   a=abs(2*pi*((i+.5)/n-.5))
   w=profile(z,[(-.78,0),(-.68,.48),(-.44,.92),(-.08,1.13),(.24,1.18),(.44,1.03),(.63,.65),(.74,0),(.84,0)])[0]
   notch=.24*math.exp(-((a-.01)/.22)**2-((z-.59)/.14)**2)
   t=max(0,min(1,(w-a-notch+.023)/.046));t=t*t*(3-2*t)
   blush=.30*math.exp(-((a-.78)/.24)**2-((z-.015)/.11)**2)
   c=(.99,.90-.20*blush,.78-.24*blush)
   # Subtle hand-painted glaze, not noisy random patches. Lighter crown and teal-blue shoulders.
   k=.65+.35*v; rim=.08*math.exp(-((a-1.35)/.4)**2)
   base=tuple(min(1,col[q]*k+rim*(.30,.65,1)[q]) for q in range(3))
   # small hand-painted cheek freckles on both cheeks
   freckles=0
   for aa,zz,r in [(.75,.02,.025),(.85,.063,.018),(.93,.006,.014)]:
    if ((a-aa)/r)**2+((z-zz)/(r*.62))**2<1:freckles=.22
   c=tuple(c[q]*(1-freckles)+(.65,.29,.20)[q]*freckles for q in range(3))
   pixels.extend((*[base[q]*(1-t)+c[q]*t for q in range(3)],1))
 im.pixels.foreach_set(pixels);im.filepath_raw=os.path.join(OUT,name+'.png');im.file_format='PNG';im.save();return im
pal=[('Wisp',(.055,.38,.73)),('Mint',(.12,.60,.39)),('Pip',(.83,.28,.43))]
maps=[texture(n+'V3Body',c) for n,c in pal]
paint=material('Body paint',(.055,.38,.73),.46);nt=paint.node_tree;t=nt.nodes.new('ShaderNodeTexImage');t.image=maps[0];nt.links.new(t.outputs['Color'],nt.nodes.get('Principled BSDF').inputs['Base Color'])
bird=empty('Bird');b=mesh('Body',vs,fs,paint,uv);b.parent=bird
def ball(n,pos,s,m,rot=None,parent=bird):
 return uvball(n,pos,s,m,40,24,rot,parent)
# Curved organic feather: ellipsoidal cross sections following a curved tapered spline.
def plume(name,points,rx,ry,m,parent=None):
 v=[];f=[];n=16;r=24
 for j in range(r+1):
  s=j/r;u=s*(len(points)-1);i=min(len(points)-2,int(u));k=u-i
  p=Vector(points[i]).lerp(Vector(points[i+1]),k)
  tangent=(Vector(points[i+1])-Vector(points[i])).normalized();side=tangent.cross(Vector((0,1,0))).normalized()
  if side.length<.01:side=Vector((1,0,0))
  other=tangent.cross(side).normalized();w=max(.015,sin(pi*s)**.65)*(1-.38*s)
  for l in range(n):
   a=2*pi*l/n;v.append(tuple(p+side*(cos(a)*rx*w)+other*(sin(a)*ry*w)))
 for j in range(r):
  for i in range(n):a=j*n+i;k=j*n+(i+1)%n;f.append((a,k,k+n,a+n))
 f+=[tuple(reversed(range(n))),tuple(range(r*n,(r+1)*n))]
 o=mesh(name,v,f,m);o.parent=parent;return o
for side in [-1,1]:
 a=side*.20;center=Vector((side*.300,-.550,.255));n=Vector((sin(a),-cos(a),.045))
 for name,off,s,m in [('EyeWhite',.015,(.258,.130,.286),white),('IrisRim',.117,(.185,.067,.211),irisedge),('Iris',.145,(.168,.066,.188),iris),('Pupil',.194,(.120,.044,.146),pupil)]:
  ball(name,center+n*off+Vector((.013 if name!='EyeWhite' else 0,0,.016)),s,m,(0,0,a))
 ball('Catchlight',center+n*.247+Vector((-.047,0,.095)),(.055,.022,.057),glint,(0,0,a))
 ball('SmallCatchlight',center+n*.241+Vector((.052,0,-.052)),(.020,.009,.023),glint,(0,0,a))
 # Sculpted lower wing with intentional layered feathers and raised accent.
 piv=empty('Wing Left' if side<0 else 'Wing Right',(side*.52,.035,-.19));piv.parent=bird
 plume('WingPalm',[(0,0,.11),(side*.18,-.025,.07),(side*.32,.035,-.09),(side*.38,.13,-.23)],.19,.115,wingblue,piv)
 for i in range(3):
  plume('WingFeather',[(side*.08,.01,-.02),(side*(.25+.045*i),-.005,-.08-.053*i),(side*(.39-.033*i),.055,-.16-.075*i)],.11,.080,wingtip if i==0 else wingblue,piv)
 ball('Toe',(side*.24,-.22,-.77),(.17,.19,.078),gold)
 for k in [-1,1]:ball('Toe', (side*.24+k*.09,-.32,-.785),(.070,.085,.053),gold)
# Warm beak with tapered upper bill and a thin dark mouth seam.
ball('LowerBeak',(0,-.655,-.028),(.113,.126,.052),goldshade)
ball('UpperBeak',(0,-.669,.027),(.145,.168,.087),gold,(.17,0,0))
for i in range(3):plume('TailFeather',[((i-1)*.07,.33,-.34),((i-1)*.13,.56,-.27),((i-1)*.19,.78,-.13)],.10,.085,wingblue,bird)
# The signature three wind-swept curved feathers, not ordinary spheres.
for i in range(3):
 plume('Crest',[(.02-i*.055,.07,.66),(-.05-i*.07,.10,.86),(-.16-i*.105,.13,.99-i*.033),(-.31-i*.10,.21,1.04-i*.075)],.14-i*.025,.11-i*.012,bodyblue,bird)
# Tiny molded golden star charm embedded into the chest: unique WISP visual motif.
pts=[(cos(pi/2+i*pi/5)*(.11 if i%2==0 else .052),sin(pi/2+i*pi/5)*(.11 if i%2==0 else .052)) for i in range(10)]
vv=[(x,-.505+d,z-.39) for d in [-.026,.017] for x,z in pts];ff=[tuple(reversed(range(10))),tuple(range(10,20))]+[(i,(i+1)%10,(i+1)%10+10,i+10) for i in range(10)]
ch=mesh('CharmStar',vv,ff,gold,smooth=False);ch.parent=bird;mod=ch.modifiers.new('Polished rim','BEVEL');mod.width=.014;mod.segments=4;ch.modifiers.new('Normals','WEIGHTED_NORMAL')
def export(name,objects):
 bpy.ops.object.select_all(action='DESELECT')
 for o in objects:o.select_set(True)
 bpy.context.view_layer.objects.active=objects[0]
 bpy.ops.export_scene.fbx(filepath=os.path.join(OUT,name+'.fbx'),use_selection=True,axis_forward='-Z',axis_up='Y',apply_unit_scale=True,add_leaf_bones=False,bake_anim=False,object_types={'MESH','EMPTY'},path_mode='STRIP')
export('WispV3', [bird]+list(bird.children_recursive))
# One detailed, smooth miniature garden, with soft materials and warm earthy contours.
soil=material('RockWarm',(.49,.28,.20),.78);rocklight=material('RockLight',(.66,.40,.26),.76);rockdark=material('RockDark',(.42,.23,.19),.80)
# Smooth rock color mottling, with broad soft variation instead of discrete panel colors.
nt=soil.node_tree;noise=nt.nodes.new('ShaderNodeTexNoise');noise.inputs['Scale'].default_value=2.5;noise.inputs['Detail'].default_value=2;rr=nt.nodes.new('ShaderNodeValToRGB');rr.color_ramp.elements[0].color=(.32,.15,.105,1);rr.color_ramp.elements[1].color=(.66,.39,.24,1);nt.links.new(noise.outputs['Fac'],rr.inputs[0]);nt.links.new(rr.outputs['Color'],nt.nodes.get('Principled BSDF').inputs['Base Color'])
grass=material('GrassMain',(.25,.46,.095),.78);grasslight=material('GrassLight',(.41,.67,.145),.76);grassdark=material('GrassDark',(.15,.33,.08),.83)
wood=material('Wood',(.34,.16,.08),.75);stone=material('Pebble',(.80,.66,.49),.75)
petal=material('Flower Coral',(.99,.34,.26),.52);petal2=material('Flower Cream',(1,.75,.26),.52);leaf=material('Leaf Jade',(.12,.42,.22),.65);leaflight=material('Leaf Green',(.28,.62,.25),.65)
wall=material('Stucco',(.91,.79,.52),.60);roof=material('Roof',(.67,.20,.105),.56);glass=material('Window',(.065,.21,.28),.25)
cloudmat=material('Cloud',(.84,.89,.94),.84);far=material('Far Cloud',(.56,.72,.82),.85)
def organic_island(n,x,y,z,w,d,h,detail=False):
 N=64;R=24;v=[];f=[]
 keys=[(-1,.07),(-.94,.23),(-.78,.52),(-.53,.75),(-.29,.92),(-.10,1),(0,.94)]
 for j in range(R+1):
  q=-1+j/R;r=profile(q,keys)[0]
  for i in range(N):
   a=2*pi*i/N;wave=1+.038*sin(3*a+.9*q)+.024*cos(5*a-1.1*q)
   v.append((x+w*r*cos(a)*wave,y+d*r*sin(a)*wave,z+h*q+.022*sin(4*a+2*q)))
 for j in range(R):
  for i in range(N):k=j*N+i;l=j*N+(i+1)%N;f.append((k,l,l+N,k+N))
 f+=[tuple(reversed(range(N))),tuple(range(R*N,(R+1)*N))]
 o=mesh(n,v,f,soil);o.data.materials.append(rocklight);o.data.materials.append(rockdark)
 # coherent strata, not random faceted dark panels.
 for p in o.data.polygons:
  if p.index<R*N:
   j=p.index//N;i=p.index%N
   # Keep shading continuous; the smooth geological glaze is authored below.
   p.material_index=0
 turf=uvball(n+' Meadow',(x,y,z+.005),(w*1.008,d*1.00,.135 if detail else .10),grasslight,64,24)
 # cohesive soft lip, irregular rolling contour
 for i in range(40 if detail else 18):
  a=i*2*pi/(40 if detail else 18);r=1+.026*sin(3*a)
  uvball('Moss edge',(x+w*.94*r*cos(a),y+d*.94*r*sin(a),z-.028),(.14*w,.12*d,.105),grass if i%3 else grasslight,18,12)
 return o
def flower(x,y,z,s,c):
 curve('Curved stem',[(x,y,z),(x+.022,y,z+.15*s),(x+.05,y,z+.27*s)],.012*s,leaf)
 for k in [-1,1]:
  o=uvball('Leaf',(x+k*.055*s,y,z+.085*s),(.095*s,.035*s,.036*s),leaflight,16,12,(0,k*.65,0))
 for i in range(5):
  a=i*2*pi/5;uvball('Petal',(x+.05+cos(a)*.060*s,y-.012,z+.27*s+sin(a)*.060*s),(.060*s,.036*s,.051*s),c,20,14,(0,-a,0))
 uvball('Flower heart',(x+.05,y-.044,z+.27*s),(.045*s,.028*s,.045*s),gold,20,12)
def tree(x,y,z,s):
 curve('Curved tree trunk',[(x,y,z),(x-.04*s,y,z+.25*s),(x+.05*s,y,z+.68*s)],.07*s,wood)
 for dx,dz,sz,c in [(0,.66,.31,leaf),(-.19,.54,.24,leaf),(.20,.65,.26,leaflight),(-.05,.89,.26,leaflight)]:
  uvball('Tree canopy',(x+dx*s,y,z+dz*s),(sz*s,sz*.76*s,sz*s),c,28,18)
def cottage(x,y,z,s):
 cube('Cottage',(x,y,z+.36*s),(.64*s,.56*s,.72*s),wall,.10*s)
 a=.43*s;zz=z+.72*s;h=.33*s
 v=[(x-a,y-.35*s,zz),(x+a,y-.35*s,zz),(x,y-.35*s,zz+h),(x-a,y+.35*s,zz),(x+a,y+.35*s,zz),(x,y+.35*s,zz+h)]
 o=mesh('Rounded gable',v,[(0,2,1),(3,4,5),(0,1,4,3),(0,3,5,2),(1,2,5,4)],roof,smooth=False);m=o.modifiers.new('Rounded shingles','BEVEL');m.width=.07*s;m.segments=4;o.modifiers.new('Normal','WEIGHTED_NORMAL')
 for k in range(4):
  for side in [-1,1]:
   u=(k+.6)*.092*s;cube('Roof scallop',(x+side*u,y-.27*s,zz+h*(1-u/a)+.02*s),(.15*s,.23*s,.048*s),roof,.022*s,(0,side*.66,0))
 cube('Door',(x,y-.287*s,z+.19*s),(.20*s,.044*s,.32*s),wood,.046*s)
 for k in [-1,1]:
  cube('Window frame',(x+k*.19*s,y-.29*s,z+.50*s),(.19*s,.060*s,.20*s),stone,.045*s)
  cube('Window',(x+k*.19*s,y-.326*s,z+.50*s),(.12*s,.025*s,.13*s),glass,.028*s)
 cube('Chimney',(x+.18*s,y+.10*s,z+.91*s),(.14*s,.14*s,.26*s),wall,.035*s)
def cloud(x,y,z,s,m):
 for dx,dz,r in [(-.61,.02,.36),(-.27,.14,.53),(.22,.19,.56),(.67,.02,.35),(.03,-.12,.45)]:
  uvball('Soft cloud',(x+dx*s,y,z+dz*s),(r*s,r*.67*s,r*.62*s),m,32,20)
# Main island is a centered collector's diorama with a planted border and stepping stones.
before=set(bpy.context.scene.objects);organic_island('WISP meadow',0,0,-1.00,1.83,1.02,1.87,True)
for x,y,s in [(-1.22,.39,.88),(1.27,.35,1.02)]:tree(x,y,-.91,s)
# A tiny cottage tucked behind and framed by blossoms.
cottage(-1.13,.45,-.88,.57)
for i in range(19):
 a=pi+pi*i/18;r=.85+.08*sin(i*1.7)
 x=1.76*r*cos(a);y=1.02*r*sin(a)
 if abs(x)<.42:continue
 flower(x,y,-.87,.70+random.random()*.50,petal if i%3==0 else petal2)
for i in range(7):
 x=.88*sin(i*.19);y=-.91+i*.13;uvball('Path pebble',(x,y,-.855),(.115,.074,.035),stone,20,12,(0,0,i*.21))
for i in range(45):
 a=random.random()*2*pi;r=.73+random.random()*.19;x=1.65*r*cos(a);y=.87*r*sin(a)
 if y<-.2 and abs(x)<.45:continue
 for k in [-1,0,1]:
  plume('Meadow leaf',[(x+k*.025,y,-.91),(x+k*.055,y,-.84),(x+k*.073,y-.008,-.77-random.random()*.06)],.025,.015,grassdark if i%3==0 else grass)
heroObjects=list(set(bpy.context.scene.objects)-before)
# Export the hero meadow as editable Unity FBX; separate from bird.
# Convert curves before export since FBX object_types restricts meshes.
for o in heroObjects:
 if o.type=='CURVE':
  bpy.ops.object.select_all(action='DESELECT');o.select_set(True);bpy.context.view_layer.objects.active=o;bpy.ops.object.convert(target='MESH')
heroObjects=list(set(bpy.context.scene.objects)-before)
export('MeadowV3',heroObjects)
# Raw sculpt is an intermediate, not an app resource.
os.replace(os.path.join(OUT,'MeadowV3.fbx'),os.path.join(ROOT,'Art/Blender/MeadowV3.fbx'))
bird.location=(0,-.32,.08);bird.scale=(1.20,)*3;bird.rotation_euler[2]=math.radians(-9)
# Separate silhouette and depth layers, deliberately leave plenty of negative space for UI.
organic_island('Distant village',-2.38,4.6,.27,1.13,.67,1.67);cottage(-2.28,4.62,.38,.90);tree(-3.02,4.8,.37,.51)
organic_island('High garden',2.44,6,1.40,.94,.65,1.65);tree(2.35,6,1.53,1.0);cottage(2.78,6.1,1.50,.58)
organic_island('Tiny lookout',2.6,3,-2.54,.88,.53,1.1);tree(2.63,3.1,-2.43,.60)
cloud(-2.55,3,2.5,.90,cloudmat);cloud(1.75,8,2.8,.85,far);cloud(-2.5,6,-1.30,1.15,far);cloud(2.4,1,-2.4,1.1,cloudmat);cloud(-1.8,1,-3.24,.79,cloudmat)
# Airborne seeds / small gold accents, not competing with the character.
for x,y,z,s in [(-1.9,1,.48,.075),(1.66,1,.65,.055),(1.82,2,-.34,.06),(-1.4,5,1.75,.05)]:
 uvball('Sun mote',(x,y,z),(s,s,s),gold,16,12)
def aim(o,p):o.rotation_euler=(Vector(p)-o.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.camera_add(location=(0,-18,3.1));cam=bpy.context.object;aim(cam,(0,0,-.18));cam.data.type='ORTHO';cam.data.ortho_scale=9.3;s=bpy.context.scene;s.camera=cam
# Hand-painted sky gradient with mellow dawn palette.
sky=bpy.data.materials.new('Atelier sky');sky.use_nodes=True;nt=sky.node_tree;nt.nodes.clear();out=nt.nodes.new('ShaderNodeOutputMaterial');em=nt.nodes.new('ShaderNodeEmission');tc=nt.nodes.new('ShaderNodeTexCoord');sep=nt.nodes.new('ShaderNodeSeparateXYZ');r=nt.nodes.new('ShaderNodeValToRGB')
r.color_ramp.elements[0].color=(.45,.72,.80,1);r.color_ramp.elements[1].color=(.025,.12,.43,1);mid=r.color_ramp.elements.new(.52);mid.color=(.085,.34,.62,1)
nt.links.new(tc.outputs['UV'],sep.inputs[0]);nt.links.new(sep.outputs['Y'],r.inputs[0]);nt.links.new(r.outputs['Color'],em.inputs[0]);nt.links.new(em.outputs[0],out.inputs[0])
bpy.ops.mesh.primitive_plane_add(size=2,location=(0,15,-2.7));o=bpy.context.object;o.rotation_euler=cam.rotation_euler;o.scale=(7.5,6,1);o.data.materials.append(sky)
def area(name,loc,target,power,size,c):
 bpy.ops.object.light_add(type='AREA',location=loc);o=bpy.context.object;o.name=name;o.data.energy=power;o.data.shape='DISK';o.data.size=size;o.data.color=c;aim(o,target)
area('Soft late afternoon',(-4,-6,7),(0,0,-.5),1800,5,(1,.83,.62))
area('Blue bounce',(4,-2,3),(0,0,-.5),620,6,(.60,.79,1))
area('Honey rim',(3,4,6),(0,0,0),1900,3,(1,.75,.43))
s.world.use_nodes=True;s.world.node_tree.nodes.get('Background').inputs[0].default_value=(.38,.48,.60,1);s.world.node_tree.nodes.get('Background').inputs[1].default_value=.45
s.render.engine='CYCLES';s.cycles.samples=64;s.cycles.use_denoising=False;s.render.resolution_x=720;s.render.resolution_y=1440;s.render.resolution_percentage=100;s.view_settings.view_transform='Standard';s.view_settings.look='None';s.view_settings.exposure=-.28
s.render.image_settings.file_format='JPEG';s.render.image_settings.quality=92
s.render.filepath=os.path.join(OUT,'AtelierHome.jpg')
bpy.ops.file.pack_all();bpy.ops.wm.save_as_mainfile(filepath=os.path.join(ROOT,'Art/Blender/WispAtelier.blend'),compress=True)
bpy.ops.render.render(write_still=True)
# Reuse same scene, render separate bird-free plate and sunset version.
for o in bird.children_recursive:o.hide_render=True
s.render.filepath=os.path.join(OUT,'AtelierGarden.jpg');bpy.ops.render.render(write_still=True)
r.color_ramp.elements[0].color=(.84,.43,.30,1);r.color_ramp.elements[1].color=(.10,.10,.30,1);r.color_ramp.elements[1].position=.52;r.color_ramp.elements[2].color=(.045,.075,.19,1)
s.render.filepath=os.path.join(OUT,'AtelierEvening.jpg');bpy.ops.render.render(write_still=True)
print('ATELIER_COMPLETE')
