using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TurretBuildManager : MonoBehaviour
{
    public static TurretBuildManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("more than one turretBuildManager in the Scene!");
        }
        instance = this;

    }

  //  public GameObject standardTurretPrefab;
  //  public GameObject missileLauncherPrefab;

    public GameObject buildEffect;
    public GameObject sellEffect;

    private TurretBluePrint turretTobuild;
    private Node selectedNode;
    public NodeUI nodeUI;

    public TextMeshProUGUI message_txt;


    /*public TurretBluePrint GetTurretToBuild()
    {
        return turretTobuild;
    }*/

    // Start is called before the first frame update
    //void Start()
    //{
    //    turretTobuild = standardTurretPrefab;

    //}

    public bool CanBuild
    {
        get
        {
            return turretTobuild != null;
        }
    }

    public bool HasMoney
    {
        get
        {
            return PlayerStats.money >= turretTobuild.cost;
        }
    }

    public void SelectNode(Node node)
    {
        if(selectedNode == node)
        {
            DeselectNode();
            return;
        }

        selectedNode = node;
        turretTobuild = null;

        nodeUI.SetTarget(node);
    }

    public void DeselectNode()
    {
        selectedNode = null;
        nodeUI.HideUI();
    }

    public void SelectTurretToBuild(TurretBluePrint turret)
    {
        turretTobuild = turret;
        DeselectNode();
    }

    public int Cost(int cost)
    {
        return turretTobuild.cost = cost;
    }

    public TurretBluePrint GetTurretToBuild()
    {
        return turretTobuild;
    }

   /* public void BuildTurretOn(Node node)
    {
        //check if the player have enough money to buy the turret..
        if (PlayerStats.money < turretTobuild.cost)
        {

            StartCoroutine(MessageToShow("You Don't Have Enough Money To Build This Turret"));
            return;
        }

        //if player have enough money to buy turret then we deduct money from the total money the player has as per the cost of the turret of different type..
        PlayerStats.money -= turretTobuild.cost;

        GameObject turret = Instantiate(turretTobuild.prefab, node.GetBuildPosition(), Quaternion.identity);
        node.turret = turret;

        GameObject buildTurretEffect = Instantiate(buildEffect, node.GetBuildPosition(), Quaternion.identity);
        Destroy(buildTurretEffect, 5f);
        StartCoroutine(MessageToShow("Turret Build! Money Left: " + PlayerStats.money));
    }*/


    public IEnumerator MessageToShow(string mesage)
    {
        message_txt.gameObject.SetActive(true);
        message_txt.GetComponent<TextMeshProUGUI>().text = mesage;
        yield return new WaitForSeconds(3f);
        message_txt.gameObject.SetActive(false);
        // message_txt.GetComponent<TextMeshProUGUI>().text = " ";
    }
}
