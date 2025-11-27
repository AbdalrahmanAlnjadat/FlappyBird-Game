using UnityEngine;

public class PipesSpawner : MonoBehaviour
{
    public GameObject PipesPreFab;

    public float SpawnRate = 1f;
    public float MinHeight = -1f;
    public float MaxHeight = 1f;

    private void OnEnable()
    {
        InvokeRepeating(nameof(Spawn), SpawnRate, SpawnRate);

    }
    private void OnDisable()
    {
        CancelInvoke(nameof(Spawn));
    }

    public void Spawn()
    {
        GameObject Pipes = Instantiate(PipesPreFab, transform.position, Quaternion.identity);
        Pipes.transform.position += Vector3.up * Random.Range(MinHeight, MaxHeight);
    }
}
