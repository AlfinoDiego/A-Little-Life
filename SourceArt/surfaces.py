"""Tileable material maps. Channels: aggregate, coarse plaster, oak grain."""
from pathlib import Path
import numpy as np
from scipy.ndimage import map_coordinates
from PIL import Image
r=np.random.default_rng(8304)
n=2048
v,u=np.mgrid[:n,:n].astype(np.float32)/n
def noise(h,w):
    if h==w==n:return r.standard_normal((n,n))
    return map_coordinates(r.standard_normal((h,w)),[v*h,u*w],mode='grid-wrap',order=3)
fine=noise(n,n)
dust=noise(9,9)*.039+noise(33,33)*.041+noise(91,91)*.03
rock=.59+fine*.106+noise(675,675)*.074+dust
plaster=.64+dust+noise(375,375)*.046+fine*.046
bend=noise(18,4)*.05+noise(7,4)*.132+noise(75,8)*.025
grain=np.sin(2*np.pi*(v*72+bend*5))*.046+noise(220,9)*.058+noise(38,3)*.04
oak=.64+grain+fine*.023+dust*.32
texture=np.stack((rock,plaster,oak),axis=2)
Image.fromarray((np.clip(texture,0,1)*255).astype(np.uint8)).save(Path(__file__).resolve().parents[1]/'Assets/Resources/Surfaces.png')
