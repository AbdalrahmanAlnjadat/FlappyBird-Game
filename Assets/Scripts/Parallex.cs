using UnityEngine;

public class Parallex : MonoBehaviour
{
    private MeshRenderer Mesh;

    public float animationSpeed = 4f;
    private void Start()
    {
        Mesh = GetComponent<MeshRenderer>();
    }

    private void Update()
    {
        Mesh.material.mainTextureOffset +=new Vector2(animationSpeed * Time.deltaTime,0);
    }
}
