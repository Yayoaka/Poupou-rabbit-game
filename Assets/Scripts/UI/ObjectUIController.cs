using TMPro;
using UnityEngine;
public class ObjectUIController : MonoBehaviour
{
    [SerializeField] private int nbObjects = 0;
    [SerializeField] private TextMeshProUGUI textMesh;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    public void SetNbObject(int newObject)
    {
        nbObjects = newObject;
        textMesh.text = nbObjects.ToString();
    }
}
