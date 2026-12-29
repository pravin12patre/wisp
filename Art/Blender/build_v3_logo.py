"""Original consistent sculpted title, in the same enamel language as the V3 controls."""
import bpy,os,math
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'))
src=open(os.path.join(ROOT,'Art/Blender/build_ui.py')).read();ns={'__file__':__file__};exec(src[:src.index('\nclear()\nivory=')],ns)
clear,mat,solid,setup=[ns[k] for k in ('clear','mat','solid','setup')]
clear();ivory=mat('Ivory title',(.99,.86,.66),.43);gold=mat('Gold inset',(1,.55,.05),.38)
font=bpy.data.fonts.load(os.path.join(ROOT,'Assets/Resources/WispRounded.ttf'))
cu=bpy.data.curves.new('Atelier wordmark','FONT');cu.body='ISP';cu.font=font;cu.size=1.14;cu.align_x='CENTER';cu.align_y='CENTER';cu.space_character=1.03;cu.extrude=.025;cu.bevel_depth=0;cu.bevel_resolution=0
o=bpy.data.objects.new('Atelier wordmark',cu);bpy.context.collection.objects.link(o);o.data.materials.append(ivory);o.location=(.37,-.075,0)
# Hand-made W, matching the thickness and corner radii of the other three letters.
points=[(-1.30,.20,0),(-1.13,-.27,0),(-.93,.18,0),(-.73,-.27,0),(-.55,.20,0)]
for i in range(len(points)-1):
 from mathutils import Vector
 a,b=Vector(points[i]),Vector(points[i+1]);d=b-a
 bpy.ops.mesh.primitive_cylinder_add(vertices=40,radius=.054,depth=d.length,location=(a+b)*.5)
 q=bpy.context.object;q.rotation_euler=d.to_track_quat('Z','Y').to_euler();q.data.materials.append(ivory)
 for f in q.data.polygons:f.use_smooth=True
for point in points:
 bpy.ops.mesh.primitive_uv_sphere_add(segments=32,ring_count=16,radius=.054,location=point);q=bpy.context.object;q.data.materials.append(ivory)
 for f in q.data.polygons:f.use_smooth=True
pts=[(math.cos(math.pi/2+i*math.pi/5)*(.16 if i%2==0 else .076),math.sin(math.pi/2+i*math.pi/5)*(.16 if i%2==0 else .076)+.49) for i in range(10)]
solid('Signature star',pts,gold,.10,.027)
setup(640,300,3.5,'AtelierLogo.png');bpy.context.scene.cycles.samples=64;bpy.ops.render.render(write_still=True)
