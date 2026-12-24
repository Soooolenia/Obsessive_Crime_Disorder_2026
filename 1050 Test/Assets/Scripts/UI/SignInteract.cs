using UnityEngine;

public class SignInteract : MonoBehaviour
{
    public GameObject signUI;
    public bool playerNearby = false;

    public MeshRenderer meshRenderer;
    public float outlineThickness = 1f;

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

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            //check if the player is nearby
            if (playerNearby == false)
            {
                return;
            }
            // if they are, continue on
            else
            {
                if (signUI.activeSelf)
                {
                    signUI.SetActive(false);
                }
                else
                {
                    // switch on the appropriate UI and tell the console that you're doing so
                    signUI.SetActive(true);
                    print("woah a sign");
                }
            }
        }

        // SHOULD then switch off the sign when you press Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            print("switch off the fuckin sign");
            signUI.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerNearby = true;
            RefreshMaterialProperties(true);
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerNearby = false;
            signUI.SetActive(false);
            RefreshMaterialProperties(false);
        }
    }

    private void RefreshMaterialProperties(bool on)
    {
        copiedMaterial.SetFloat("_OutlineThickness", on ? outlineThickness : 0f);
    }
}
