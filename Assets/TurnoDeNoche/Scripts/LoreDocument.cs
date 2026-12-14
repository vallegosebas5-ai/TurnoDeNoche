using UnityEngine;

// Documento coleccionable que cuenta parte de la historia.
public class LoreDocument : MonoBehaviour
{
    public string title = Lore.Docs[0].title;

    [TextArea(4, 10)]
    public string body = Lore.Docs[0].body;

    [TextArea(2, 4)]
    public string note = Lore.Docs[0].note;
}
