"""WISP original sculpt-style mascot; Blender 4.x. Run: blender -b -t 6 --python build_wisp.py"""
import bpy, math, os
from mathutils import Vector
from math import sin,cos,pi,sqrt
OUT=os.path.dirname(os.path.abspath(__file__))
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
for m in bpy.data.materials: bpy.data.materials.remove(m)
def rgb(h):
    return tuple((int(h[i:i+2],16)/255/12.92 if int(h[i:i+2],16)/255<=.04045 else ((int(h[i:i+2],16)/255+.055)/1.055)**2.4) for i in (0,2,4))
def mix(a,b,t): return tuple(x+(y-x)*t for x,y in zip(a,b))
def sm(a,b,x):
    t=max(0,min(1,(x-a)/(b-a)));return t*t*(3-2*t)
blue=rgb('7AAFCB'); darkblue=rgb('437999'); cream=rgb('FFF0D1'); blush=rgb('F5AB89')
def mat(name,h,rough=.43,metal=0,vertex=False):
    m=bpy.data.materials.new(name);m.diffuse_color=(*rgb(h),1);m.use_nodes=True
    n=m.node_tree.nodes; bs=n.get('Principled BSDF');bs.inputs['Base Color'].default_value=m.diffuse_color;bs.inputs['Roughness'].default_value=rough;bs.inputs['Metallic'].default_value=metal
    if vertex:
        col=n.new('ShaderNodeVertexColor');col.layer_name='Tint';m.node_tree.links.new(col.outputs['Color'],bs.inputs['Base Color'])
        bs.inputs['Sheen Weight'].default_value=.13
    return m
paint=mat('01 | dyed velvet enamel','83B4D0',.47,vertex=True)
gold=mat('02 | brushed champagne brass','E6A73E',.28,.64)
beak=mat('03 | amber enamel','EA9A26',.32)
mouth=mat('04 | warm umber interior','582719',.63)
tongue=mat('05 | apricot tongue','DE8763',.45)
socket=mat('06 | espresso eye rims','432B22',.38)
iris=mat('07 | amber iris','B87926',.21,vertex=True)
pupil=mat('08 | glassy dark pupil','241811',.14)
ivory=mat('09 | eye catchlight','FFF9E7',.19)
def mesh(name,verts,faces,material,colors=None):
    me=bpy.data.meshes.new(name);me.from_pydata(verts,[],faces);me.update()
    o=bpy.data.objects.new(name,me);bpy.context.collection.objects.link(o);o.data.materials.append(material)
    for p in me.polygons:p.use_smooth=True
    if colors:
        attr=me.color_attributes.new(name='Tint',type='FLOAT_COLOR',domain='POINT')
        for i,c in enumerate(colors): attr.data[i].color=(*c,1)
    return o
def ell(name,c,s,material,color=None,seg=72,rings=44,tilt=0):
    # surface with actual poles, smooth topology
    vs=[(c[0],c[1],c[2]-s[2])];cs=[];faces=[]
    def cp(x,y,z):return color(x,y,z) if color else blue
    cs.append(cp(0,0,-1))
    for j in range(1,rings):
        th=-pi/2+pi*j/rings
        for i in range(seg):
            a=2*pi*i/seg; x=cos(th)*cos(a);y=cos(th)*sin(a);z=sin(th)
            X=x*s[0]; Z=z*s[2]
            vs.append((c[0]+X*cos(tilt)+Z*sin(tilt),c[1]+y*s[1],c[2]-X*sin(tilt)+Z*cos(tilt)));cs.append(cp(x,y,z))
    top=len(vs);vs.append((c[0],c[1],c[2]+s[2]));cs.append(cp(0,0,1))
    for i in range(seg):faces.append((0,1+(i+1)%seg,1+i))
    for j in range(rings-2):
        for i in range(seg):
            a=1+j*seg+i;b=1+j*seg+(i+1)%seg;faces.append((a,b,b+seg,a+seg))
    for i in range(seg):faces.append((top,1+(rings-2)*seg+i,1+(rings-2)*seg+(i+1)%seg))
    return mesh(name,vs,faces,material,cs if color else None)
def headcol(x,y,z):
    # heart-like cream face, follows surface continuously; two overlapping lobes
    r=min(((x-.33)/.54)**2+((z+.06)/.65)**2,((x+.33)/.54)**2+((z+.06)/.65)**2)
    f=(1-sm(.88,1.10,r))*sm(.05,.45,-y)
    base=mix(darkblue,blue,sm(-.9,.75,z))
    base=mix(base,cream,f)
    cheek=math.exp(-((abs(x)-.54)/.16)**2-((z+.31)/.12)**2)*f*.82
    return mix(base,blush,cheek)
def bodycol(x,y,z):
    r=(x/.71)**2+((z+.06)/.87)**2
    return mix(mix(darkblue,blue,sm(-.75,.9,z)),cream,(1-sm(.94,1.08,r))*sm(.12,.52,-y))
body=ell('Body | cream breast',(0,.02,.87),(.76,.59,.79),paint,bodycol)
head=ell('Head | seamless heart mask',(0,-.035,1.88),(1.02,.78,.9),paint,headcol,160,96)
# loft follows a smooth cubic spline through control points. elliptical cross section, tapered.
def cat(p,t):
    n=len(p)-1;v=min(n-1,int(t*n));u=t*n-v
    a=Vector(p[max(v-1,0)]);b=Vector(p[v]);c=Vector(p[v+1]);d=Vector(p[min(v+2,n)])
    return .5*((2*b)+(-a+c)*u+(2*a-5*b+4*c-d)*u*u+(-a+3*b-3*c+d)*u*u*u)
def loft(name,points,radii,depth,material=paint,tip=True,steps=50,sides=16):
    vs=[];cs=[];faces=[]
    for j in range(steps+1):
        t=j/steps;pos=cat(points,t);tangent=(cat(points,min(1,t+.004))-cat(points,max(0,t-.004))).normalized()
        axis=Vector((0,-1,0)); normal=tangent.cross(axis).normalized(); axis=normal.cross(tangent).normalized()
        k=min(len(radii)-2,int(t*(len(radii)-1)));u=t*(len(radii)-1)-k;r=radii[k]*(1-u)+radii[k+1]*u;
        if radii[-1]==0 and k==len(radii)-2: r=radii[-2]*sqrt(max(0,1-u*u))
        r=max(.003,r)
        for i in range(sides):
            a=2*pi*i/sides;v=pos+normal*cos(a)*r+axis*sin(a)*r*depth;vs.append(v)
            col=mix(darkblue,blue,sm(0,.5,t));cs.append(mix(col,cream,sm(.62,1,t)) if tip else col)
        if j:
            for i in range(sides):a=(j-1)*sides+i;b=(j-1)*sides+(i+1)%sides;faces.append((a,b,b+sides,a+sides))
    faces.append(tuple(reversed(range(sides))));faces.append(tuple(steps*sides+i for i in range(sides)))
    o=mesh(name,vs,faces,material,cs if material==paint else None)
    # recalc normals to correct winding
    import bmesh
    bm=bmesh.new();bm.from_mesh(o.data);bmesh.ops.recalc_face_normals(bm,faces=bm.faces);bm.to_mesh(o.data);bm.free()
    return o
# Swept crest: layered curves, broad roots tuck into head, cream tips.
loft('Crest | primary swept curl',[(.27,.055,2.46),(-.10,.08,2.78),(-.65,.10,3.00),(-1.03,.10,2.86),(-1.16,.10,2.62),(-1.08,.06,2.43),(-.89,-.02,2.48)],[.33,.32,.21,.15,.11,.075,0],.70,steps=82,sides=28)
loft('Crest | raised curl',[(.28,.13,2.50),(.62,.20,2.81),(.62,.20,3.12),(.40,.19,3.32),(.19,.18,3.30),(.085,.16,3.17)],[.26,.22,.17,.12,.075,0],.77,steps=70,sides=24)
loft('Crest | small swept feather',[(-.72,.22,2.25),(-.99,.22,2.24),(-1.13,.24,2.40),(-1.03,.22,2.52)],[.18,.14,.09,0],.65)
# Eyes sit on the curved front shell. sculpted sockets and physically raised iris
def eye(sign):
    x=sign*.445;z=1.99;y=-.728
    for label,cy,scale,material,color in [
        ('inset dark rim',y+.023,(.250,.066,.284),socket,None),
        ('amber iris',y-.026,(.218,.055,.250),iris,lambda x,y,z:mix(rgb('774013'),rgb('D99327'),sm(.17,1,sqrt(x*x+z*z))*.87 + .1*sm(-1,1,-z))),
        ('pupil',y-.066,(.148,.035,.182),pupil,None),
        ('large glint',y-.098,(.033,.012,.041),ivory,None),
        ('small glint',y-.096,(.016,.009,.019),ivory,None)
    ]:
        xx=x;zz=z
        if 'large' in label: xx-=.055;zz+=.081
        if 'small' in label: xx+=.045;zz-=.064
        o=ell(('L' if sign<0 else 'R')+' Eye | '+label,(xx,cy,zz),scale,material,color,56,36,tilt=-sign*.12)
        angle=sign*.35
        for v in o.data.vertices:
            dx=v.co.x-x;dy=v.co.y-y
            v.co.x=x+dx*cos(angle)-dy*sin(angle)
            v.co.y=y+dx*sin(angle)+dy*cos(angle)
eye(-1);eye(1)
# sculpted smiling beak: dark opening, rounded upper lip and curved lower lip
ell('Beak | opening',(0,-.782,1.59),(.157,.142,.110),mouth)
ell('Beak | upper',(0,-.86,1.702),(.177,.184,.096),beak,seg=64)
loft('Beak | lower lip',[(-.158,-.857,1.60),(-.09,-.925,1.49),(0,-.94,1.465),(.09,-.925,1.49),(.158,-.857,1.60)],[.018,.065,.069,.065,.018],.9,beak,False)
ell('Beak | tongue',(0,-.915,1.55),(.079,.037,.042),tongue)
# Individual curved feather vanes. Rear layer then front coverts. Wing pivots.
for s in (-1,1):
    side='L' if s<0 else 'R'; bpy.ops.object.empty_add(type='PLAIN_AXES',location=(s*.60,-.07,1.26)); pivot=bpy.context.object;pivot.name=side+' Wing Pivot'
    def wing_part(name,points,radii,depth,tip=True):
        o=loft(side+' Wing | '+name,[(s*x,y,z) for x,y,z in points],radii,depth,tip=tip)
        mw=o.matrix_world.copy();o.parent=pivot;o.matrix_world=mw
    for k in range(4):
        wing_part('primary %02d'%k,[(.58,.01,1.29-k*.06),(.89,.01,1.23-k*.13),(1.28,.04,1.33-k*.20),(1.55-k*.09,.06,1.60-k*.22)],[.25,.22,.18,0],.59)
    for k in range(3):
        wing_part('covert %02d'%k,[(.52,-.17,1.33-k*.09),(.75,-.21,1.30-k*.11),(1.05-k*.06,-.25,1.26-k*.18),(1.23-k*.13,-.19,1.42-k*.20)],[.21,.19,.15,0],.62)
    wing_part('shoulder mantle',[(.45,-.36,1.37),(.65,-.28,1.22),(.82,-.22,1.10),(.99,-.10,1.12)],[.19,.24,.16,0],.5,False)
    # cheek tuft
    loft(side+' Cheek tuft',[(s*.73,-.38,1.70),(s*.9,-.27,1.57),(s*.95,-.10,1.65)],[.12,.12,0],.6,tip=False)
    # feet/toes
    for k in range(3):
        ell(side+' Foot | toe '+str(k),(s*(.19+k*.11),-.22-.04*(2-k),.13),(.12,.22,.12),beak,seg=32,rings=24)
# scarf collar from two sweeping feather strips (blue-to-cream)
for s in (-1,1):
    loft(('L' if s<0 else 'R')+' Collar',[(s*.91,-.22,1.49),(s*.64,-.55,1.31),(s*.31,-.65,1.19),(0,-.65,1.08)],[.11,.12,.085,.008],.55,tip=False)
# beveled four point star clasp with convex centre
verts=[(0,-.79,1.20)];face=[]
for i in range(8):
    a=pi/2+i*pi/4;r=(.235 if i%2==0 else .077);verts.append((cos(a)*r,-.722,1.20+sin(a)*r))
for i in range(8):face.append((0,1+i,1+(i+1)%8))
star=mesh('Signature | faceted four-point compass',verts,face,gold)
sol=star.modifiers.new('Cast depth','SOLIDIFY');sol.thickness=.055
bev=star.modifiers.new('Soft jewelry bevel','BEVEL');bev.width=.018;bev.segments=3
# model collection separate from studio. 
model=list(bpy.context.scene.objects)
scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.device='CPU';scene.cycles.samples=80;scene.cycles.use_denoising=False
scene.world.color=(.24,.25,.28)
scene.view_settings.view_transform='AgX'
def aim(o,point):o.rotation_euler=(Vector(point)-o.location).to_track_quat('-Z','Y').to_euler()
for name,loc,power,col,size in [('Key',(-3,-4,6),800,(1,.84,.69),4),('Fill',(4,-3,3),550,(.68,.83,1),3),('Rim',(1,3,5),1000,(1,.89,.72),3)]:
    bpy.ops.object.light_add(type='AREA',location=loc);o=bpy.context.object;o.name=name;o.data.energy=power;o.data.color=col;o.data.shape='DISK';o.data.size=size;aim(o,(0,0,1.6))
bpy.ops.object.camera_add();cam=bpy.context.object;scene.camera=cam;cam.data.type='ORTHO';cam.data.ortho_scale=4.15
scene.render.resolution_x=760;scene.render.resolution_y=760;scene.render.resolution_percentage=100;scene.render.image_settings.file_format='PNG'
scene.render.film_transparent=False
# save native source and Unity-ready intermediate mesh
cam.location=(2.65,-7.5,2.6);aim(cam,(0,0,1.65))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT,'WISP-Mascot-Review.blend'))
bpy.ops.object.select_all(action='DESELECT')
for o in model:o.select_set(True)
bpy.ops.export_scene.gltf(filepath=os.path.join(OUT,'WISP-Mascot-Review.glb'),use_selection=True,export_apply=True)
for name,pos in [('Hero',(2.65,-7.5,2.6)),('Front',(0,-8,2.05)),('Side',(8,0,2.05)),('Rear',(0,8,2.05))]:
    cam.location=pos;aim(cam,(0,0,1.65))
    scene.render.filepath=os.path.join(OUT,'WISP-'+name+'.png')
    bpy.ops.render.render(write_still=True)
