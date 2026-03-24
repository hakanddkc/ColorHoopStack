using UnityEngine;

public class Cember : MonoBehaviour
{
    public GameObject AitOlduguStand;
    public GameObject AitOlduguCemberSoketi;
    public bool HareketEdebilirMi;
    public string Renk;
    public GameManager GameManager;

    GameObject HareketPozisyonu;
    GameObject GidecegiStand;
    bool Secildi,PosDegistir,SoketOtur,SoketeGeriGit;
    public void HareketEt(string islem,GameObject stand=null,GameObject Soket=null,GameObject GidilecekObje = null)
    {
        switch (islem)
        {
            case"Secim":
            HareketPozisyonu=GidilecekObje;
            Secildi=true;
            break;
            case "PozisyonDegistir":
            GidecegiStand=stand;
            AitOlduguCemberSoketi=Soket;
            HareketPozisyonu=GidilecekObje;
            PosDegistir=true;
            break;

            case "SoketeGeriGit":
            SoketeGeriGit=true;
            break;
        }
    }
    void Update()
    {
        if (Secildi)
        {
            transform.position=Vector3.Lerp(transform.position,HareketPozisyonu.transform.position,.2f);
            if(Vector3.Distance(transform.position,HareketPozisyonu.transform.position)<.10)
            {
                Secildi=false;
            }
        } if (PosDegistir)
        {
            transform.position=Vector3.Lerp(transform.position,HareketPozisyonu.transform.position,.2f);
            if(Vector3.Distance(transform.position,HareketPozisyonu.transform.position)<.10)
            {
                PosDegistir=false;
                SoketOtur=true;
            }
        }
        if (SoketOtur)
        {
            transform.position=Vector3.Lerp(transform.position,AitOlduguCemberSoketi.transform.position,.2f);
            if(Vector3.Distance(transform.position,AitOlduguCemberSoketi.transform.position)<.10)
            {
                transform.position=AitOlduguCemberSoketi.transform.position;
                SoketOtur=true;

                AitOlduguStand=GidecegiStand;

                if(AitOlduguStand.GetComponent<Stand>().Cemberler.Count>1)
                {
                    AitOlduguStand.GetComponent<Stand>().Cemberler[^2].GetComponent<Cember>().HareketEdebilirMi=false;
                }
                GameManager.HareketVar=false;
            }
        }
        if (SoketeGeriGit)
        {
            transform.position=Vector3.Lerp(transform.position,AitOlduguCemberSoketi.transform.position,.2f);
            if(Vector3.Distance(transform.position,AitOlduguCemberSoketi.transform.position)<.10)
            {
                transform.position=AitOlduguCemberSoketi.transform.position;
                SoketeGeriGit=false;
                GameManager.HareketVar=false;
            }
        }
    }
}
