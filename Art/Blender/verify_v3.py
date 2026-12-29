"""Verify actual FBX imports and mesh topology counts (not Unity validation)."""
import bpy,os
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'))
for name in ('WispV3','MeadowV3Mobile','CourseGateV3'):
 bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
 bpy.ops.import_scene.fbx(filepath=os.path.join(ROOT,'Assets/Resources/Art',name+'.fbx'))
 obs=[o for o in bpy.context.scene.objects if o.type=='MESH'];assert obs,name
 if name=='WispV3':
  assert all(any(o.name.replace('_',' ')==n for o in bpy.context.scene.objects) for n in ('Wing Left','Wing Right'))
  assert any(o.name=='Body' and len(o.data.uv_layers)>0 for o in obs)
 tris=0
 for o in obs:
  o.data.calc_loop_triangles();tris+=len(o.data.loop_triangles)
 print('VERIFIED',name,len(obs),'mesh objects,',tris,'triangles')
print('V3_FBXS_OK')
