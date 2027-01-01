"""Generate original Crysknife assets. Run in Blender 5.3 with Lucius Kenshi IO enabled."""
import bpy,sys,os,math,json,random,struct
from pathlib import Path
import numpy as np
from mathutils import Quaternion
root=Path(__file__).resolve().parent
sys.path.insert(0,str(root))
from studio import reset,view,mat,proof
out=root/'Fremen'/'crys'
out.mkdir(parents=True,exist_ok=True)
grades=json.loads((root/'grades.json').read_text())
def dds(name,a):
    # BGRA8 plus a complete mip chain. Specular intensity in the alpha channel.
    h,w=a.shape[:2]
    levels=int(math.log2(max(h,w)))+1
    head=[124,0x2100f,h,w,w*4,0,levels]+[0]*11+[32,65,0,32,0xff0000,0xff00,0xff,0xff000000,0x401008,0,0,0,0]
    with open(out/name,'wb') as f:
        f.write(b'DDS '+struct.pack('<31I',*head))
        for _ in range(levels):
            h,w=a.shape[:2]
            f.write(a[:,:,[2,1,0,3]].astype('uint8').tobytes())
            if w>1:a=(a[:,::2]+a[:,1::2])*.5
            if h>1:a=(a[::2]+a[1::2])*.5
def texture(i):
    # upper 45% tooth, second strip leather, third ferrules, bottom scabbard
    rng=np.random.default_rng(166+i)
    H,W=512,1024
    y,x=np.mgrid[0:H,0:W].astype('f')
    y=1-y/H;x/=W
    def noise(u,v):
        a=rng.standard_normal((v+2,u+2)).astype('f')
        px=x*u;py=y*v;j=py.astype(int);k=px.astype(int)
        fx=px-k;fy=py-j
        return ((a[j,k]*(1-fx)+a[j,k+1]*fx)*(1-fy)+(a[j+1,k]*(1-fx)+a[j+1,k+1]*fx)*fy)
    def mix(a,b,t):return a+(np.array(b)-np.array(a))*np.clip(t,0,1)[...,None]
    q=i/14;d=1-q
    grain=noise(900,490);cloud=noise(11,7)*.53+noise(37,13)*.38+noise(77,42)*.29+grain*.14
    tooth=noise(11,246)+noise(33,389)*.43
    t=(y-.76)/.186; u=(x-.025)/.95
    ivory=mix([121,94,63],[237,226,194],q**.8)+((14*cloud+10*tooth+grain*5)*(.5+d)+t*7)[...,None]
    base=np.clip((.31-u+.032*cloud)*4.5,0,1)
    ivory=mix(ivory,np.array([78,97,90])+cloud[...,None]*18,base*(.32+.54*q))
    edge=np.clip((abs(t)-.69)*5,0,1)
    ivory=mix(ivory,[255,246,215],edge*(.23+q*.22))
    rust=np.clip((cloud+.28*noise(130,100)+.28*grain+1.35*d-1.11)*2.1,0,1)*d
    ivory=mix(ivory,np.array([84,40,19])+cloud[...,None]*16,rust*.93)
    # Interlocking incised arcs, transverse lines and a row of inset pins.
    def stroke(v,width):return np.clip((width-abs(v))*93+0.45,0,1)
    a=1.3*(u-.075)*7
    tracery=np.zeros_like(t)
    for sign in (-1,1):
        for off in [0,.088]:
            cur=.85-1.24*a+.41*a*a+off
            tracery=np.maximum(tracery,stroke(t*sign-cur,.016)*(a>-.5)*(a<1.38))
        tracery=np.maximum(tracery,stroke(a+.17-.28*t*t,.022)*(abs(t)<.94))
    tracery=np.maximum(tracery,stroke(t,.016)*(a>.95)*(a<2.32))
    for j in range(5):tracery=np.maximum(tracery,stroke(np.hypot((a-1.5-j*.19)*1.3,t),.078-j*.009))
    ivory=mix(ivory,[42,35,27],tracery*(.12+.83*q))
    for j in range(int(45*d**1.5)):
        p=rng.random();k=rng.choice([-1,1]);h=rng.uniform(.36,1)
        crack=stroke((u-p)*9+.26*t+.075*np.sin(10*t+p*40),rng.uniform(.004,.033))*(t*k>h)
        ivory=mix(ivory,[38,28,21],crack*.82)
    leather=np.array([61,35,24])+np.expand_dims(13*cloud+7*grain+8*tooth+9*d,-1)
    wrap=(x*9.5+2.6*y+.04*cloud)%1
    leather=mix(leather,[15,10,7],(wrap<.095)*.85)
    leather=mix(leather,[160,113,68],(wrap>.93)*.4)
    gold=mix([88,61,44],[200,166,108],q)+((20*cloud+grain*13)*(1.2-q*.58))[...,None]
    gold=mix(gold,[54,76,69],rust)
    if i>=11:gold=mix(gold,[226,223,204],(i-10)*.17)
    case=np.array([61,49,41])+np.expand_dims(15*cloud+5*grain+6*tooth,-1)
    case=mix(case,[167,119,63],stroke(np.abs(y-.095)-.055,.0018)*.83)
    col=np.where((y>.54)[...,None],ivory,np.where((y>.35)[...,None],leather,np.where((y>.19)[...,None],gold,case)))
    spec=np.where(y>.54,43+q*93+edge*41,np.where((y<.35)&(y>.19),170,24))
    raw=np.dstack((col,spec)).clip(1,255).astype('f')
    dds(f'g{i:02}.dds',raw)
    return out/f'g{i:02}.dds'
def geometry(i,part):
    # Rigid Ogre weapon axis +Y corresponds to Blender +Z. Sword pivot is in the palm.
    q=i/14; d=1-q; rand=random.Random(1310+i)
    vv=[];ff=[];uv=[]
    offset=.45 if part!='bare' else 0
    def face(ids,coords):
        ff.append(ids);uv.append(coords)
    def tube(profile,kind,N=12,twist=0):
        rings=[];maps=[]
        for z,rx,ry,c in profile:
            ring=[];tex=[]
            if kind=='tooth':
                section=[(1,0),(.62,.67),(.14,.94),(.04,1),(-.04,1),(-.14,.94),(-.62,.67),(-1,0),(-.62,-.67),(-.14,-.94),(-.04,-1),(.04,-1),(.14,-.94),(.62,-.67)]
            else:section=[(math.cos(2*math.pi*j/N),math.sin(2*math.pi*j/N)) for j in range(N)]
            for j,(xx,yy) in enumerate(section):
                a=z+twist*yy
                x=offset+xx*rx; y=c+ry*yy
                ring.append(len(vv));vv.append((x,y,a))
                if kind=='tooth':p=(.025+.95*(z-.82)/8.1,.76+yy*.186+xx*.002)
                elif kind=='leather':p=(.08+.78*(a+2.25)/3.2,.445+.068*yy+.003*xx)
                elif kind=='brass':p=(.08+.82*((a-profile[0][0]+abs(twist))/(profile[-1][0]-profile[0][0]+.001+2*abs(twist))),.27+.057*yy+.003*xx)
                else:p=(.04+.9*(a-.7)/8.8,.095+.077*yy+.002*xx)
                tex.append(p)
            rings.append(ring);maps.append(tex)
        n=len(rings[0])
        for h in range(len(rings)-1):
            for j in range(n):
                b=(j+1)%n
                face([rings[h][j],rings[h][b],rings[h+1][b],rings[h+1][j]],[maps[h][j],maps[h][b],maps[h+1][b],maps[h+1][j]])
        for h in (0,-1):
            ids=rings[h].copy();coords=[(maps[h][j][0]+.009*section[j][0],maps[h][j][1]) for j in range(n)]
            face(ids if h else ids[::-1],coords if h else coords[::-1])
    if part!='sheath':
        tube([(-2.2,.18,.27,.04),(-1.88,.18,.245,.016),(-1.1,.18,.245,-.015),(-.26,.19,.257,-.018),(.54,.215,.305,0),(.76,.205,.28,0)],'leather')
        tube([(-2.34,.172,.31,.05),(-2.3,.226,.36,.05),(-2.23,.225,.36,.05),(-2.16,.218,.314,.03),(-1.99,.186,.266,.02)],'brass',16,.041)
        tube([(.42,.212,.31,0),(.48,.239,.34,0),(.78,.263,.405,0),(.86,.274,.427,0),(.91,.253,.401,0)],'brass',20)
        for z in [-2.235,.76,.875]+([-.98,-.895] if i in (4,5,6,7) else []):
            r=.226 if z< -2 else (.265 if z>0 else .19)
            w=.349 if z< -2 else (.41 if z>0 else .26)
            tube([(z-.018,r,w,0),(z,r+.018,w+.022,0),(z+.018,r,w,0)],'brass',16)
        for j in range(8):
            z=-1.85+.28*j
            if i<6 and j%4==0: continue
            r=.189+.02*(j/7)**3; w=.25+.044*(j/7)**3
            tube([(z-.026,r,w,0),(z,r+.009,w+.009,0),(z+.032,r,w,0)],'leather',12,.085)
    def curve(t):return .044*math.sin(math.pi*t)-.5*t**2.5
    def width(t):return .38*(1-.18*t-.82*t**3.8)
    if part=='bare':
        chips=[(rand.uniform(.07,.96),rand.uniform(.012,.036),rand.uniform(.08,.38),rand.choice([-1,1])) for _ in range(round(22*d**1.6))]
        knots=sorted(set([j/25 for j in range(26)]+[p+o*h for p,h,l,s in chips for o in (-1,0,1)]))
        profile=[]
        for t in knots:
            notches=[sum(max(0,1-abs(t-p)/h)*l for p,h,l,s in chips if s==k) for k in (-1,1)]
            a,b=[max(.021,width(t)*(1-min(.6,v)*d)*(1+.054*d*rand.uniform(-1,1))) for v in notches]
            profile.append((.83+8.08*t*(1-.044*d*d),.11*(1-.74*t**2),.5*(a+b),curve(t)+(b-a)*.5))
        tube(profile,'tooth')
    else:
        def sc(t):return (.92+8.24*t,.16-.055*t*t,width(t)+.112,curve(t))
        tube([sc(j/20) for j in range(21)],'case',16)
        for t,h in [(0,.036),(.047,.008),(.18,.014),(.21,.012),(.85,.012),(.937,.066)]+([(.5,.008),(.516,.008)] if i>=8 else []):
            profile=[]
            for j,b in [(0,.012),(.12,.032),(.87,.032),(1,.012)]:
                z,r,w,c=sc(t+h*j);profile.append((z,r+b,w+b,c))
            tube(profile,'brass',16)
    mesh=bpy.data.meshes.new(f'Crysknife_{i:02}_{part}')
    mesh.from_pydata(vv,[],ff);mesh.update()
    lay=mesh.uv_layers.new(name='UVMap')
    for f,tex in zip(mesh.polygons,uv):
        f.use_smooth=len(f.vertices)==4 and part!='bare'
        for l,p in zip(f.loop_indices,tex):lay.data[l].uv=p
    import bmesh
    bm=bmesh.new();bm.from_mesh(mesh)
    bmesh.ops.triangulate(bm,faces=list(bm.faces));bm.to_mesh(mesh);bm.free()
    ob=bpy.data.objects.new(mesh.name,mesh);bpy.context.collection.objects.link(ob)
    return ob
def generate():
    reset()
    dds('tooth_n.dds',np.tile(np.array([128,128,255,128],dtype='f'),(16,16,1)))
    for i,(_,name,_) in enumerate(grades):
        tex=texture(i)
        m=mat('Water_'+str(i),tex=tex,rough=.44,metal=.12)
        for part in ('bare','sheathed','sheath'):
            ob=geometry(i,part);ob.data.materials.append(m)
            bpy.ops.object.select_all(action='DESELECT')
            ob.select_set(True);bpy.context.view_layer.objects.active=ob
            file=out/f'g{i:02}_{part}.mesh'
            result=bpy.ops.export.kenshi_ogre_objects(filepath=str(file),export_skeleton=False,tangent_format='TANGENT_4',export_colour=False,export_poses=False,apply_transform=False,mesh_optimize=True)
            assert result=={'FINISHED'} and file.stat().st_size>500
            ob.name=f'{name} - {part}'
            ob.hide_render=part!='bare'
            ob.location=(-3.29,0,8.75-1.25*i)
            ob.rotation_mode='QUATERNION'
            ob.rotation_quaternion=Quaternion((1,0,0),1.31) @ Quaternion((0,1,0),math.pi/2)
            ob.hide_set(ob.hide_render)
    bpy.ops.object.select_all(action='DESELECT')
    bpy.ops.file.pack_all()
    bpy.ops.wm.save_as_mainfile(filepath=str(root/'Crysknives.blend'),compress=True)
    view(proof/'Grades.png',(0,-50,0),(0,0,0),19.6,1170,1800,5,exposure=.25)
    for o in bpy.data.objects:
        if o.type in ('LIGHT','CAMERA'):bpy.data.objects.remove(o,do_unlink=True);continue
        if o.type!='MESH':continue
        show=o.name in ['Meitou - bare','Meitou - sheath']
        o.hide_render=not show
        if show:
            o.hide_set(False);o.location.z=1.04 if o.name.endswith('bare') else -1.32
    view(proof/'Meitou.png',(0,-50,2),(0,0,0),12.65,1800,600,12,exposure=.3)
if __name__=='__main__':generate()

