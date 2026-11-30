using UnityEngine;

public class BlocksSpawner : MonoBehaviour
{
    public GameObject Block;
    public int xSize = 50;
    public int ySize = 50;
    public int zSize = 50;
    void Start()
    {
        int goldcount = 0;
        int ironcount = 0;
        for (int i = 0; i < xSize; i++)
        {
            for (int j = 0; j < ySize; j++)
            {
                for (int k = 0; k < zSize; k++)
                {
                    GameObject b = Instantiate(Block, new Vector3(-xSize/2+i, -j, -zSize/2+k), Quaternion.identity);
                    CubeType type = CubeType.Stone;
                    if (j == 0)
                    {
                        type = CubeType.Grass;
                    }
                    else if (j > 0 && j < 3)
                    {
                        type = CubeType.Dirt;
                    }
                    else
                    {
                        float r = Random.Range(0f, 1f);
                        if (r > 0.97)
                        {
                            goldcount += 1;
                            type = CubeType.Gold;
                        }
                        else if (r > 0.87)
                        {
                            ironcount += 1;
                            type = CubeType.Iron;
                        }
                    }

                    b.GetComponent<CubeTypeManager>().setCubeType(type);
                }
            }
        }
        Debug.Log("blocks spawned. gold: " + goldcount + ", iron: " + ironcount);
    }
}
