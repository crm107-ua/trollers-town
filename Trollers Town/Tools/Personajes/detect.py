import os,json,sys
from pathlib import Path
import cv2,numpy as np,mediapipe as mp
base=Path(__file__).resolve().parents[3] / 'PERSONAJES'
order=[1,3,5,0,2,4,6,7,8,9,10,11,12,13,14,15,16,17]
chars=[json.loads((base/'Personajes.json').read_text())[i] for i in order]
# Candidate on each card. Coordinates normalised to the original photograph.
centres=[(.52,.46),(.48,.38),(.45,.4),(.50,.29),(.46,.33),(.47,.3),(.48,.33),(.15,.43),(.52,.38),(.48,.45),(.49,.19),(.52,.32),(.47,.35),(.54,.28),(.83,.43),(.71,.55),(.68,.68),(.48,.5)]
widths=[.66,.47,.27,.39,.2,.56,.47,.55,.49,.5,.21,.26,.21,.12,.38,.54,.56,.76]
override={6:(.47,.60,.21)}
def detect():
  result={}
  with mp.solutions.face_mesh.FaceMesh(static_image_mode=True,max_num_faces=4,refine_landmarks=True,min_detection_confidence=.28) as pred:
   for j,who in enumerate(chars):
    for desc in (['avatar'] if j==6 else ['foto']):
     if not who.get(desc) or not (base/who[desc]).is_file(): continue
     path=base/who[desc]
     img=cv2.imread(str(path))
     h,w,_=img.shape
     x,y=centres[j];fw=widths[j]
     if desc=='avatar':x,y,fw=override.get(j,(.5,.51,.5))
     candidates=[]
     for size in (2.,1.45,3.,5.,12.):
       r=fw*w*size/2
       x0,y0=max(0,int(x*w-r)),max(0,int(y*h-r))
       x1,y1=min(w,int(x*w+r)),min(h,int(y*h+r))
       detection=pred.process(cv2.cvtColor(img[y0:y1,x0:x1],cv2.COLOR_BGR2RGB))
       for face in detection.multi_face_landmarks or []:
        v=np.array([(lm.x*(x1-x0)+x0,lm.y*(y1-y0)+y0,lm.z*(x1-x0)) for lm in face.landmark])[:468,:]
        center=v.mean(axis=0)[:2]/(w,h)
        dist=np.linalg.norm(center-(x,y))/fw
        candidates.append((dist,v))
       if candidates and min(o[0] for o in candidates)<.22:break
       if (x1-x0)==w and (y1-y0)==h:break
     label=str(j)+desc
     if candidates:
      d,v=min(candidates,key=lambda it:it[0])
      result[label]=dict(path=who[desc],size=(w,h),points=v.tolist())
      print(label, np.round(v.mean(axis=0)[:2]/(w,h),3), 'dist %.2f'%d,'size',np.round(np.ptp(v,axis=0)).astype(int),flush=True)
     else:print(label,'NO',flush=True)
  Path('vertices.json').write_text(json.dumps(result))
if __name__=='__main__': detect()
