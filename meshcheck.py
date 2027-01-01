import bpy,math
from pathlib import Path
src=Path(__file__).resolve().parent/'Fremen'/'crys'
def check():
    files=list(src.glob('*.mesh'))
    assert len(files)==45
    for f in files:
        bpy.ops.object.select_all(action='SELECT')
        bpy.ops.object.delete()
        getattr(bpy.ops,'import').kenshi_ogre_objects(filepath=str(f),import_animations=False,create_materials=False)
        objects=[o for o in bpy.context.scene.objects if o.type=='MESH']
        assert len(objects)==1
        m=objects[0].data
        assert m.uv_layers.active and len(m.polygons)>50 and all(math.isfinite(x) for v in m.vertices for x in v.co)
        assert all(math.isfinite(x) for t in m.uv_layers.active.data for x in t.uv)
        print(f.name,len(m.vertices),[tuple(round(x,3) for x in objects[0].bound_box[i]) for i in [0,6]])
    print('Passed',len(files),'mesh imports')
check()
