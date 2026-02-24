using UnityEngine;


    [CreateAssetMenu(menuName ="Obstacle-data")]
    public class Obstacledata : ScriptableObject
    {
        public int height = 10;
        public int width = 10;

        public bool[] blocked = new bool[100];                              //100 tiles each tile is either blocked or free 

        public bool isblocked(int x, int y)
        {
            int index = x + y * width;                                      // arrays are in 1d we convert it to 2d nbow 
            return blocked[index];
        }

        public void setblocked(int x , int y, bool value)
        {
            int index = x + y * width;
            blocked[index] = value;
        }
    }

