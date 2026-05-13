using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Item")]
public class Item : ScriptableObject
{
    public string ItemName;
    public Sprite ItemImage;
    public string ItemDescription;
    public GameObject Item3DModel;

    // Agregar las propiedades para los 7 textos informativos
    public string Info1;
    public string Info2;
    public string Info3;
    public string Info4;
    public string Info5;
    public string Info6;
    public string Info7;
}
