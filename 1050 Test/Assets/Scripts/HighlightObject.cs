using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public bool playerNearby = false;

    public MeshRenderer meshRenderer;
    public float outlineThickness = 4f;

    private Material copiedMaterial;
    private void Awake()
    {
        meshRenderer = GetComponentInChildren<MeshRenderer>();
        copiedMaterial = new Material(meshRenderer.material);
        meshRenderer.material = copiedMaterial;
    }
    private void OnDestroy()
    {
        Destroy(copiedMaterial);
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            print("player is inside the thing");
            playerNearby = true;
            RefreshMaterialProperties(true);
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            print("player has left the collider, yay!");
            playerNearby = false;
            RefreshMaterialProperties(false);
        }
    }
    private void RefreshMaterialProperties(bool on)
    {
        copiedMaterial.SetFloat("_OutlineThickness", on ? outlineThickness : 0f);
    }
}

