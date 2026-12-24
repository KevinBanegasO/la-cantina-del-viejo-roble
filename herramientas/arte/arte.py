"""Dibuja el arte de codigo del juego (fondos, marcos, iconos y efectos) en el estilo de los personajes: contorno grueso, color vivo y remates dorados.
Uso: python arte.py <carpeta Assets/Resources> <carpeta de salida>"""
import sys, os, random, math, subprocess, tempfile
from concurrent.futures import ThreadPoolExecutor
from PIL import Image, ImageDraw
import numpy as np
RES, OUT = os.path.abspath(sys.argv[1]).replace("\\", "/"), os.path.abspath(sys.argv[2]).replace("\\", "/")
INK="#2b140b"; GOLD="#e9a93a"; GOLD_D="#a86a17"; GOLD_L="#ffdf7a"; CREAM="#f8e7c1"
EDGE=[p for p in ("C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe","C:/Program Files/Google/Chrome/Application/chrome.exe") if os.path.exists(p)][0]
LEAF=["#4f8f3a","#3f7a33","#67a845","#2f6530","#7dbb4e"]
FLAG=["#7b3f9d","#2f7d4a","#c8342b","#2c4a86","#e9a93a"]

def shadow(cx,cy,rx,ry,o=.34): return f'<ellipse cx="{cx}" cy="{cy}" rx="{rx}" ry="{ry}" fill="#1a0a12" opacity="{o}"/>'
def lantern(x,y,s=1): return f'''<g transform="translate({x} {y}) scale({s})"><path d="M0-30V-12" stroke="{INK}" stroke-width="3"/><path d="M-10-9Q0-22 10-9Z" fill="{GOLD_D}" stroke="{INK}" stroke-width="2.6"/><path d="M-5-13Q0-18 4-14" stroke="{GOLD_L}" stroke-width="1.6" fill="none"/>
<rect x="-9" y="-9" width="18" height="20" rx="4" fill="#ffcf52" stroke="{INK}" stroke-width="2.6"/><ellipse cx="0" cy="2" rx="4.6" ry="7" fill="#fff8d8"/><path d="M-4-9V10M4-9V10" stroke="{INK}" stroke-width="1.3" opacity=".5"/><rect x="-11" y="9" width="22" height="6" rx="2.5" fill="{GOLD}" stroke="{INK}" stroke-width="2.6"/></g>'''
def bunting(x0,x1,y,sag,n,k=1,o=0):
    s=f'<path d="M{x0} {y}Q{(x0+x1)/2} {y+sag*2} {x1} {y}" fill="none" stroke="{INK}" stroke-width="{2.2*k}"/>'
    for i in range(n):
        t=(i+.5)/n; x=x0+(x1-x0)*t; yy=y+sag*4*t*(1-t); a=8*k
        s+=f'<path d="M{x-a:.1f} {yy:.1f}h{2*a}l{-a} {17*k}z" fill="{FLAG[(i+o)%5]}" stroke="{INK}" stroke-width="{2.2*k}" stroke-linejoin="round"/><path d="M{x-a*.5:.1f} {yy+3*k:.1f}h{a*.9}" stroke="#fff" stroke-width="{1.5*k}" opacity=".35" stroke-linecap="round"/>'
    return s
def floor(x0,y0,x1,y1,ph,tones,line,hi,lo,wmin=150,wmax=270):
    s,y=f'<rect x="{x0}" y="{y0}" width="{x1-x0}" height="{y1-y0}" fill="{tones[0]}"/>',y0
    while y<y1:
        x=x0-random.randint(20,160)
        while x<x1:
            w=random.randint(wmin,wmax); c=random.choice(tones)
            s+=f'<rect x="{x}" y="{y}" width="{w}" height="{ph}" rx="5" fill="{c}" stroke="{line}" stroke-width="2.6"/><path d="M{x+8} {y+5}H{x+w-10}" stroke="{hi}" stroke-width="2.2" stroke-linecap="round" opacity=".5"/><path d="M{x+8} {y+ph-5}H{x+w-10}" stroke="{lo}" stroke-width="2.6" stroke-linecap="round" opacity=".5"/>'
            for _ in range(random.randint(1,2)):
                gx=x+random.randint(18,max(19,w-76)); gy=y+random.randint(12,ph-12)
                s+=f'<path d="M{gx} {gy}q14-5 28 0t{random.randint(18,34)} 0" stroke="{lo}" stroke-width="1.8" fill="none" stroke-linecap="round" opacity=".6"/>'
            if random.random()<.16: kx=x+random.randint(30,w-30); s+=f'<ellipse cx="{kx}" cy="{y+ph/2}" rx="7" ry="4" fill="none" stroke="{lo}" stroke-width="1.8" opacity=".75"/><ellipse cx="{kx}" cy="{y+ph/2}" rx="2.6" ry="1.5" fill="{lo}"/>'
            for nx in(x+7,x+w-7): s+=f'<circle cx="{nx}" cy="{y+ph/2}" r="1.9" fill="{line}"/><circle cx="{nx-.5}" cy="{y+ph/2-.6}" r=".7" fill="{hi}"/>'
            x+=w
        y+=ph
    return s
def rug(cx,cy,rx,ry,c,c2,n=44,k=1):
    fr="".join(f'<path d="M{cx+math.cos(a)*rx:.1f} {cy+math.sin(a)*ry:.1f}L{cx+math.cos(a)*(rx+7*k):.1f} {cy+math.sin(a)*(ry+6*k):.1f}" stroke="{INK}" stroke-width="{4.6*k}" stroke-linecap="round"/><path d="M{cx+math.cos(a)*rx:.1f} {cy+math.sin(a)*ry:.1f}L{cx+math.cos(a)*(rx+6*k):.1f} {cy+math.sin(a)*(ry+5*k):.1f}" stroke="{GOLD_L}" stroke-width="{2.4*k}" stroke-linecap="round"/>' for a in[i*2*math.pi/n for i in range(n)])
    dots="".join(f'<path transform="translate({cx+math.cos(a)*(rx-16*k):.1f} {cy+math.sin(a)*(ry-13.5*k):.1f}) scale({k})" d="M0-4L4 0L0 4L-4 0Z" fill="{GOLD}"/>' for a in[i*2*math.pi/16 for i in range(16)])
    return f'''<ellipse cx="{cx}" cy="{cy+5*k}" rx="{rx+5*k}" ry="{ry+4*k}" fill="#1a0a12" opacity=".3"/>{fr}<ellipse cx="{cx}" cy="{cy}" rx="{rx}" ry="{ry}" fill="{c}" stroke="{INK}" stroke-width="{3*k}"/><ellipse cx="{cx}" cy="{cy}" rx="{rx-7*k}" ry="{ry-6*k}" fill="none" stroke="{GOLD}" stroke-width="{2.8*k}"/>{dots}
<ellipse cx="{cx}" cy="{cy}" rx="{rx-25*k}" ry="{ry-21*k}" fill="{c2}" stroke="{GOLD}" stroke-width="{2.4*k}"/><path d="M{cx-rx*.5} {cy-ry*.62}Q{cx} {cy-ry*.86} {cx+rx*.42} {cy-ry*.68}" stroke="#fff" stroke-width="{3*k}" fill="none" opacity=".13" stroke-linecap="round"/>'''
def window(cx,cy,r,k=1): return f'''<circle cx="{cx}" cy="{cy}" r="{r}" fill="#24457f" stroke="{INK}" stroke-width="{9*k}"/><circle cx="{cx}" cy="{cy}" r="{r}" fill="url(#noche)" stroke="#9a5c2c" stroke-width="{5*k}"/>
<circle cx="{cx+r*.25}" cy="{cy-r*.2}" r="{r*.36}" fill="#fff3c4"/><circle cx="{cx+r*.42}" cy="{cy-r*.28}" r="{r*.3}" fill="#2a4d8a"/>{"".join(f'<circle cx="{cx+dx*r}" cy="{cy+dy*r}" r="{max(.8,r*.035)}" fill="#fff8d8"/>' for dx,dy in((-.55,-.3),(-.3,.45),(-.62,.2),(.5,.5),(-.15,-.62)))}<path d="M{cx} {cy-r}V{cy+r}M{cx-r} {cy}H{cx+r}" stroke="{INK}" stroke-width="{4.4*k}"/><path d="M{cx} {cy-r}V{cy+r}M{cx-r} {cy}H{cx+r}" stroke="#9a5c2c" stroke-width="{1.8*k}"/>'''
def beam(x,y,w,h,vert=False):
    hi=f'<path d="M{x+w*.3} {y+3}V{y+h-4}" stroke="#b8763f" stroke-width="{w*.16}" stroke-linecap="round"/>' if vert else f'<path d="M{x+4} {y+h*.28}H{x+w-4}" stroke="#b8763f" stroke-width="{h*.16}" stroke-linecap="round"/>'
    return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="3" fill="#7a4526" stroke="{INK}" stroke-width="3"/>{hi}'
def leaves(cx,cy,R,n,k=1):
    s=""
    for i in range(n):
        a=random.random()*2*math.pi; r=R*math.sqrt(random.random()); x=cx+math.cos(a)*r*1.35; y=cy+math.sin(a)*r*.72; z=k*random.uniform(.75,1.25)
        s+=f'<path transform="translate({x:.1f} {y:.1f}) rotate({random.randint(0,360)}) scale({z:.2f})" d="M0-13C5-13 5-8 4-7C9-8 10-3 6-1C10 1 8 6 4 5C4 9 2 11 0 13C-2 11-4 9-4 5C-8 6-10 1-6-1C-10-3-9-8-4-7C-5-8-5-13 0-13Z" fill="{random.choice(LEAF)}" stroke="{INK}" stroke-width="2.2" stroke-linejoin="round"/><path transform="translate({x:.1f} {y:.1f})" d="M0 0" />'
    return s
def barrel(x,y,s=1): return f'''<g transform="translate({x} {y}) scale({s})"><path d="M-30-38Q-40 0-30 38H30Q40 0 30-38Z" fill="#a4602c" stroke="{INK}" stroke-width="4" stroke-linejoin="round"/><path d="M-12-37Q-18 0-12 37M12-37Q18 0 12 37" stroke="#6f3b1a" stroke-width="2.6" fill="none"/><path d="M-26-30Q-33 0-26 30" stroke="#dc944a" stroke-width="3.4" fill="none" stroke-linecap="round"/>
<path d="M-35-22H35M-35 22H35" stroke="{INK}" stroke-width="11"/><path d="M-34-22H34M-34 22H34" stroke="#8a8792" stroke-width="6"/><ellipse cx="0" cy="-38" rx="30" ry="8" fill="#c9792f" stroke="{INK}" stroke-width="4"/></g>'''
def candle(x,y,s): return f'<g transform="translate({x} {y}) scale({s})"><ellipse cx="0" cy="12" rx="13" ry="5" fill="{GOLD}" stroke="{INK}" stroke-width="2.8"/><rect x="-6" y="-9" width="12" height="20" rx="3.4" fill="#fff2d2" stroke="{INK}" stroke-width="2.8"/><path d="M-6-3q3 6 5 1t4 1" stroke="#e3c48f" stroke-width="2" fill="none"/><path d="M0-9V-13" stroke="{INK}" stroke-width="2.2"/></g>'
def img(n,cx,cy,w,extra=""):
    a,b=Image.open(f"{RES}/Art/{n}.png").size; h=w*b/a; return f'<image href="file:///{RES}/Art/{n}.png" x="{cx-w/2}" y="{cy-h/2}" width="{w}" height="{h}" {extra}/>'

DEFS=f'''<defs><linearGradient id="pared" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#6b3a26" stop-opacity=".72"/><stop offset="1" stop-color="#7a4a2a" stop-opacity="0"/></linearGradient>
<linearGradient id="noche" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#1d3870"/><stop offset="1" stop-color="#3b63a6"/></linearGradient>
<radialGradient id="luz"><stop offset="0" stop-color="#ffd27a" stop-opacity=".42"/><stop offset=".55" stop-color="#ffb347" stop-opacity=".14"/><stop offset="1" stop-color="#ffb347" stop-opacity="0"/></radialGradient>
<radialGradient id="vin" cx=".55" cy=".5" r=".74"><stop offset=".58" stop-color="#1b0a22" stop-opacity="0"/><stop offset="1" stop-color="#1b0a22" stop-opacity=".55"/></radialGradient>
<linearGradient id="tabla" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#a5622f"/><stop offset="1" stop-color="#6d3a1c"/></linearGradient>
<linearGradient id="oro" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ffe183"/><stop offset="1" stop-color="#e39a25"/></linearGradient>
<linearGradient id="rojo" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#e2503f"/><stop offset="1" stop-color="#b02a24"/></linearGradient>
<linearGradient id="tronco" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#5c3420"/><stop offset=".35" stop-color="#8f5a34"/><stop offset="1" stop-color="#4d2a1a"/></linearGradient></defs>'''
def page(svg,w,h): return f'<!doctype html><meta charset="utf-8"><style>html,body{{margin:0;background:transparent}}svg{{display:block}}</style><svg width="{w}" height="{h}" viewBox="0 0 {w} {h}" xmlns="http://www.w3.org/2000/svg">{DEFS}{svg}</svg>'

# ---------------------------------------------------------------- salon
TABLES=[(560,200),(810,220),(590,420),(830,450)]; SEATS=[3,4,4,3]
RUGS=[("#7b3f9d","#673090"),("#2f7d4a","#266b3e"),("#b9322a","#a12a24"),("#2c4a86","#243f76")]
def salon():
    random.seed(11)
    s=floor(148,92,1000,600,37,["#8a5540","#80493a","#925c43","#7a4536","#875140"],"#47251c","#bd8462","#5f3327")
    s+=f'<rect x="148" y="0" width="852" height="92" fill="#ecca92"/>'
    for i in range(26): x=random.randint(160,985); y=random.randint(46,74); s+=f'<path d="M{x} {y}q6-3 12 0" stroke="#c99f63" stroke-width="2" fill="none" stroke-linecap="round" opacity=".8"/>'
    s+='<rect x="148" y="0" width="852" height="92" fill="url(#pared)"/>'
    for x in(150,262,392,522,652,782): s+=beam(x-8,-6,16,92,True)
    s+=beam(140,78,870,17)
    for x in(262,392,522,652,782): s+=f'<circle cx="{x}" cy="86" r="3" fill="{GOLD}" stroke="{INK}" stroke-width="1.8"/>'
    s+=window(457,63,14,.8)+window(717,63,14,.8)+bunting(270,384,46,4,5)+bunting(530,644,46,4,5,1,2)+bunting(790,852,46,3,3,1,3)
    # escudo, hierbas y jarras colgadas
    s+=f'<g transform="translate(206 62)"><path d="M-14-13H14V2Q12 13 0 18Q-12 13-14 2Z" fill="#c8342b" stroke="{INK}" stroke-width="3" stroke-linejoin="round"/><path d="M0-12V16M-13-1H13" stroke="{GOLD}" stroke-width="3.4"/><circle r="4.4" fill="{GOLD_L}" stroke="{INK}" stroke-width="2"/></g>'
    # estanteria con huecos iluminados
    s+='<rect x="-4" y="-4" width="152" height="610" fill="#54291f"/>'
    for x in range(12,140,26): s+=f'<path d="M{x} 0V600" stroke="#3d1c16" stroke-width="2.4"/>'
    for i in range(7): s+=f'<ellipse cx="75" cy="{90+74*i}" rx="58" ry="34" fill="url(#luz)" opacity=".95"/>'
    for i in range(1,9):
        y=120+74*(i-1)-74+74*0; y=46+74*i-74+74
        s+=f'<rect x="10" y="{y-2}" width="130" height="14" rx="3" fill="#c9792f" stroke="{INK}" stroke-width="3"/><path d="M15 {y+1.5}H135" stroke="#f3b264" stroke-width="2.8" stroke-linecap="round"/><path d="M12 {y+13}H138" stroke="#1a0a12" stroke-width="4" opacity=".28"/>'
    for x in(0,137): s+=f'<rect x="{x-1}" y="-4" width="14" height="610" fill="#a65f28" stroke="{INK}" stroke-width="3"/><path d="M{x+3.4} 0V600" stroke="#e29d52" stroke-width="2.8"/>'
    s+='<rect x="151" y="92" width="12" height="508" fill="#1a0a12" opacity=".2"/><rect x="151" y="95" width="849" height="12" fill="#1a0a12" opacity=".22"/>'
    for (x,y),(a,b) in zip(TABLES,RUGS): s+=rug(x,y+16,98,78,a,b)
    for x,y,r in[(327,128,120),(587,128,120),(845,128,100),(922,170,170),(575,310,260)]: s+=f'<circle cx="{x}" cy="{y}" r="{r}" fill="url(#luz)"/>'
    # sombras de los muebles (su sitio es fijo)
    s+=shadow(245,583,42,9)+shadow(237,579,20,6)+shadow(917,199,22,6)+shadow(922,146,66,10)
    for y in(220,350,480): s+=shadow(300,y+19,18,5)
    for (x,y),n in zip(TABLES,SEATS):
        for i in range(n): a=2*math.pi*i/n-math.pi/4; s+=shadow(x+math.cos(a)*66,y+math.sin(a)*66+18,15,4.5)
        s+=shadow(x,y+60,46,12)
    for x in(327,587,820): s+=lantern(x,72,.92)
    s+='<rect width="1000" height="600" fill="url(#vin)"/>'
    return s

# ---------------------------------------------------------------- menu: la taberna crecida alrededor del roble
def menu():
    random.seed(8)
    s='<rect width="1000" height="600" fill="#ecca92"/>'
    for i in range(60): x=random.randint(10,985); y=random.randint(60,370); s+=f'<path d="M{x} {y}q9-4 18 0" stroke="#cfa569" stroke-width="2.6" fill="none" stroke-linecap="round" opacity=".7"/>'
    s+='<rect width="1000" height="420" fill="url(#pared)"/>'
    for x in(18,232,768,982): s+=beam(x-13,-6,26,420,True)
    s+=f'<path d="M232 120L300 52M768 120L700 52" stroke="{INK}" stroke-width="22"/><path d="M232 120L300 52M768 120L700 52" stroke="#7a4526" stroke-width="16"/>'
    # ventanas y hogar
    s+=window(125,150,50,1.7)+window(875,132,40,1.6)
    s+=f'<path d="M800 420V286H950V420Z" fill="#1a0a12" opacity=".25"/>'
    # estante de botellas a la izquierda
    for y in(262,346): s+=f'<rect x="34" y="{y}" width="182" height="13" rx="3" fill="#c9792f" stroke="{INK}" stroke-width="3.4"/><path d="M40 {y+4}H210" stroke="#f3b264" stroke-width="3" stroke-linecap="round"/><path d="M60 {y+13}l-7 13M190 {y+13}l7 13" stroke="{INK}" stroke-width="6"/>'
    for i,n in enumerate(("beer","liquor","soda","lemon")): s+=img("botella_"+n,60+42*i,236,34 if n!="liquor" else 38)
    for i,n in enumerate(("ice","mint","honey","soda")): s+=img("botella_"+n,60+42*i,320,34)
    # el viejo roble: tronco central con ramas y copa
    s+=f'''<path d="M408 424Q440 380 438 250Q432 150 380 96L300 60L330 40L420 66Q452 78 470 30V-10H532V34Q548 80 590 62L668 38L700 58L618 100Q566 150 562 250Q560 380 594 424Z" fill="url(#tronco)" stroke="{INK}" stroke-width="5" stroke-linejoin="round"/>
<path d="M470 410Q486 320 478 200M516 414Q520 300 530 190M548 410Q540 350 544 280M452 400Q462 350 460 300" stroke="#3f2114" stroke-width="4" fill="none" stroke-linecap="round" opacity=".75"/><path d="M462 180Q470 110 440 88M500 150Q506 70 498 10" stroke="#b9804c" stroke-width="4" fill="none" stroke-linecap="round" opacity=".55"/>
<path d="M408 424Q380 432 352 428M594 424Q620 434 652 428" stroke="{INK}" stroke-width="14" stroke-linecap="round"/><path d="M412 422Q384 429 356 426M590 422Q618 431 648 426" stroke="#6b3f26" stroke-width="7" stroke-linecap="round"/>'''
    s+=beam(-8,24,1016,26)
    for x,y,R,n in[(320,42,58,34),(420,22,60,34),(500,8,60,32),(585,20,60,34),(682,40,58,34),(250,20,34,14),(752,20,34,14)]: s+=leaves(x,y,R,n,1.25)
    s+=bunting(0,236,66,16,8,1.3)+bunting(764,1000,66,16,8,1.3,2)
    s+=floor(0,412,1000,600,40,["#8a5540","#80493a","#925c43","#7a4536","#875140"],"#47251c","#bd8462","#5f3327",170,300)+beam(-8,398,1016,20)
    for x,y,r in[(125,300,230),(875,330,260),(500,330,330),(285,210,150),(715,210,150)]: s+=f'<circle cx="{x}" cy="{y}" r="{r}" fill="url(#luz)"/>'
    s+=shadow(875,428,92,12)+img("chimenea",875,352,176)
    s+=shadow(58,470,46,10)+barrel(56,434,1.05)
    s+=lantern(285,150,1.7)+lantern(715,150,1.7)
    s+=rug(500,528,438,58,"#7b3f9d","#673090",92,1.15)
    s+='<rect width="1000" height="600" fill="url(#vin)"/>'
    return s

# ---------------------------------------------------------------- piezas sueltas (nombre, ancho, alto, dibujo). Se guardan al doble de tamano.
def rr(x,y,w,h,r,f,sw=3,st=INK,e=""): return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{r}" fill="{f}" stroke="{st}" stroke-width="{sw}" {e}/>'
def star(f,st=INK): 
    p=" ".join(f"{32+math.sin(i*math.pi/5)*(27 if i%2==0 else 13):.1f},{34-math.cos(i*math.pi/5)*(27 if i%2==0 else 13):.1f}" for i in range(10)); return f'<polygon points="{p}" fill="{f}" stroke="{st}" stroke-width="5" stroke-linejoin="round"/>'
P={}
P["ui/panel"]=(128,128,rr(2,2,124,124,20,"url(#tabla)",4)+rr(7,7,114,114,15,"none",2.4,"#d58d49")+rr(14,14,100,100,11,CREAM,3.4)+rr(18.5,18.5,91,91,8,"none",2,GOLD)+"".join(f'<circle cx="{x}" cy="{y}" r="6.4" fill="url(#oro)" stroke="{INK}" stroke-width="2.6"/><circle cx="{x-1.6}" cy="{y-1.8}" r="1.7" fill="#fff6d0"/>' for x in(14,114) for y in(14,114)))
P["ui/cinta"]=(240,60,f'<path d="M4 18H40V52H4L16 35Z" fill="#8e211d" stroke="{INK}" stroke-width="4" stroke-linejoin="round"/><path d="M236 18H200V52H236L224 35Z" fill="#8e211d" stroke="{INK}" stroke-width="4" stroke-linejoin="round"/><path d="M26 6H214V46H26Z" fill="url(#rojo)" stroke="{INK}" stroke-width="4" stroke-linejoin="round"/><path d="M31 12H209M31 40H209" stroke="{GOLD}" stroke-width="2.4"/><path d="M34 17H206" stroke="#fff" stroke-width="2" opacity=".25"/>')
P["ui/hud"]=(64,52,f'<path d="M-6-6H70V44H-6Z" fill="url(#tabla)" stroke="{INK}" stroke-width="4"/><path d="M0 7H64" stroke="#d58d49" stroke-width="2.4" opacity=".7"/><path d="M0 38H64" stroke="{GOLD}" stroke-width="3"/><path d="M0 48.5H64" stroke="#1a0a12" stroke-width="5" opacity=".28"/>')
P["ui/tarjeta"]=(64,64,rr(2,2,60,60,12,"#fff6e0",3.4)+rr(6.5,6.5,51,51,8,"none",1.8,GOLD))
P["ui/tarjeta_oscura"]=(64,64,rr(2,2,60,60,12,"#e2c490",3.4)+rr(6.5,6.5,51,51,8,"none",1.8,"#b98f55"))
P["ui/barra"]=(64,28,rr(2,2,60,24,12,"#3a1d12",3.4))
P["ui/relleno_oro"]=(40,20,rr(0,0,40,20,10,"url(#oro)",0)+'<path d="M8 6H32" stroke="#fff" stroke-width="3" stroke-linecap="round" opacity=".55"/>')
P["ui/relleno_vida"]=(40,20,rr(0,0,40,20,10,"#5cbb48",0)+'<path d="M8 6H32" stroke="#fff" stroke-width="3" stroke-linecap="round" opacity=".5"/>')
P["ui/relleno_mal"]=(40,20,rr(0,0,40,20,10,"#e0432f",0)+'<path d="M8 6H32" stroke="#fff" stroke-width="3" stroke-linecap="round" opacity=".5"/>')
P["ui/placa"]=(64,40,rr(2,2,60,36,11,"#c9792f",3.6)+f'<path d="M10 8H54" stroke="#f3b264" stroke-width="2.8" stroke-linecap="round"/><path d="M10 32H54" stroke="#8d4f1f" stroke-width="2.8" stroke-linecap="round"/>')
P["ui/placa_on"]=(64,40,rr(2,2,60,36,11,"#ffc04a",3.6)+f'<path d="M10 8H54" stroke="#fff0b8" stroke-width="2.8" stroke-linecap="round"/><path d="M10 32H54" stroke="#cf7f1e" stroke-width="2.8" stroke-linecap="round"/>')
P["ui/urgente"]=(64,40,rr(2,2,60,36,13,"url(#rojo)",3.6)+rr(6,6,52,28,9,"none",1.8,"#ffb08f"))
P["ui/reloj"]=(72,72,f'<circle cx="36" cy="36" r="33" fill="url(#oro)" stroke="{INK}" stroke-width="4"/><circle cx="36" cy="36" r="26" fill="#fff6e0" stroke="{INK}" stroke-width="2.8"/>'+"".join(f'<path d="M{36+math.sin(a)*21:.1f} {36-math.cos(a)*21:.1f}L{36+math.sin(a)*24:.1f} {36-math.cos(a)*24:.1f}" stroke="{GOLD_D}" stroke-width="2.4"/>' for a in[i*math.pi/6 for i in range(12)]))
P["ui/moneda"]=(64,64,f'<circle cx="32" cy="32" r="27" fill="url(#oro)" stroke="{INK}" stroke-width="5"/><circle cx="32" cy="32" r="18.5" fill="#f6b93b" stroke="{GOLD_D}" stroke-width="3.4"/><path d="M39 25Q32 19 26.5 24.5Q24 31 32 32Q41 34 37.5 40Q32 45 25 39M32 17V47" stroke="{GOLD_D}" stroke-width="4" fill="none" stroke-linecap="round"/><path d="M14 24Q18 14 28 11" stroke="#fff6d0" stroke-width="4" fill="none" stroke-linecap="round"/>')
P["ui/corazon"]=(64,64,f'<path d="M32 56C2 36 6 10 21 10Q30 10 32 20Q34 10 43 10C58 10 62 36 32 56Z" fill="url(#rojo)" stroke="{INK}" stroke-width="5" stroke-linejoin="round"/><path d="M15 25Q16 17 22 16" stroke="#ffd0c0" stroke-width="4.4" fill="none" stroke-linecap="round"/>')
P["ui/estrella"]=(64,64,star("url(#oro)")+'<path d="M24 25L30 14" stroke="#fff8dc" stroke-width="4" stroke-linecap="round"/>')
P["ui/estrella_no"]=(64,64,star("#c9a878"))
P["ui/campana"]=(64,64,f'<path d="M12 46Q18 42 18 28Q19 12 32 12Q45 12 46 28Q46 42 52 46Z" fill="url(#oro)" stroke="{INK}" stroke-width="5" stroke-linejoin="round"/><circle cx="32" cy="51" r="6" fill="{GOLD_D}" stroke="{INK}" stroke-width="4"/><circle cx="32" cy="9" r="4" fill="{GOLD}" stroke="{INK}" stroke-width="3.6"/><path d="M25 22Q26 17 31 17" stroke="#fff8dc" stroke-width="4" fill="none" stroke-linecap="round"/>')
P["ui/ico_pausa"]=(64,64,rr(14,12,13,40,4,CREAM,5)+rr(37,12,13,40,4,CREAM,5))
P["ui/ico_libro"]=(64,64,f'<path d="M32 16Q20 8 7 13V50Q20 45 32 53Q44 45 57 50V13Q44 8 32 16Z" fill="{CREAM}" stroke="{INK}" stroke-width="5" stroke-linejoin="round"/><path d="M32 17V51M14 23Q20 21 26 25M14 32Q20 30 26 34M38 25Q44 21 50 23M38 34Q44 30 50 32" stroke="{INK}" stroke-width="3.4" fill="none" stroke-linecap="round"/>')
P["ui/ico_taller"]=(64,64,f'<path d="M37 27L55 47Q57 54 50 55L30 34Z" fill="#c9792f" stroke="{INK}" stroke-width="5" stroke-linejoin="round"/><path d="M9 25L27 7L43 16L38 21L41 25L30 36L26 32L21 37Z" fill="#c4c7d2" stroke="{INK}" stroke-width="5" stroke-linejoin="round"/><path d="M17 25L27 14" stroke="#fff" stroke-width="4" stroke-linecap="round"/>')
P["ui/ico_mercado"]=(64,64,f'<path d="M12 30H52L48 55H16Z" fill="#c9792f" stroke="{INK}" stroke-width="5" stroke-linejoin="round"/><path d="M18 30Q18 10 32 10Q46 10 46 30" fill="none" stroke="{INK}" stroke-width="9"/><path d="M18 30Q18 10 32 10Q46 10 46 30" fill="none" stroke="{GOLD}" stroke-width="3.6"/><path d="M8 30H56" stroke="{INK}" stroke-width="10" stroke-linecap="round"/><path d="M9 30H55" stroke="#f3b264" stroke-width="4" stroke-linecap="round"/><path d="M25 39V48M39 39V48M32 39V48" stroke="{INK}" stroke-width="3.4" stroke-linecap="round"/>')
P["art/globo"]=(64,64,rr(3,3,58,58,15,"#fff8e6",4.4)+rr(8,8,48,48,10.5,"none",2,GOLD))
P["art/globo_urgente"]=(64,64,rr(3,3,58,58,15,"#ffe3d2",4.4)+rr(8,8,48,48,10.5,"none",2.6,"#d63a2e"))
P["art/globo_cola"]=(40,28,f'<path d="M4-4L20 23L36-4Z" fill="#fff8e6" stroke="{INK}" stroke-width="4.4" stroke-linejoin="round"/>')
P["art/globo_cola_urgente"]=(40,28,f'<path d="M4-4L20 23L36-4Z" fill="#ffe3d2" stroke="{INK}" stroke-width="4.4" stroke-linejoin="round"/>')
P["art/cartel"]=(48,36,rr(2.4,2.4,43.2,31.2,10,CREAM,4.4)+rr(6.4,6.4,35.2,23.2,7,"none",1.6,GOLD))
P["art/paciencia"]=(48,20,rr(2,2,44,16,8,"#3a1d12",4))
P["art/paciencia_relleno"]=(24,12,rr(0,0,24,12,5.5,"#ffffff",0))
P["art/mano"]=(64,64,f'<circle cx="32" cy="32" r="28" fill="#fff8e6" stroke="{INK}" stroke-width="5"/><circle cx="32" cy="32" r="22" fill="none" stroke="{GOLD}" stroke-width="2.4"/>')
P["art/marca"]=(64,40,f'<ellipse cx="32" cy="20" rx="26" ry="14" fill="none" stroke="{INK}" stroke-width="8.5"/><ellipse cx="32" cy="20" rx="26" ry="14" fill="none" stroke="#ffd35c" stroke-width="4"/><ellipse cx="32" cy="20" rx="9" ry="5" fill="#ffd35c" stroke="{INK}" stroke-width="2.6"/>')
P["art/vela"]=(48,48,candle(24,28,1.15))
P["art/fx_corazon"]=P["ui/corazon"]; P["art/fx_moneda"]=P["ui/moneda"]
P["art/fx_estrella"]=(48,48,f'<path d="M24 3Q26 21 45 24Q26 27 24 45Q22 27 3 24Q22 21 24 3Z" fill="#fff1b0" stroke="{GOLD}" stroke-width="3" stroke-linejoin="round"/>')
P["art/fx_nota"]=(48,48,f'<path d="M18 36V10L38 6V32" fill="none" stroke="{INK}" stroke-width="8" stroke-linejoin="round"/><path d="M18 36V10L38 6V32" fill="none" stroke="{GOLD}" stroke-width="3.6" stroke-linejoin="round"/><ellipse cx="13" cy="37" rx="7.4" ry="6" fill="{GOLD}" stroke="{INK}" stroke-width="3.4"/><ellipse cx="33" cy="33" rx="7.4" ry="6" fill="{GOLD}" stroke="{INK}" stroke-width="3.4"/>')
P["art/fx_humo"]=(48,48,'<g fill="#fff7ea" stroke="#8a6a55" stroke-width="2.6"><path d="M14 38Q3 37 5 27Q6 19 14 20Q15 9 26 9Q36 9 37 19Q45 20 44 29Q43 38 33 38Z"/></g>')
P["art/fx_polvo"]=(32,32,'<path d="M9 25Q2 24 4 17Q5 12 10 13Q12 6 18 7Q25 8 25 14Q30 15 29 20Q28 25 22 25Z" fill="#d9b391" opacity=".9"/>')
P["art/fx_enfado"]=(48,48,f'<g fill="none" stroke-linecap="round"><path d="M9 19Q19 19 19 9M29 9Q29 19 39 19M39 29Q29 29 29 39M19 39Q19 29 9 29" stroke="{INK}" stroke-width="10"/><path d="M9 19Q19 19 19 9M29 9Q29 19 39 19M39 29Q29 29 29 39M19 39Q19 29 9 29" stroke="#ff4a35" stroke-width="5"/></g>')
P["art/fx_gota"]=(32,40,f'<path d="M16 4Q28 20 27 27Q25 36 16 36Q7 36 5 27Q4 20 16 4Z" fill="#fff" stroke="{INK}" stroke-width="3.4"/>')
P["art/fx_chispa"]=(16,16,'<circle cx="8" cy="8" r="5" fill="#ffd35c"/>')
P["art/fx_golpe"]=(96,96,'<polygon points="'+" ".join(f"{48+math.sin(i*math.pi/9)*(44 if i%2==0 else 29):.1f},{48-math.cos(i*math.pi/9)*(44 if i%2==0 else 29):.1f}" for i in range(18))+f'" fill="#ffcf3f" stroke="{INK}" stroke-width="5" stroke-linejoin="round"/><polygon points="'+" ".join(f"{48+math.sin(i*math.pi/9)*(28 if i%2==0 else 18):.1f},{48-math.cos(i*math.pi/9)*(28 if i%2==0 else 18):.1f}" for i in range(18))+'" fill="#ff7a2f"/>')

def shot(html,png,w,h,k):
    f=tempfile.NamedTemporaryFile("w",suffix=".html",delete=False,encoding="utf-8",dir=OUT); f.write(html); f.close(); prof=tempfile.mkdtemp()
    subprocess.run([EDGE,"--headless=new","--disable-gpu","--allow-file-access-from-files",f"--user-data-dir={prof}",f"--window-size={w},{h}","--hide-scrollbars",f"--force-device-scale-factor={k}","--default-background-color=00000000",f"--screenshot={png}","file:///"+f.name.replace("\\","/")],capture_output=True,timeout=90); os.unlink(f.name)

def main():
    for d in("ui","art"): os.makedirs(f"{OUT}/{d}",exist_ok=True)
    x=y=4; row=0; pos={}; g=""
    for n,(w,h,d) in P.items():
        if x+w+4>980: x=4; y+=row+6; row=0
        pos[n]=(x,y,w,h); g+=f'<svg x="{x}" y="{y}" width="{w}" height="{h}" viewBox="0 0 {w} {h}">{d}</svg>'; x+=w+6; row=max(row,h)
    H=y+row+6
    with ThreadPoolExecutor(3) as ex:
        list(ex.map(lambda a:shot(*a),[(page(salon(),1000,600),f"{OUT}/salon.png",1000,600,2),(page(menu(),1000,600),f"{OUT}/menu.png",1000,600,2),(page(g,1000,H),f"{OUT}/hoja.png",1000,H,2)]))
    Image.open(f"{OUT}/salon.png").convert("RGB").save(f"{OUT}/art/salon_fondo.png",optimize=True)
    Image.open(f"{OUT}/menu.png").convert("RGB").save(f"{OUT}/art/menu_fondo.png",optimize=True)
    sheet=Image.open(f"{OUT}/hoja.png").convert("RGBA")
    for n,(x,y,w,h) in pos.items(): sheet.crop((x*2,y*2,(x+w)*2,(y+h)*2)).save(f"{OUT}/{n}.png",optimize=True)
    # retratos redondos de cada personaje para la interfaz
    BG=dict(jugador="#a8402f",cliente_abuela="#8c4a6b",cliente_lenador="#3f7a4a",cliente_bardo="#2f6b52",cliente_enano="#5b6b8c",cliente_mercader="#8a5a2c",cliente_bruja="#3d5f45",cliente_pirata="#7a3a34",gato="#4a5f8c")
    ZO=dict(jugador=(163,118,205),cliente_abuela=(121,128,225),cliente_lenador=(149,138,235),cliente_bardo=(140,120,245),cliente_enano=(153,140,250),cliente_mercader=(146,118,230),cliente_bruja=(141,150,250),cliente_pirata=(138,128,240),gato=(108,100,215))
    for n,bg in BG.items():
        im=Image.open(f"{RES}/Art/{n}.png").convert("RGBA"); cx,cy,d=ZO[n]; Z=4; N=160
        base=Image.new("RGBA",(N*Z,N*Z)); dr=ImageDraw.Draw(base); c=N*Z/2
        def circ(r,f): dr.ellipse((c-r*Z,c-r*Z,c+r*Z,c+r*Z),fill=f)
        circ(78,INK); circ(74,"#ffd76c"); circ(70,"#e39a25"); circ(66,INK); circ(63,bg)
        k=126*Z/d; pic=im.resize((int(im.width*k),int(im.height*k)),Image.LANCZOS); lay=Image.new("RGBA",base.size); lay.paste(pic,(int(c-cx*k),int(c-cy*k)))
        m=Image.new("L",base.size); ImageDraw.Draw(m).ellipse((c-63*Z,c-63*Z,c+63*Z,c+63*Z),fill=255); a=np.minimum(np.array(lay.getchannel("A")),np.array(m)); lay.putalpha(Image.fromarray(a)); base.alpha_composite(lay)
        base.resize((N,N),Image.LANCZOS).save(f"{OUT}/ui/retrato_{n}.png",optimize=True)
main()
