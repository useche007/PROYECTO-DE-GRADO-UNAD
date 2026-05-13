using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuCanvas;
    [SerializeField] private GameObject itemsMenuCanvas;
    [SerializeField] private GameObject ARPositionCanvas;
    [SerializeField] private Button[] infoButtons;  // Botones de 1 a 7
    [SerializeField] private GameObject infoPanel;  // Panel de información
    [SerializeField] private GameObject buttonsPanel; // Panel que contiene los botones
    [SerializeField] private Button closeButton;    // Botón para cerrar el panel de información
    [SerializeField] private Button infoButton;     // Botón de instrucciones
    [SerializeField] private Button backgroundButton; // Botón de fondo

    private string instructionsText = "Instrucciones de la aplicación:\n\n1. Selecciona un objeto 3D para ver información detallada.\n2. Usa el botón de cerrar para volver.\n3. Utiliza los botones de información para aprender sobre cada elemento.\n4. ¡Explora el contenido interactivo!";

    private void Start()
    {
        GameManager.instance.OnMainMenu += ActivateMainMenu;
        GameManager.instance.OnItemsMenu += ActivateItemsMenu;
        GameManager.instance.OnARPosition += ActivateARPosition;

        closeButton.onClick.AddListener(CloseInfoPanel);
        infoButton.onClick.AddListener(ShowInstructions);

        // Inicialmente, ocultar closeButton, backgroundButton y los infoButtons
        closeButton.gameObject.SetActive(false);
        backgroundButton.gameObject.SetActive(false);
        SetInfoButtonsActive(false); // Oculta los botones de información
    }

    // Método para establecer los textos de los botones y activarlos
    public void SetButtonInfo(string[] buttonTexts, string[] infoTexts)
    {
        if (infoButtons == null || infoButtons.Length == 0)
        {
            Debug.LogError("infoButtons array is null or empty!");
            return;
        }

        if (buttonTexts == null || infoTexts == null)
        {
            Debug.LogError("buttonTexts or infoTexts array is null!");
            return;
        }

        if (buttonTexts.Length != infoTexts.Length || buttonTexts.Length != infoButtons.Length)
        {
            Debug.LogError("Array lengths are inconsistent! Ensure buttonTexts, infoTexts, and infoButtons have the same length.");
            return;
        }

        // Activar los botones de información cuando se establece la información
        SetInfoButtonsActive(true);

        for (int i = 0; i < infoButtons.Length; i++)
        {
            TextMeshProUGUI buttonTextComponent = infoButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            if (buttonTextComponent == null)
            {
                Debug.LogError($"TextMeshPro component missing on button at index {i}!");
                continue;
            }

            buttonTextComponent.text = buttonTexts[i];
            int index = i;
            infoButtons[i].onClick.RemoveAllListeners();
            infoButtons[i].onClick.AddListener(() => ShowInfo(infoTexts[index]));
        }
    }

    // Método para mostrar u ocultar los botones de información
    private void SetInfoButtonsActive(bool isActive)
    {
        foreach (var button in infoButtons)
        {
            button.gameObject.SetActive(isActive);
        }
    }

    private void ShowInfo(string info)
    {
        infoPanel.SetActive(true);
        infoPanel.GetComponentInChildren<TextMeshProUGUI>().text = info;

        // Activar closeButton y backgroundButton cuando se muestre el panel
        closeButton.gameObject.SetActive(true);
        backgroundButton.gameObject.SetActive(true);
    }

    private void CloseInfoPanel()
    {
        infoPanel.SetActive(false);

        // Ocultar closeButton y backgroundButton cuando se cierra el panel
        closeButton.gameObject.SetActive(false);
        backgroundButton.gameObject.SetActive(false);
    }

    private void ShowInstructions()
    {
        infoPanel.SetActive(true);
        infoPanel.GetComponentInChildren<TextMeshProUGUI>().text = instructionsText;

        // Activar closeButton y backgroundButton cuando se muestren las instrucciones
        closeButton.gameObject.SetActive(true);
        backgroundButton.gameObject.SetActive(true);
    }

    private void ActivateMainMenu()
    {
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(1, 1, 1), 0.3f);

        itemsMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        itemsMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        itemsMenuCanvas.transform.GetChild(1).transform.DOMoveY(180, 0.3f);

        ARPositionCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        ARPositionCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
    }

    private void ActivateItemsMenu()
    {
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        itemsMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.5f);
        itemsMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        itemsMenuCanvas.transform.GetChild(1).transform.DOMoveY(300, 0.3f);
    }

    private void ActivateARPosition()
    {
        mainMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        mainMenuCanvas.transform.GetChild(2).transform.DOScale(new Vector3(0, 0, 0), 0.3f);

        itemsMenuCanvas.transform.GetChild(0).transform.DOScale(new Vector3(0, 0, 0), 0.5f);
        itemsMenuCanvas.transform.GetChild(1).transform.DOScale(new Vector3(0, 0, 0), 0.3f);
        itemsMenuCanvas.transform.GetChild(1).transform.DOMoveY(180, 0.3f);

        ARPositionCanvas.transform.GetChild(0).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
        ARPositionCanvas.transform.GetChild(1).transform.DOScale(new Vector3(1, 1, 1), 0.3f);
    }
}
