using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Shop : MonoBehaviour
{
    private static Shop instance;

    public static Shop GetShop()
    {
        return instance;
    }

    public TurretBluePrint standardTurret;
    public TurretBluePrint missileLauncher;
    public TurretBluePrint laserBeamer;

    TurretBuildManager buildManager;

    private void Awake()
    {
        instance = this;
    }
    // public TextMeshProUGUI standardTurretCost_txt;
    // public TextMeshProUGUI MissileLauncher_txt;
    private void Start()
    {
        buildManager = TurretBuildManager.instance;
        //standardTurretCost_txt.GetComponent<TextMeshProUGUI>().text = standardTurret.cost.ToString();
        //MissileLauncher_txt.GetComponent<TextMeshProUGUI>().text = missileLauncher.cost.ToString();
    }
    public void SelectStandardTurret()
    {
        Debug.Log("Standard Turret Selected");
        buildManager.SelectTurretToBuild(standardTurret);
    }

    public void SelectMissileLauncher()
    {
        Debug.Log("Missile Launcher Selected");
        buildManager.SelectTurretToBuild(missileLauncher);
    } 
    
    public void SelectLaserBeamer()
    {
        Debug.Log("Laser Beamer Selected");
        buildManager.SelectTurretToBuild(laserBeamer);
    }
}
