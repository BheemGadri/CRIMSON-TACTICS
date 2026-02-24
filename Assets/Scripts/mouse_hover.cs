using UnityEngine;
using TMPro; 

public class mouse_hover : MonoBehaviour
{
    public TextMeshProUGUI tileinfo;

    private Tile lasttile;                                                                      // stores the previous hovered tile 

    void Update()
    {
        Ray raycast  = Camera.main.ScreenPointToRay(Input.mousePosition);                                           // converts mouse position to 3d ray , and gives mouse position in pixels. 
        RaycastHit hit;                                                                                             // hit is a container here

        if (Physics.Raycast(raycast, out hit))                                              // this checks if ray hit a object with collider or not , if yes then stores data 
        {
            Tile tile = hit.collider.GetComponent<Tile>();                                       // checks the object we hit has tile script or not 

            if (tile != null)                                                                       // checks if the tile is there or not
            {
                if(lasttile != null && lasttile != tile)
                {
                    lasttile.resetcolor();
                }

                tile.highlight();
                lasttile = tile;

                tileinfo.text = "coordinates ( " + tile.x + "," + tile.y + ")";                      // will print the coordinates on screen
                return;
            }
        }

        if (lasttile != null)
        {
            lasttile.resetcolor();
            lasttile = null;
        }
        tileinfo.text = "";                                                                            // outside the grid nothing will be shown 
    }
    

}
