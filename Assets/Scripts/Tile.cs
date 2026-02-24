using UnityEngine;

public class Tile : MonoBehaviour
{
    // each cube will store x abd y corodinates

    public int x;
    public int y;

    private Renderer tilestyle;
    private Color defaultcolor = Color.gray; // making two containers which will contain the colors 

    private void Awake()
    {
        tilestyle = GetComponent<Renderer>(); // giving the component to process on color 
        tilestyle.material.color = defaultcolor; // giving the default color 
    }

    public void setCoordinates( int xCoord, int yCoord)
    {
        x =xCoord;
        y =yCoord;
    }

    public void highlight()
    {
        tilestyle.material.color = Color.cyan; // color will change to cyan 
    }

    public void resetcolor()
    {
        tilestyle.material.color=defaultcolor; // color will be reseted 
    }

}
