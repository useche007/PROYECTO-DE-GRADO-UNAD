using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DataManager : MonoBehaviour
{
    [SerializeField] private List<Item> items = new List<Item>();  // Lista de ítems
    [SerializeField] private GameObject buttonContainer;  // Contenedor de los botones
    [SerializeField] private ItemButtonManager itemButtonManager;  // Prefab del botón a instanciar
    [SerializeField] private UIManager uiManager;  // Referencia al UIManager
    [SerializeField] private Button playButton;  // Botón "Jugar"

    private void Start()
    {
        CreateButtons();  // Crear botones para cada ítem
        playButton.onClick.AddListener(SelectRandomItem);  // Asignar función al botón "Jugar"
    }

    private void CreateButtons()
    {
        foreach (var item in items)
        {
            // Instanciar un botón para cada ítem
            ItemButtonManager itemButton = Instantiate(itemButtonManager, buttonContainer.transform);

            // Configurar los datos del botón
            itemButton.ItemName = item.ItemName;
            itemButton.ItemDescription = item.ItemDescription;
            itemButton.ItemImage = item.ItemImage;
            itemButton.Item3DModel = item.Item3DModel;
            itemButton.name = item.ItemName;

            // Configurar la lógica cuando se presione el botón (se pasa la info al UIManager)
            itemButton.GetComponent<Button>().onClick.AddListener(() => {
                string[] buttonTexts = { "BOTÓN 1", "BOTÓN 2", "BOTÓN 3", "BOTÓN 4", "BOTÓN 5", "BOTÓN 6", "BOTÓN 7" };
                string[] infoTexts = {
                    item.Info1,
                    item.Info2,
                    item.Info3,
                    item.Info4,
                    item.Info5,
                    item.Info6,
                    item.Info7
                };

                // Llamar al método del UIManager para establecer la info en los botones
                uiManager.SetButtonInfo(buttonTexts, infoTexts);
            });
        }
    }

    // Función que selecciona un ítem aleatorio cuando se presiona "Jugar"
    private void SelectRandomItem()
    {
        if (items.Count == 0)
        {
            Debug.LogError("La lista de ítems está vacía.");
            return;
        }

        // Seleccionar un ítem aleatorio
        int randomIndex = Random.Range(0, items.Count);
        Item randomItem = items[randomIndex];

        // Definir los textos de los botones y la información del ítem seleccionado
        string[] buttonTexts = { "BOTÓN 1", "BOTÓN 2", "BOTÓN 3", "BOTÓN 4", "BOTÓN 5", "BOTÓN 6", "BOTÓN 7" };
        string[] infoTexts = {
            randomItem.Info1,
            randomItem.Info2,
            randomItem.Info3,
            randomItem.Info4,
            randomItem.Info5,
            randomItem.Info6,
            randomItem.Info7
        };

        // Llamar al método del UIManager para mostrar la información del ítem seleccionado
        uiManager.SetButtonInfo(buttonTexts, infoTexts);
        Debug.Log("Ítem aleatorio seleccionado: " + randomItem.ItemName);
    }
}