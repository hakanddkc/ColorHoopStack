using System.Collections.Generic;
using UnityEngine;

public class Stand : MonoBehaviour
{

    public GameObject HareketPozisyonu;
    public GameObject[] Soketler;
    public int BosOlanSoket;
    public List<GameObject> Cemberler=new();
    [SerializeField] private GameManager GameManager;

    int CemberTamamlanmaSayisi;
    public GameObject EnUsttekiCemberiVer()
    {
        return Cemberler[Cemberler.Count - 1];
    }
    public GameObject MusaitSoketiVer()
    {
        return Soketler[BosOlanSoket];
    }
    public void SoketDegistirmeIslemleri(GameObject SilinecekObje)
    {
        Cemberler.Remove(SilinecekObje);
        BosOlanSoket--;
        if(Cemberler.Count!=0)
        {
            BosOlanSoket--;
            Cemberler[Cemberler.Count - 1].GetComponent<Cember>().HareketEdebilirMi=true;
        }
        else
        {
            BosOlanSoket=0;
        }
    }
    public void CemberleriKontrolEt()
    {
        if (Cemberler.Count==4)
        {
            string renk=Cemberler[0].GetComponent<Cember>().Renk;

            foreach(var item in Cemberler)
            {
                if (renk == item.GetComponent<Cember>().Renk)
                CemberTamamlanmaSayisi++;
                {
                    if(CemberTamamlanmaSayisi==4)
                    {
                        GameManager.StandTamamlandi();
                        
                    Debug.Log("Tebrikler Bir Standı Tamamladınız");
                    }
                    else
                    {
                    Debug.Log("Renkler Uyuşmuyor");
                    CemberTamamlanmaSayisi=0;
                    }
                }
            }
        }
    }
}