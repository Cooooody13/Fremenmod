"""Blender 5.3 / Lucius. Product views from locally installed models only."""
import bpy, math, sys, os, numpy as np
from mathutils import Vector
from pathlib import Path
here=Path(__file__).resolve().parent
proof=here/'Gallery'
proof.mkdir(exist_ok=True)
def reset():
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete()
    for db in (bpy.data.materials,bpy.data.meshes,bpy.data.lights,bpy.data.cameras):
        for d in list(db):
            if not d.users: db.remove(d)
def mat(name,tex=None,color=(.1,.1,.1),rough=.6,metal=0):
    m=bpy.data.materials.new(name)
    m.use_nodes=True
    nd=m.node_tree.nodes
    bs=nd.get("Principled BSDF")
    bs.inputs['Base Color'].default_value=(*color,1)
    bs.inputs['Roughness'].default_value=rough
    bs.inputs['Metallic'].default_value=metal
    if tex:
        t=nd.new('ShaderNodeTexImage')
        t.image=bpy.data.images.load(str(tex),check_existing=True)
        t.image.alpha_mode='NONE'
        m.node_tree.links.new(t.outputs['Color'],bs.inputs['Base Color'])
    return m
def orient(obj,aim):
    obj.rotation_euler=(Vector(aim)-obj.location).to_track_quat('-Z','Y').to_euler()
def view(dest,eye,aim,scale,width,height,samples=6,tint=(.033,.042,.049),exposure=0):
    scene=bpy.context.scene
    scene.render.engine='CYCLES'
    scene.cycles.device='CPU'
    scene.cycles.samples=samples
    scene.cycles.max_bounces=3
    scene.cycles.use_denoising=True
    scene.view_settings.view_transform='AgX'
    scene.view_settings.look='AgX - Medium High Contrast'
    scene.view_settings.exposure=exposure
    sc=scene.render
    sc.resolution_x=width; sc.resolution_y=height; sc.resolution_percentage=100
    sc.image_settings.file_format='PNG';sc.image_settings.color_mode='RGB'
    sc.filepath=str(dest)
    w=scene.world
    w.use_nodes=True
    w.node_tree.nodes.get('Background').inputs[0].default_value=(*tint,1)
    w.node_tree.nodes.get('Background').inputs[1].default_value=1
    bpy.ops.object.camera_add(location=eye)
    cam=bpy.context.object
    orient(cam,aim);cam.data.type='ORTHO';cam.data.ortho_scale=scale
    scene.camera=cam
    for pos,power,size,col in [((-8,-14,18),4200,11,(1,.89,.73)),((10,-8,6),2000,9,(.71,.85,1)),((2,9,10),4100,7,(1,.79,.51))]:
        bpy.ops.object.light_add(type='AREA',location=Vector(aim)+Vector(pos))
        o=bpy.context.object;o.data.energy=power;o.data.shape='DISK';o.data.size=size;o.data.color=col
        orient(o,aim)
    bpy.ops.render.render(write_still=True)
def localmesh(path,texture,rot=(0,0,0),pos=(0,0,0)):
    bpy.ops.object.select_all(action='DESELECT')
    before=set(bpy.data.objects)
    getattr(bpy.ops,'import').kenshi_ogre_objects(filepath=str(path),import_animations=False,create_materials=False)
    obs=[o for o in bpy.data.objects if o not in before and o.type=='MESH']
    assert obs,path
    m=mat(path.stem,tex=texture)
    for o in obs:
        o.data.materials.clear();o.data.materials.append(m)
        o.rotation_euler=rot;o.location=pos
    return obs
def rust():
    root=Path(sys.argv[-1])
    rt,rb,rw=[root/k for k in ['3863428729','3863429085','3866246468']]
    reset()
    for i,angle in enumerate([.40,-.43]):
        for n in ('sandhaut','robbhose','sandrohr' if i else 'staubschleier'):
            base=rt if n=='staubschleier' else rb
            tex='wander' if base==rt else 'dune'
            localmesh(base/'meshes'/('rnt_'+n+'.mesh'),base/'textures'/('rnt_'+tex+'_D.dds'),(0,0,angle),(-4.3+8.6*i,0,0))
    view(proof/'Rust-and-Thread.png',(0,-50,12),(0,0,11.3),23.5,1100,1180,7,exposure=.65)
    reset()
    for i,(name,tex) in enumerate([('sand_ninjablade','sand_1'),('sand_guardless','sand_3'),('oni','oni'),('ab_toothpick_sand','ab_sand')]):
        for tail in (['','_loaded'] if i==3 else ['_bare','_sheath']):
            path=rw/'meshes'/('rnt_w_'+name+tail+'.mesh')
            obs=localmesh(path,rw/'textures'/('rnt_w_'+tex+'_D.dds'),(0,math.pi/2,0))
            bpy.context.view_layer.update()
            for o in obs:
                o.rotation_euler=(0,math.pi/2,0)
                o.rotation_mode='QUATERNION'
                from mathutils import Quaternion
                o.rotation_quaternion=Quaternion((1,0,0),-.35 if i==3 else 1.28) @ o.rotation_quaternion
            bpy.context.view_layer.update()
            coords=[o.matrix_world @ Vector(p) for o in obs for p in o.bound_box]
            center=Vector([(max(v[j] for v in coords)+min(v[j] for v in coords))/2 for j in range(3)])
            if i==3 and tail=='':bowcenter=center
            for o in obs:
                o.location=Vector((0,0,6-i*2.35-(.90 if tail=='_sheath' else 0) if i<3 else -4.4))-(center if i<3 else bowcenter)
    view(proof/'Rust-weapons.png',(0,-50,.2),(0,0,0),20,1400,1030,6,exposure=.7)
if __name__=='__main__': rust()
