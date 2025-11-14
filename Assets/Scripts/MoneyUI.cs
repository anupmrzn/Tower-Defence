using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MoneyUI : MonoBehaviour
{

    public TextMeshProUGUI moneyText;

    TurretBuildManager buildManager;
   // public TurretBluePrint standardTurret;

    public TextMeshProUGUI standardTurretCost_txt;
    public TextMeshProUGUI missileLauncher_txt;
    public TextMeshProUGUI laserBeamer_txt;
    // Start is called before the first frame update
    void Start()
    {
        buildManager = TurretBuildManager.instance;
        standardTurretCost_txt.GetComponent<TextMeshProUGUI>().text ="$" + Shop.GetShop().standardTurret.cost.ToString();
        missileLauncher_txt.GetComponent<TextMeshProUGUI>().text = "$" +Shop.GetShop().missileLauncher.cost.ToString();
        laserBeamer_txt.GetComponent<TextMeshProUGUI>().text = "$" +Shop.GetShop().laserBeamer.cost.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        //moneyText.GetComponent<TextMeshProUGUI>().text = PlayerStats.money.ToString();
        moneyText.text = "$" + PlayerStats.money.ToString();

    }
}
