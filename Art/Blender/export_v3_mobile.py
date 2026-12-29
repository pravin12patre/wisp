"""Export mobile LOD of the original sculpt without changing the editable .blend."""
import bpy,os
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'));A=os.path.join(ROOT,'Assets/Resources/Art')
bpy.ops.wm.open_mainfile(filepath=os.path.join(ROOT,'Art/Blender/WispAtelier.blend'))
b=bpy.data.objects['Bird'];b.location=(0,0,0);b.scale=(1,1,1);b.rotation_euler=(0,0,0)
bpy.ops.object.select_all(action='DESELECT')
for o in [b]+list(b.children_recursive):
 o.select_set(True)
 if o.type=='MESH' and len(o.data.polygons)>400:
  mod=o.modifiers.new('Mobile detail budget','DECIMATE');mod.ratio=.48
bpy.context.view_layer.objects.active=b
bpy.ops.export_scene.fbx(filepath=os.path.join(A,'WispV3.fbx'),use_selection=True,axis_forward='-Z',axis_up='Y',apply_unit_scale=True,add_leaf_bones=False,bake_anim=False,object_types={'MESH','EMPTY'},path_mode='STRIP')
print('MOBILE_WISP_EXPORTED')
