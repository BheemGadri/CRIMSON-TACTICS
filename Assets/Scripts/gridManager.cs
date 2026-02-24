using UnityEngine;

public class gridManager : MonoBehaviour
{                                                                               //making A grid of 10 x 10 
    public int width = 10;
    public int height = 10;
    public float tilespace = 1.1f;

    void Start()
    {
        generategrid(); 
    }

    void generategrid()
    {
        for (int  x =0; x < width; x++)
        {
            for (int y =0; y < height; y++)
            {
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.position = new Vector3(x*tilespace, 0, y*tilespace);
                Tile tile = cube.AddComponent<Tile>();                  // made our cube a tile 
                tile.setCoordinates(x, y);


            }
        }
    }

}
