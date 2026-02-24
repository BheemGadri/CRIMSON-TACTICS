using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    public Obstacledata obstacledata;
    public float tilespace = 1f;
    public Material obstacle; 
    void Start()
    {
        GenerateObstacles();
        
    }

    void GenerateObstacles()
    {
        for (int x=0; x< obstacledata.width; x++)
        {
            for(int y=0; y< obstacledata.height; y++)
            {
                if(obstacledata.isblocked(x, y))
                {
                   GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    sphere.transform.position = new Vector3(x * tilespace, .8f, y* tilespace);
                    sphere.transform.localScale = new Vector3( .7f, .7f, .7f);

                    sphere.GetComponent<Renderer>().material = obstacle;
                }
            }
        }
    }

}
