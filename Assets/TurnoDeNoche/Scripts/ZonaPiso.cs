using UnityEngine;

// Zona rectangular en el piso (x, z): barro afuera o felpudo en la entrada.
public class ZonaPiso : MonoBehaviour
{
    public bool felpudo;           // true = felpudo (limpia los zapatos), false = barro
    public Vector2 size = new Vector2(2f, 2f);
    public bool Contains(Vector3 p)
    {
        Vector3 c = transform.position;
        return Mathf.Abs(p.x - c.x) <= size.x / 2f && Mathf.Abs(p.z - c.z) <= size.y / 2f && Mathf.Abs(p.y - c.y) < 1.5f;
    }
}
