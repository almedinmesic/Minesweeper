using UnityEngine;

public struct Cell 
{
    public enum Type
    {
        Invalid,
        Emtpy,
        Mine,
        Number
    
    }

    public Type type;
    public Vector3Int pos;
    public int number;
    public bool revealed;
    public bool flagged;
    public bool exploded;
}
