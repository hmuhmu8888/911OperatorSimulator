using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class Shop : MonoBehaviour
{
    [Header ("Shop")]
    // public GameObject content;
    // public GameObject item;
    private Transform container;
    private Transform shopItemTemplate;

    private void Awake() 
    {
        container = transform.Find("Content");
        shopItemTemplate = container.Find("Template");
        shopItemTemplate.gameObject.SetActive(false);
    }
    void Start()
    {
        FindWalkableNode();

        CreateItemButton(0, VehicleType.PoliceCar, GameAssetControl.GetVehicleTypeSprite(VehicleType.PoliceCar), "Police Car", GameAssetControl.GetVehicleTypeCost(VehicleType.PoliceCar), GameAssetControl.GetVehicleSpeed(VehicleType.PoliceCar));
        CreateItemButton(1, VehicleType.PoliceVan, GameAssetControl.GetVehicleTypeSprite(VehicleType.PoliceVan), "Police Van", GameAssetControl.GetVehicleTypeCost(VehicleType.PoliceVan), GameAssetControl.GetVehicleSpeed(VehicleType.PoliceVan));
        CreateItemButton(2, VehicleType.PoliceHelicopter, GameAssetControl.GetVehicleTypeSprite(VehicleType.PoliceHelicopter), "Police Helicopter", GameAssetControl.GetVehicleTypeCost(VehicleType.PoliceHelicopter), GameAssetControl.GetVehicleSpeed(VehicleType.PoliceHelicopter));
        
        CreateItemButton(3, VehicleType.MedicalCar, GameAssetControl.GetVehicleTypeSprite(VehicleType.MedicalCar), "Medical Car", GameAssetControl.GetVehicleTypeCost(VehicleType.MedicalCar), GameAssetControl.GetVehicleSpeed(VehicleType.MedicalCar));
        CreateItemButton(4, VehicleType.Ambulance, GameAssetControl.GetVehicleTypeSprite(VehicleType.Ambulance), "Ambulance", GameAssetControl.GetVehicleTypeCost(VehicleType.Ambulance), GameAssetControl.GetVehicleSpeed(VehicleType.Ambulance));
        CreateItemButton(5, VehicleType.MedicalHelicopter, GameAssetControl.GetVehicleTypeSprite(VehicleType.MedicalHelicopter), "Medical Helicopter", GameAssetControl.GetVehicleTypeCost(VehicleType.MedicalHelicopter), GameAssetControl.GetVehicleSpeed(VehicleType.MedicalHelicopter));
        
        CreateItemButton(6, VehicleType.FireTruck, GameAssetControl.GetVehicleTypeSprite(VehicleType.FireTruck), "Fire Truck", GameAssetControl.GetVehicleTypeCost(VehicleType.FireTruck), GameAssetControl.GetVehicleSpeed(VehicleType.FireTruck));
        CreateItemButton(7, VehicleType.FiremanHelicopter, GameAssetControl.GetVehicleTypeSprite(VehicleType.FiremanHelicopter), "Fire Helicopter", GameAssetControl.GetVehicleTypeCost(VehicleType.FiremanHelicopter), GameAssetControl.GetVehicleSpeed(VehicleType.FiremanHelicopter));

    }
    private void CreateItemButton(int positionIndex, VehicleType vehicleType, 
        Sprite vehicleSprite, string vehicleName, int vehicleCost, int vehicleSpeed) 
    {
        Transform shopItemTransform = Instantiate(shopItemTemplate, container);
        shopItemTransform.gameObject.SetActive(true);
        RectTransform shopItemRectTransform = shopItemTransform.GetComponent<RectTransform>();

        float shopItemHeight = 100f;
        shopItemRectTransform.anchoredPosition = new Vector2(0, -shopItemHeight * positionIndex);

        shopItemTransform.Find("Icon").GetComponent<Image>().sprite = vehicleSprite;
        shopItemTransform.Find("Price").GetComponent<TextMeshProUGUI>().SetText(vehicleCost.ToString());
        shopItemTransform.Find("Name").GetComponent<TextMeshProUGUI>().SetText(vehicleName);
        shopItemTransform.Find("Description").GetComponent<TextMeshProUGUI>().SetText("Speed : " + vehicleSpeed.ToString());

        shopItemTransform.Find("BuyBtn").GetComponent<Button>().onClick.AddListener(() => { BuyVehicle(vehicleType); });
    }

    [Header ("Vehicle")]
    public GameObject policeCar;
    public GameObject policeVan;
    public GameObject policeHeli;
    public GameObject medicCar;
    public GameObject medicAmbu;
    public GameObject medicHeli;
    public GameObject fireTruck;
    public GameObject fireHeli;
    GameManager gameManager;

    // GridPath grid;
    private List<Node> walkableNodes = new List<Node>();
    private int randomUnitPosition;
    void FindWalkableNode()
    {
        foreach (Node node in GridPath.instance.grid)
        {
            if (node.walkable)
            {
                walkableNodes.Add(node);
            }
        }
        Debug.Log($"số node đi đc: {walkableNodes.Count}");
    }

    public void BuyVehicle(VehicleType vehicleType)
    {
        if (GameManager.Instance.cash > 0 && GameManager.Instance.cash >= GameAssetControl.GetVehicleTypeCost(vehicleType))
        {
            Debug.Log("đã mua xe");
            randomUnitPosition = Random.Range(0, walkableNodes.Count);
            switch (vehicleType)
            {
                case VehicleType.PoliceCar:
                    Buy(policeCar, VehicleType.PoliceCar);
                    break;
                case VehicleType.PoliceVan:
                    Buy(policeVan, VehicleType.PoliceVan);
                    break;
                case VehicleType.PoliceHelicopter:
                    Buy(policeHeli, VehicleType.PoliceHelicopter);
                    break;
                case VehicleType.MedicalCar:
                    Buy(medicCar, VehicleType.MedicalCar);
                    break;
                case VehicleType.Ambulance:
                    Buy(medicAmbu, VehicleType.Ambulance);
                    break;
                case VehicleType.MedicalHelicopter:
                    Buy(medicHeli, VehicleType.MedicalHelicopter);
                    break;
                case VehicleType.FireTruck:
                    Buy(fireTruck, VehicleType.FireTruck);
                    break;
                case VehicleType.FiremanHelicopter:
                    Buy(fireHeli, VehicleType.FiremanHelicopter);
                    break;
            }
        }
        else{Debug.Log("không mua được xe");}
        
    }
    void Buy(GameObject vehicleObject, VehicleType vehicleType)
    {
        randomUnitPosition = Random.Range(0, walkableNodes.Count);
        Instantiate(vehicleObject, walkableNodes [randomUnitPosition].worldPosition, Quaternion.identity);
        GameManager.Instance.UseCash(vehicleType);
        GameManager.Instance.quantity++;
    }
}