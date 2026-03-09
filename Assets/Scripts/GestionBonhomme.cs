using UnityEngine;

public class GestionBonhomme : MonoBehaviour
{

    public void Cacher()
    {
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;
    }
}
