"""Render an art/layout review composite from the actual Unity assets; not a Unity screenshot."""
import bpy,os,math
from math import sin,cos,pi
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'));A=os.path.join(ROOT,'Assets/Resources/Art')
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
def flat(name,color=None,path=None):
 m=bpy.data.materials.new(name);m.use_nodes=True;n=m.node_tree.nodes;n.clear();out=n.new('ShaderNodeOutputMaterial');e=n.new('ShaderNodeEmission')
 if path:
  tex=n.new('ShaderNodeTexImage');tex.image=bpy.data.images.load(path,check_existing=True)
  m.node_tree.links.new(tex.outputs['Color'],e.inputs[0])
  mix=n.new('ShaderNodeMixShader');tr=n.new('ShaderNodeBsdfTransparent');m.node_tree.links.new(tex.outputs['Alpha'],mix.inputs[0]);m.node_tree.links.new(tr.outputs[0],mix.inputs[1]);m.node_tree.links.new(e.outputs[0],mix.inputs[2]);m.node_tree.links.new(mix.outputs[0],out.inputs[0])
 else:e.inputs[0].default_value=(*color,1);m.node_tree.links.new(e.outputs[0],out.inputs[0])
 return m
def card(name,x,y,w,h,z,file):
 bpy.ops.mesh.primitive_plane_add(size=2,location=(x-.5,y*2-1,z));o=bpy.context.object;o.name=name;o.scale=(w/2,h,1);o.data.materials.append(flat(name,path=os.path.join(A,file)))
font=bpy.data.fonts.load(os.path.join(ROOT,'Assets/Resources/WispRounded.ttf'))
cream=flat('Cream',(.99,.92,.79));ink=flat('Ink',(.14,.053,.012));shadow=flat('Text shadow',(.055,.085,.17))
def label(s,x,y,size,z,m=cream):
 cv=bpy.data.curves.new(s,'FONT');cv.body=s;cv.font=font;cv.size=size;cv.align_x='CENTER';cv.align_y='CENTER';o=bpy.data.objects.new(s,cv);bpy.context.collection.objects.link(o);o.location=(x-.5,y*2-1,z);o.data.materials.append(m)
def poly(name,x,y,w,h,points,m=cream,z=.6):
 vs=[(x-.5+u*w/2,y*2-1+v*h,z) for u,v in points];mesh=bpy.data.meshes.new(name);mesh.from_pydata(vs,[],[list(range(len(vs)))]);mesh.update();o=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(o);o.data.materials.append(m)
def box(name,x,y,w,h,m=cream):poly(name,x,y,w,h,[(-1,-1),(1,-1),(1,1),(-1,1)],m)
card('Key art',.5,.5,1.05,1.08,0,'AtelierHome.jpg')
m=flat('Footer contrast',(.025,.078,.13));nt=m.node_tree;n=nt.nodes;out=next(x for x in n if x.type=='OUTPUT_MATERIAL');e=next(x for x in n if x.type=='EMISSION');mix=n.new('ShaderNodeMixShader');tr=n.new('ShaderNodeBsdfTransparent');tc=n.new('ShaderNodeTexCoord');sep=n.new('ShaderNodeSeparateXYZ');r=n.new('ShaderNodeValToRGB');r.color_ramp.elements[0].color=(.85,.85,.85,1);r.color_ramp.elements[1].color=(0,0,0,1);nt.links.new(tc.outputs['UV'],sep.inputs[0]);nt.links.new(sep.outputs['Y'],r.inputs[0]);nt.links.new(r.outputs['Color'],mix.inputs[0]);nt.links.new(tr.outputs[0],mix.inputs[1]);nt.links.new(e.outputs[0],mix.inputs[2]);nt.links.new(mix.outputs[0],out.inputs[0]);bpy.ops.mesh.primitive_plane_add(size=2,location=(0,-.73,.05));o=bpy.context.object;o.scale=(.53,.33,1);o.data.materials.append(m)

card('WISP logo',.5,.8595,.85,.1992,.10,'AtelierLogo.png')
label('Fly · Collect · Explore',.5,.741,.047,.19,shadow);label('Fly · Collect · Explore',.5,.744,.047,.20)
card('Play capsule',.5,.238,.62,.112,.20,'AtelierPlay.png')
poly('Play glyph',.32,.238,.06,.024,[(-1,-1),(1,0),(-1,1)],ink)
label('Play',.56,.238,.086,.6,ink)
for x,s in [(.195,'Collection'),(.5,'High Score'),(.805,'Rewards')]:
 card(s+' medallion',x,.1285,.19,.095,.20,'AtelierNav.png')
 label(s,x,.059,.043,.3,shadow);label(s,x,.061,.043,.4)
poly('Star',.195,.1285,.065,.032,[(cos(pi/2+i*pi/5)*(1 if i%2==0 else .48),sin(pi/2+i*pi/5)*(1 if i%2==0 else .48)) for i in range(10)])
for x,h in [(.478,.019),(.5,.032),(.522,.024)]:box('Score bar',x,.113+h/2,.016,h/2)
box('Gift',.805,.126,.060,.022);box('Gift lid',.805,.149,.071,.006)
box('Gift ribbon',.805,.132,.009,.030,ink)
card('Settings',.90,.938,.15,.075,.2,'AtelierNav.png')
poly('Gear',.90,.938,.051,.026,[(cos(i*pi/8)*(1 if i%2==0 else .73),sin(i*pi/8)*(1 if i%2==0 else .73)) for i in range(16)])
poly('Gear center',.90,.938,.020,.010,[(cos(i*pi/12),sin(i*pi/12)) for i in range(24)],ink,.65)
label('Best 0',.5,.020,.033,.4)
bpy.ops.object.camera_add(location=(0,0,10));cam=bpy.context.object;cam.data.type='ORTHO';cam.data.ortho_scale=2
s=bpy.context.scene;s.camera=cam;s.render.engine='CYCLES';s.cycles.samples=8;s.cycles.use_denoising=False;s.render.resolution_x=720;s.render.resolution_y=1440;s.render.resolution_percentage=100
s.view_settings.view_transform='Standard';s.view_settings.look='None';s.render.image_settings.file_format='JPEG';s.render.image_settings.quality=88;s.render.filepath=os.path.join(ROOT,'Docs/Preview/Atelier-Home-Review.jpg');bpy.ops.render.render(write_still=True)
