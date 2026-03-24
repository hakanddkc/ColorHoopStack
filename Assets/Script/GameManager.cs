using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    GameObject SeciliObje;
    GameObject SeciliStand;
    Cember Cember;
    public bool HareketVar;
    //
    public int HedefStandSayisi;
    int TamamlananStandSayisi;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if(Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit hit, 100))
            {
                if(hit.collider!=null&& hit.collider.CompareTag("Stand"))
                {
                    if(SeciliObje!=null && SeciliStand != hit.collider.gameObject)
                    {
                        Stand stand=hit.collider.GetComponent<Stand>();

                        if(stand.Cemberler.Count!=4 && stand.Cemberler.Count != 0)
                        {
                            if (Cember.Renk==stand.Cemberler[stand.Cemberler.Count-1].GetComponent<Cember>().Renk)
                            {
                        SeciliStand.GetComponent<Stand>().SoketDegistirmeIslemleri(SeciliObje);
                        Cember.HareketEt("PozisyonDegistir", hit.collider.gameObject, stand.MusaitSoketiVer(), stand.HareketPozisyonu);

                        stand.BosOlanSoket++;
                        stand.Cemberler.Add(SeciliObje);
                        stand.CemberleriKontrolEt();
                        
                        SeciliObje=null;
                        SeciliStand=null;
                            }
                            else
                            {
                        Cember.HareketEt("SoketeGeriGit");
                        SeciliObje=null;
                        SeciliStand=null;
                            }
                        }
                        else if (stand.Cemberler.Count==0)
                        {
                        SeciliStand.GetComponent<Stand>().SoketDegistirmeIslemleri(SeciliObje);
                        Cember.HareketEt("PozisyonDegistir", hit.collider.gameObject, stand.MusaitSoketiVer(), stand.HareketPozisyonu);

                        stand.BosOlanSoket++;
                        stand.Cemberler.Add(SeciliObje);
                        stand.CemberleriKontrolEt();
                        SeciliObje=null;
                        SeciliStand=null;
                        }
                        else
                        {
                        Cember.HareketEt("SoketeGeriGit");
                        SeciliObje=null;
                        SeciliStand=null;
                        }
                    }
                    else if(SeciliStand == hit.collider.gameObject)
                    {
                        Cember.HareketEt("SoketeGeriGit");
                        SeciliObje=null;
                        SeciliStand=null;
                    }

                    else
                    {
                        Stand stand = hit.collider.GetComponent<Stand>();
                        SeciliObje= stand.EnUsttekiCemberiVer();
                        Cember=SeciliObje.GetComponent<Cember>();
                        HareketVar=true;

                        if (Cember.HareketEdebilirMi)
                        {
                            Cember.HareketEt("Secim", Cember.AitOlduguStand,Cember.AitOlduguCemberSoketi, hit.collider.gameObject);
                            SeciliStand=Cember.AitOlduguStand;
                        }
                    }
                }
            }
        }
    }

    public void StandTamamlandi()
    {
        TamamlananStandSayisi++;
        if(TamamlananStandSayisi==HedefStandSayisi)
        {
            Debug.Log("Tebrikler Oyunu Kazandınız");
        }
    }

}
