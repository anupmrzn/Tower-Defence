using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class NodeUI : MonoBehaviour
{
    private Node target;
    public GameObject ui;
    public TextMeshProUGUI upgradeCost;
    public TextMeshProUGUI sellCost;

    public Button upgradeButton;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }


    public void SetTarget(Node _target)
    {
        target = _target;

        transform.position = target.GetBuildPosition();

        if (!target.isUpgraded)
        {
            upgradeCost.GetComponent<TextMeshProUGUI>().text = "$" + target.turretBluePrint.upgradeCost.ToString();
            upgradeButton.interactable = true;
        }
        else
        {
            upgradeCost.GetComponent<TextMeshProUGUI>().text = "Done" ;
            upgradeButton.interactable = false;
        }

        sellCost.GetComponent<TextMeshProUGUI>().text = "$" + target.turretBluePrint.sellAmount.ToString();
        ui.SetActive(true);
    }

    public void HideUI()
    {
        ui.SetActive(false);
    }

    public void UpgradeTurret()
    {
        target.UpgradeTurret();
        TurretBuildManager.instance.DeselectNode();
    }

    public void SellTurret()
    {
        target.SellTurret();
        TurretBuildManager.instance.DeselectNode();
    }
}
