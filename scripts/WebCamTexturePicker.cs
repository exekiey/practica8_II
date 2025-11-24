using UnityEngine;

public class WebCamTexturePicker : MonoBehaviour
{
    [SerializeField] Material material;
    void Start()
    {

        WebCamTexture webCamTexture = new WebCamTexture();

        material.mainTexture = webCamTexture;
        webCamTexture.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
