using UnityEngine;
using UnityEngine.UIElements;
namespace Senja{
public partial class CityGame{
    int movingItem=-1,quarter;
    Label placementStatus;
    Transform dragged;
    Vector3 candidate;
    bool accepted;
    void StartPlacement(int i){
        Clear();menu=true;
        movingItem=i;quarter=s.turn[i];
        dragged=world.furnishings[i];candidate=dragged.localPosition;
        placementStatus=Txt("",20,cream,page);Pos(placementStatus,28,20,750,60);
        Pos(Btn("Putar 90°",()=>quarter=(quarter+1)%4,false,page),22,-25,180,65);
        Pos(Btn("Batal",()=>FinishPlacement(false),false,page),-254,-25,196,65);
        Pos(Btn("Simpan posisi",()=>FinishPlacement(true),true,page),-34,-25,198,65);
    }
    void EditPlacement(){
        if(Input.GetKeyDown(KeyCode.Escape)){FinishPlacement(false);return;}
        var room=world.room;
        var top=room.TransformPoint(new Vector3(0,3.98f,0));
        cam.orthographic=true;cam.orthographicSize=8.12f;
        cam.transform.SetPositionAndRotation(top,room.rotation*Quaternion.Euler(90,0,0));
        Vector3 p=Input.mousePosition;
        if(Input.touchCount>0)p=Input.GetTouch(0).position;
        if((Input.GetMouseButton(0)||Input.touchCount==1)&&p.y>114*Scale&&p.y<Screen.height-77*Scale){
            var ray=cam.ScreenPointToRay(p);
            var ground=new Plane(Vector3.up,room.position);
            if(ground.Raycast(ray,out float distance)){
                var local=room.InverseTransformPoint(ray.GetPoint(distance));
                candidate=new Vector3(Mathf.Clamp(local.x,-6.25f,6.25f),0,Mathf.Clamp(local.z,-5.94f,5.94f));
            }
        }
        int original=s.turn[movingItem];s.turn[movingItem]=quarter;
        accepted=world.CanPlace(movingItem,candidate);
        s.turn[movingItem]=original;
        dragged.localPosition=candidate;
        dragged.localRotation=Quaternion.Euler(0,90*quarter,0);
        placementStatus.style.color=Art.C(accepted?mint:"FF9A80");
        placementStatus.text=Life.Items[movingItem]+"   •   "+(accepted?"Seret untuk menata":"Terhalang • geser ke area kosong");
    }
    void FinishPlacement(bool save){
        if(movingItem<0)return;
        int k=movingItem;
        if(save){
            int orig=s.turn[k];s.turn[k]=quarter;
            if(!world.CanPlace(k,candidate)){s.turn[k]=orig;return;}
            var diff=candidate-world.PlaceAt(k);
            s.dx[k]+=diff.x;s.dz[k]+=diff.z;
        }
        cam.orthographic=false;movingItem=-1;world.Room();Hud();
    }
}
}
