import numpy as np, struct,json
from pathlib import Path
lines=Path('canonical.obj').read_text().splitlines()
V=np.array([list(map(float,x.split()[1:])) for x in lines if x.startswith('v ')])
t=np.array([list(map(float,x.split()[1:])) for x in lines if x.startswith('vt ')])
F=np.array([[list(map(int,o.split('/'))) for o in x.split()[1:]] for x in lines if x.startswith("f ")])-1
uv=np.zeros((len(V),2))
uv[F[:,:,0]]=t[F[:,:,1]]
faces=F[:,[0,2,1],0]
D=json.load(open("vertices.json"))
mirror=np.argmin(((V[:,None]-V[None,:]*[-1,1,1])**2).sum(axis=2),axis=1)
rim=[10,338,297,332,284,251,389,356,454,323,361,288,397,365,379,378,400,377,152,148,176,149,150,136,172,58,132,93,234,127,162,21,54,103,67,109]
def out(data,dtype='<f4'):file.write(np.array(data,dtype=dtype).tobytes())
def i(data): out(data,'<i4')
Path('../Generado/Editor').mkdir(parents=True,exist_ok=True)
with open('../Generado/Editor/Caras.bytes','wb') as file:
 i(468);i(len(faces)*3);i(faces);out(uv*.945+.0275)
 for j in range(18):
  if j==12:
   path='Alejandro_Gisbert/Referencias/formacion.jpeg'
   s=np.array([.46,.359])+V[:,:2]*[.01135,-.01465]
   s[:,0]+=.0013*V[:,1]-.0018*(V[:,2]-3)
   s[:,1]+=V[:,0]*.0017
   Y=V; side=0
  else:
   dat=D[str(j)+('avatar' if j==6 else 'foto')];path=dat['path']
   A=np.array(dat['points'])
   s=A[:,:2]/dat['size']
   X=(A-A.mean(0))*[1,-1,-1]
   u,z,r=np.linalg.svd(X.T@(V-V.mean(0)))
   rot=u@r; side=rot[0,2]
   aligned=X@rot*np.sum(z)/(X*X).sum()+V.mean(0)
   centered=(aligned+aligned[mirror]*[-1,1,1])*.5
   Y=V+np.clip((centered-V)*[.58,.48,.41],-.55,.55)
  q=Y*[-.01078,.0105,.0104]+[0,-.013,.044]
  # Retain identity, reduce projection of occluded or foreshortened sides.
  s[:,1]=1-s[:,1]
  strength=np.clip((abs(side)-.15)*3.1,0,1)
  if j in [7,13]:side=-1;strength=1
  if j==0:strength=0
  m=np.clip(np.sign(side)*V[:,0]*.54,0,1)*strength
  if j not in [7,13]:m*=np.clip((np.abs(V[:,0])-1.2)/2.3,0,1)
  if j==8:m=np.clip(V[:,0]*1.3,0,1)
  if j==13:
   m=np.clip(.5-V[:,0]*1.3,0,1)
   # The foreground hand covers part of the mouth. Source the chin from the clear side.
   s[:,0]+=np.clip((-V[:,1]-2)/2,0,1)*np.clip(1-abs(V[:,0])/5,0,1)*.014
  if j==5:
   mask=np.clip((.7-V[:,1])/1.3,0,1)
   q[:,2]=q[:,2]*(1-mask)+mask*(.112-np.abs(q[:,0])**1.5*1.98+.24*q[:,1])
  if j==16:s[:,1]=np.maximum(s[:,1],.005)
  if j==6:s[rim,1]=np.maximum(s[rim,1],.258)
  # Positions, camera-space correspondence to both sides, blending and seam.
  rimfade=np.zeros(len(V));rimfade[rim]=.51
  path=path.encode();i(len(path));file.write(path)
  out(np.c_[q,s,s[mirror],m,rimfade])
