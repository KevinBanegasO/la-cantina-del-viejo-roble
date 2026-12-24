"""Corta cada personaje en piezas (cabeza, cuerpo, brazos, piernas...) y las junta en un atlas por personaje.
Lee los PNG de Resources/Art y escribe <id>.png + esqueletos.json (van a Resources/Rig) y llama.png (va a Resources/Art).
Las zonas y los pivotes de cada pieza estan en defs.py. Ver LEEME.md."""
import sys, os, heapq, json
from concurrent.futures import ProcessPoolExecutor
import numpy as np, cv2
from scipy import ndimage as ndi
from PIL import Image
from defs import D, ORDEN
if len(sys.argv)<3: raise SystemExit("uso: python cortar.py <CantinaRoble/Assets/Resources> <carpeta de salida>")
ART=sys.argv[1]+"/Art/"; OUT=sys.argv[2]+"/"
SUF={"f":"","l":"_lado","e":"_espalda"}
INK=np.array([26,14,20],float)

def disco(r): 
    y,x=np.ogrid[-r:r+1,-r:r+1]; return (x*x+y*y<=r*r+1)
def dil(m,r): return ndi.distance_transform_edt(~m)<=r if m.any() else m.copy()
def ero(m,r): return ndi.distance_transform_edt(m)>r

def inundar(lum, alpha, marks):
    """Etiqueta cada pixel desde las semillas; las lineas oscuras son la barrera, asi el corte cae en el contorno."""
    lab=marks.copy(); h,w=lum.shape; cost=np.where(alpha,255-lum,999).astype(int); q=[]; n=0
    ys,xs=np.nonzero(marks)
    for y,x in zip(ys,xs): q.append((0,n,y,x)); n+=1
    heapq.heapify(q)
    while q:
        c,_,y,x=heapq.heappop(q); l=lab[y,x]
        for dy,dx in ((1,0),(-1,0),(0,1),(0,-1)):
            a,b=y+dy,x+dx
            if 0<=a<h and 0<=b<w and alpha[a,b] and lab[a,b]==0:
                lab[a,b]=l; n+=1; heapq.heappush(q,(max(c,cost[a,b]),n,a,b))
    return lab

def rellenar(rgb, conocido, zona):
    """Color de los pixeles de 'zona' a partir de los conocidos mas cercanos, suavizado."""
    idx=ndi.distance_transform_edt(~conocido,return_distances=False,return_indices=True)
    near=rgb[idx[0],idx[1]]
    sua=cv2.GaussianBlur(near,(0,0),5); out=rgb.copy(); out[zona]=sua[zona]; return out

def vista(args):
    name,v=args; d=D[name][v]
    im=np.array(Image.open(ART+name+SUF[v]+".png").convert("RGBA")).astype(float)
    P=30; im=np.pad(im,((P,P),(P,P),(0,0))); h,w=im.shape[:2]
    rgb,al=im[...,:3],im[...,3]; opaco=al>40
    # Restos magenta del recorte: se tiñen de tinta
    mag=(rgb[...,0]>120)&(rgb[...,2]>120)&(rgb[...,1]<70)&dil(~opaco,6)&(name!="cliente_bruja"); rgb[mag]=INK
    lum=rgb@np.array([.3,.59,.11])
    names=list(d["p"].keys()); marks=np.zeros((h,w),np.int32); libre=np.ones((h,w),bool); union=np.zeros((h,w),bool)
    for i,n in enumerate(names):
        m=Image.new("L",(w,h)); from PIL import ImageDraw
        ImageDraw.Draw(m).polygon([(x+P,y+P) for x,y in d["p"][n]],fill=1); m=np.array(m).astype(bool)&libre; libre&=~m; union|=m
        dist=ndi.distance_transform_edt(m); marks[(dist>min(9,0.45*dist.max()))&opaco]=i+1
    B=len(names)+1
    dist=ndi.distance_transform_edt(~union&opaco|False); marks[(ndi.distance_transform_edt(~union)>9)&opaco]=B
    if not (marks==B).any(): raise SystemExit("sin cuerpo "+name+v)
    lab=inundar(lum,opaco,marks)
    tinta=(lum<62)&opaco&(marks==0); idx=ndi.distance_transform_edt(tinta|~opaco,return_distances=False,return_indices=True); lab[tinta]=lab[idx[0],idx[1]][tinta]
    M={n:lab==i+1 for i,n in enumerate(names)}; M["body"]=lab==B
    for n in M:                                                       # sin islas sueltas: van con el vecino
        cc,k=ndi.label(M[n])
        if k>1:
            sz=ndi.sum(M[n],cc,range(1,k+1)); 
            for j in range(k):
                if sz[j]<60 and sz[j]<sz.max(): 
                    isla=cc==j+1; M[n]&=~isla; vec=dil(isla,2)&~isla
                    best=max((q for q in M if q!=n),key=lambda q:(M[q]&vec).sum()); M[best]|=isla
    orden=d.get("orden") or [n for n in ORDEN[v] if n in M or n=="legF"]
    if d.get("atras"): orden=["armL","armR"]+[n for n in orden if n not in("armL","armR")]
    # El contorno compartido es de la pieza que queda delante
    osc=lum<70
    for i,n in enumerate(orden):
        if n not in M: continue
        for m2 in orden[:i]:
            if m2 in M: g=dil(M[n],3)&M[m2]&osc; M[m2]&=~g; M[n]|=g
    res={}
    for i,n in enumerate(orden):
        if n=="legF": continue
        m=M[n]; enc=np.zeros((h,w),bool)
        for q in orden[i+1:]:
            if q in M: enc|=M[q]
        R={"body":26,"legL":30,"legR":30,"legN":34}.get(n,16)
        junto=dil(enc,1)
        cab=M["head"]|M.get("pluma",M["head"])|M.get("cola",M["head"])
        esp=None
        if n=="body":
            zona=dil(m,R)&enc&cab
            if v=="l":                                                 # el torso sigue detras del brazo: se rellena entre lo que se ve a los lados y arriba y abajo
                solido=m|M["head"]|M.get("legN",m); br=M.get("arm",np.zeros((h,w),bool))
                izq=np.maximum.accumulate(m,1)&np.maximum.accumulate(m[:,::-1],1)[:,::-1]
                ver=np.maximum.accumulate(solido,0)&np.maximum.accumulate(m[::-1],0)[::-1]
                zona|=(dil(m,R)|((izq|ver)&br))&enc
            else:
                eje=int(d["pv"]["head"][0]+P); xs=np.clip(2*eje-np.arange(w),0,w-1); esp=ero(m,2)[:,xs]&enc; zona|=esp|(dil(m,11)&enc)
        elif n.startswith("arm"): zona=dil(m,7)&enc
        else: zona=dil(m,R)&enc
        if not n.startswith("leg"):
            liso=cv2.GaussianBlur((m|zona).astype(float),(0,0),4)>0.5; zona&=liso|dil(m,2)
        if n.startswith("leg"):                                       # la pierna solo crece hacia arriba, recta
            cols=np.nonzero(m.any(0))[0]; top=np.zeros((h,w),bool)
            ys0=np.nonzero(m.any(1))[0][0]
            a,b=cols[0]+7,cols[-1]-7
            if n=="legN": b=a+int((b-a)*0.72)
            top[ys0-R:ys0+18,a:b]=True; zona=top&enc
        conoc=m&~(dil(enc,6)&(osc|True)&dil(zona,7))
        oro=(rgb[...,0]>190)&(rgb[...,1]>120)&(rgb[...,1]<215)&(rgb[...,2]<110)&(rgb[...,0]-rgb[...,1]>25)
        if name not in("gato","jugador") and n not in("laud","pluma","cola") and (conoc&~dil(oro,3)&~osc).any(): conoc=conoc&~dil(oro,3)
        verde=(rgb[...,1]>110)&(rgb[...,0]<70)&(rgb[...,2]<70)          # restos del recorte original
        if (conoc&~dil(verde,2)&~osc).any(): conoc=conoc&~dil(verde,2)
        if (conoc&ero(opaco,3)&~osc).any(): conoc=conoc&ero(opaco,3)
        if not conoc.any(): conoc=m
        col=rellenar(rgb,conoc&~osc if (conoc&~osc).any() else conoc,zona|(m&dil(zona,5)&osc&dil(enc,4)))
        cost=m&dil(zona,3)&dil(enc,3)&osc&ero(m|zona,4); col[cost]=rellenar(rgb,conoc&~osc if (conoc&~osc).any() else conoc,cost)[cost]
        if esp is not None:                                           # el dibujo del otro lado, reflejado
            fl=rgb[:,xs]; uso=esp&zona&~ero(~esp,0)&~dil(m,1); col[uso]=fl[uso]
        tot=m|zona; a=np.where(m,al,0.0); a[zona]=255
        borde=zona&~ero(tot,3.6)&~(dil(enc&~zona&cab,2)&cab if n=="body" else np.zeros((h,w),bool)); col[borde]=INK
        sua=cv2.GaussianBlur(tot.astype(float),(0,0),0.8); a=np.where(tot&~m,np.minimum(a,np.clip(sua*2,0,1)*255),a)
        res[n]=np.dstack([col,a])
    if "legF" in orden and "legN" in res:
        f=res["legN"].copy(); f[...,:3]*=0.72; res["legF"]=f; d["pv"]["legF"]=d["pv"]["legN"]
    # Parpados: cerrado normal y cerrado contento
    if "ojos" in d:
        for modo in ("parpadeo","feliz"):
            Z=4; c=np.zeros((h*Z,w*Z,4),np.uint8)
            for (cx,cy,rx,ry) in d["ojos"]:
                x,y=cx+P,cy+P
                anillo=[(x+dx*(rx+4),y+dy*(ry+3)) for dx,dy in ((-1,.2),(1,.2),(0,1),(-.7,.7),(.7,.7))]
                piel=[rgb[int(min(h-1,yy)),int(min(w-1,xx))] for xx,yy in anillo]
                piel=[p for p in piel if p@np.array([.3,.59,.11])>120] or [np.array([250,190,130.])]
                k=np.median(np.array(piel),0)
                cv2.ellipse(c,(int(x*Z),int(y*Z)),(int((rx+3)*Z),int((ry+2.5)*Z)),0,0,360,(*[int(t) for t in k],255),-1,cv2.LINE_AA)
                if modo=="parpadeo": cv2.ellipse(c,(int(x*Z),int((y-1)*Z)),(int(rx*Z),int(ry*.5*Z)),0,15,165,(*[int(t) for t in INK],255),int(3.2*Z),cv2.LINE_AA)
                else: cv2.ellipse(c,(int(x*Z),int((y+4)*Z)),(int(rx*Z),int(ry*.75*Z)),0,195,345,(*[int(t) for t in INK],255),int(3.4*Z),cv2.LINE_AA)
            c=cv2.resize(c,(w,h),interpolation=cv2.INTER_AREA).astype(float); blando=cv2.GaussianBlur(c[...,3],(0,0),1.6); c[...,3]=np.where(c[...,:3]@np.array([.3,.59,.11])<90,c[...,3],np.minimum(blando*1.35,255)); vac=c[...,3]>0; ix=ndi.distance_transform_edt(cv2.erode((vac).astype(np.uint8),np.ones((3,3)))==0,return_distances=False,return_indices=True); c[...,:3]=c[...,:3][ix[0],ix[1]]
            c[...,3]=np.where(M["head"],c[...,3],0)
            res[modo]=c; d["pv"][modo]=d["pv"]["head"]
        orden=[x for n in orden for x in ((n,"parpadeo","feliz") if n=="head" else (n,))]
    # Recorte
    parts=[]
    for z,n in enumerate(orden):
        q=res[n]; ys,xs=np.nonzero(q[...,3]>3)
        if len(ys)==0: continue
        y0,y1,x0,x1=max(ys.min()-1,0),min(ys.max()+2,h),max(xs.min()-1,0),min(xs.max()+2,w)
        # los pixeles transparentes heredan color para que no salga halo al reducir
        cr=q[y0:y1,x0:x1].copy(); op=cr[...,3]>3; idx=ndi.distance_transform_edt(~op,return_distances=False,return_indices=True); cr[...,:3]=cr[...,:3][idx[0],idx[1]]
        pv=d["pv"].get(n,(w/2-P,d["pv"].get("legL",d["pv"].get("legN",(0,h-2*P-8)))[1]))
        parts.append((n,cr.clip(0,255).astype(np.uint8),(x0-P,y0-P),pv))
    return name,v,(w-2*P,h-2*P),parts

if __name__=="__main__":
    os.makedirs(OUT,exist_ok=True)
    jobs=[(n,v) for n in D for v in "fle" if v in D[n]]
    with ProcessPoolExecutor(6) as ex: R=list(ex.map(vista,jobs))
    rig={"personajes":[]}
    for name in D:
        items=[(v,z,p) for (n,v,sz,ps) in R if n==name for z,p in enumerate(ps)]
        # Atlas por estantes, de mas alta a mas baja
        W=1024; x=y=8; fila=0; pos={}
        for v,z,p in sorted(items,key=lambda t:-t[2][1].shape[0]):
            ph,pw=p[1].shape[:2]
            if x+pw+8>W: x=8; y+=fila+8; fila=0
            pos[(v,z)]=(x,y); x+=pw+8; fila=max(fila,ph)
        H=(y+fila+8+3)//4*4; atlas=np.zeros((H,W,4),np.uint8)
        per={"id":name,"vistas":[]}
        for (n,v,sz,ps) in R:
            if n!=name: continue
            vis={"v":v,"w":sz[0],"h":sz[1],"piezas":[]}
            for z,p in enumerate(ps):
                X,Y=pos[(v,z)]; ph,pw=p[1].shape[:2]; atlas[Y:Y+ph,X:X+pw]=p[1]
                vis["piezas"].append({"n":p[0],"x":X,"y":H-Y-ph,"w":pw,"h":ph,"ox":p[2][0],"oy":p[2][1],"px":p[3][0],"py":p[3][1]})
            per["vistas"].append(vis)
        Image.fromarray(atlas).save(OUT+name+".png",optimize=True); rig["personajes"].append(per); print(name,W,H)
    # Llama de la chimenea, suelta para poder animarla
    ch=np.array(Image.open(ART+"chimenea.png").convert("RGBA")).astype(float); from PIL import ImageDraw
    m=Image.new("L",(ch.shape[1],ch.shape[0])); ImageDraw.Draw(m).polygon([(132,212),(126,188),(132,162),(150,158),(158,140),(175,126),(192,143),(202,158),(218,162),(222,190),(212,212)],fill=255); m=np.array(m)>0
    fu=m&(ch[...,0]>205)&(ch[...,1]>85); fu=ndi.binary_fill_holes(ndi.binary_opening(fu,iterations=1)); a=cv2.GaussianBlur(fu.astype(float),(0,0),1.6)*255; ch[...,3]=a; ys,xs=np.nonzero(a>4)
    print("llama",xs.min(),ys.min(),xs.max(),ys.max()); Image.fromarray(ch[ys.min():ys.max()+1,xs.min():xs.max()+1].astype(np.uint8)).save(OUT+"llama.png")
    json.dump(rig,open(OUT+"esqueletos.json","w"),separators=(",",":"),default=int)
