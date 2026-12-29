"""Run against WispHome.blend to create selected-character home art."""
import bpy, os
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'))
OUT=os.path.join(ROOT,'Assets/Resources/Art')
s=bpy.context.scene;s.cycles.use_denoising=False;s.cycles.samples=80
for name,main,wing in [('Mint',(.18,.63,.31),(.08,.34,.14)),('Pip',(.91,.24,.45),(.55,.085,.24))]:
 im=bpy.data.images.load(os.path.join(OUT,name+'Body.png'),check_existing=True)
 m=bpy.data.materials['BodyPaint'];next(n for n in m.node_tree.nodes if n.type=='TEX_IMAGE').image=im
 for key,c in [('FeatherBlue',main),('WingBlue',wing)]:
  mat=bpy.data.materials[key];mat.node_tree.nodes.get('Principled BSDF').inputs['Base Color'].default_value=(*c,1)
 s.render.filepath=os.path.join(OUT,'HomeGarden'+name+'.jpg');bpy.ops.render.render(write_still=True)
