using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
public class Node : MonoBehaviour
{

    public Color hoveColor;
    public Color notenoughMoneyColor;
    public Vector3 positionOffSet;

    [HideInInspector]
    public GameObject turret;
    [HideInInspector]
    public TurretBluePrint turretBluePrint;
    [HideInInspector]
    public bool isUpgraded = false;

    private Renderer rend;
    private Color startColor;

    TurretBuildManager buildManager;



    // Start is called before the first frame update
    void Start()
    {
        rend = GetComponent<Renderer>();
        startColor = rend.material.color;
        buildManager = TurretBuildManager.instance;
    }

    public Vector3 GetBuildPosition()
    {
        return transform.position + positionOffSet;
    }

    private void OnMouseDown()
    {

        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (turret != null)
        {
            buildManager.SelectNode(this);
            Debug.Log("Can't build there! -");
            //StartCoroutine(MessageToShow("Can't build there! Turret already exist there!!"));
            //StartCoroutine(TurretBuildManager.instance.MessageToShow("Can't build there! Turret already exist there!!"));
            return;
        }

        if (!buildManager.CanBuild)
        {
            return;
        }

        // buildManager.BuildTurretOn(this);
        BuildTurret(buildManager.GetTurretToBuild());

    }


    void BuildTurret(TurretBluePrint bluePrint)
    {
        //check if the player have enough money to buy the turret..
        if (PlayerStats.money < bluePrint.cost)
        {
            StartCoroutine(buildManager.MessageToShow("You Don't Have Enough Money To Build This Turret"));
            return;
        }

        //if player have enough money to buy turret then we deduct money from the total money the player has as per the cost of the turret of different type..
        PlayerStats.money -= bluePrint.cost;

        GameObject _turret = Instantiate(bluePrint.prefab, GetBuildPosition(), Quaternion.identity);
        turret = _turret;

        turretBluePrint = bluePrint;

        GameObject buildTurretEffect = Instantiate(buildManager.buildEffect, GetBuildPosition(), Quaternion.identity);
        Destroy(buildTurretEffect, 5f);
        StartCoroutine(buildManager.MessageToShow("Turret Build!!!"));
    }

    public void UpgradeTurret()
    {
        //check if the player have enough money to buy the turret..
        if (PlayerStats.money < turretBluePrint.upgradeCost)
        {
            StartCoroutine(buildManager.MessageToShow("You Don't Have Enough Money To Upgrade This Turret"));
            return;
        }

        //if player have enough money to buy turret then we deduct money from the total money the player has as per the cost of the turret of different type..
        PlayerStats.money -= turretBluePrint.upgradeCost;

        //get rid of the old turret in order to deploy new upgraded turret..
        Destroy(turret);

        //Building the new Upgraded turret..
        GameObject _turret = Instantiate(turretBluePrint.upgradedPrefab, GetBuildPosition(), Quaternion.identity);
        turret = _turret;
        isUpgraded = true;

        GameObject buildTurretEffect = Instantiate(buildManager.buildEffect, GetBuildPosition(), Quaternion.identity);
        Destroy(buildTurretEffect, 5f);
        StartCoroutine(buildManager.MessageToShow("Turret Upgraded!!!"));
    }


    public void SellTurret()
    {
        PlayerStats.money += turretBluePrint.sellAmount;

        //spawn Cool Effect here....
        GameObject sellTurretEffect = Instantiate(buildManager.sellEffect, GetBuildPosition(), Quaternion.identity);
        Destroy(sellTurretEffect, 5f);

        Destroy(turret);
        turretBluePrint = null;
    }

    private void OnMouseEnter()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;

        if (!buildManager.CanBuild)
            return;

        if (buildManager.HasMoney)
        {
            rend.material.color = hoveColor;
        }
        else
        {
            rend.material.color = notenoughMoneyColor;
        }

    }

    private void OnMouseExit()
    {
        rend.material.color = startColor;
    }


}
