"""Reimport each game FBX and report geometry counts and world-space bounds."""
import bpy,os
from mathutils import Vector
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'))
for name in ('CourseGate','CourseVillage','CourseWindmill','CourseCloud','CourseBalloon','CourseStar','CollectionPlinth'):
 bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
 bpy.ops.import_scene.fbx(filepath=os.path.join(ROOT,'Assets/Resources/Art',name+'.fbx'))
 meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
 assert meshes,name
 pts=[o.matrix_world@Vector(p) for o in meshes for p in o.bound_box]
 bounds=[max(p[i] for p in pts)-min(p[i] for p in pts) for i in range(3)]
 assert min(bounds)>.001,name
 if name=='CourseWindmill':assert any(o.name=='WindmillRotor' for o in meshes)
 if name=='CourseStar':assert bounds[1]<bounds[0] and bounds[1]<bounds[2],bounds
 polygons=sum(len(o.data.polygons) for o in meshes)
 tris=0
 for o in meshes:
  o.data.calc_loop_triangles();tris+=len(o.data.loop_triangles)
 print('VERIFIED',name,'meshes',len(meshes),'polygons',polygons,'triangles',tris,'bounds',tuple(round(v,3) for v in bounds))
print('ALL_COURSE_FBX_REIMPORTED')
