"""Review actual rendered art in the runtime screen layout. These are NOT Unity screenshots."""
import bpy,os,math
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'));A=os.path.join(ROOT,'Assets/Resources/Art')
src=open(os.path.join(ROOT,'Art/Blender/render_home_preview.py')).read()
ns={'__file__':os.path.join(ROOT,'Art/Blender/render_home_preview.py')};exec(src[:src.index("card('Key art'")],ns)
card,label,box,poly,flat=[ns[k] for k in ['card','label','box','poly','flat']]
cream,ink,shadow=[ns[k] for k in ['cream','ink','shadow']]
navy=flat('Dark violet',(.12,.07,.23))
def pill(title,x,y,w,h,asset,fg=cream,size=.055):
 card(title,x,y,w,h,.40,asset);label(title,x,y,size,.6,fg)
def setup():
 bpy.ops.object.camera_add(location=(0,0,10));cam=bpy.context.object;cam.data.type='ORTHO';cam.data.ortho_scale=2
 s=bpy.context.scene;s.camera=cam;s.render.engine='CYCLES';s.cycles.samples=8;s.cycles.use_denoising=False;s.render.resolution_x=600;s.render.resolution_y=1200;s.render.resolution_percentage=100
 s.view_settings.view_transform='Standard';s.view_settings.look='None';s.render.image_settings.file_format='JPEG';s.render.image_settings.quality=90
 return s
def render(file):
 s=setup();s.render.filepath=os.path.join(ROOT,'Docs/Preview',file);bpy.ops.render.render(write_still=True)
def clear():
 bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
game=os.path.join(ROOT,'Docs/Preview/Atelier-Gameplay-Art.jpg')
card('Original course render',.5,.5,1,1,0,game)
card('Stars',.175,.947,.30,.074,.20,'AtelierChip.png');card('Star',.105,.947,.09,.054,.4,'GoldStarIcon.png');label('3',.21,.947,.073,.6)
label('12',.5,.946,.11,.6)
card('Pause',.905,.947,.13,.074,.2,'AtelierNav.png');box('Pause left',.891,.947,.012,.022);box('Pause right',.919,.947,.012,.022)
render('Atelier-Gameplay-Review.jpg')
clear()
# Dim matte as a translucent emission material on a separate card.
card('Original course art',.5,.5,1,1,0,game)
m=flat('Dim',(.06,.06,.16));n=m.node_tree.nodes;e=next(x for x in n if x.type=='EMISSION');out=next(x for x in n if x.type=='OUTPUT_MATERIAL');mix=n.new('ShaderNodeMixShader');tr=n.new('ShaderNodeBsdfTransparent');mix.inputs[0].default_value=.65;m.node_tree.links.new(tr.outputs[0],mix.inputs[1]);m.node_tree.links.new(e.outputs[0],mix.inputs[2]);m.node_tree.links.new(mix.outputs[0],out.inputs[0])
poly('Dim scrim',.5,.5,1,1,[(-1,-1),(1,-1),(1,1),(-1,1)],m,.1)
card('Pause panel',.5,.49,.86,.49,.2,'AtelierCard.png');card('Sleeping Wisp',.5,.725,.50,.25,.3,'AtelierSleepWisp.png');label('Paused',.5,.595,.086,.6,navy)
pill('Resume',.5,.4925,.68,.095,'AtelierPlay.png',ink)
pill('Restart',.5,.3925,.68,.085,'AtelierBlue.png')
pill('Home',.5,.3115,.54,.073,'AtelierCream.png',navy)
render('Atelier-Pause-Review.jpg')
clear()
card('Evening',.5,.5,1.05,1.08,0,'AtelierEvening.jpg');poly('Dim',.5,.5,1,1,[(-1,-1),(1,-1),(1,1),(-1,1)],m,.1)
label('Game Over',.5,.89,.090,.6)
card('Result panel',.5,.57,.83,.42,.2,'AtelierTile.png');card('Sleeping Wisp',.38,.645,.48,.25,.3,'AtelierSleepWisp.png')
label('Score',.715,.687,.053,.6);label('12',.715,.615,.13,.6);label('New Best!',.715,.54,.047,.6)
card('Rewards',.5,.443,.54,.102,.3,'AtelierChip.png');card('Star',.35,.443,.12,.069,.4,'GoldStarIcon.png');label('Stars collected',.61,.465,.034,.6);label('3',.61,.427,.066,.6)
pill('Try Again',.5,.2875,.72,.105,'AtelierPlay.png',ink);pill('Home',.5,.1665,.5,.083,'AtelierCream.png',navy)
render('Atelier-Results-Review.jpg')
