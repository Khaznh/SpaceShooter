using UnityEngine;

public class Background : MonoBehaviour
{
    private MeshRenderer meshRenderer; 
    private float speedBackGround = 0.5f;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MoveBackGround();
    }

    private void MoveBackGround()
    {
        Vector2 offset = meshRenderer.material.mainTextureOffset;
        offset = new Vector2(offset.x, offset.y + speedBackGround * Time.deltaTime);
        meshRenderer.material.mainTextureOffset = offset;
    }
}
