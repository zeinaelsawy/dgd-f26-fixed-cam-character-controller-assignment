using System.Collections.Generic;
using UnityEngine;

//Marks an area of the map and the fixed camera that belongs to it
public class CameraZone : MonoBehaviour
{
    public static readonly List<CameraZone> all = new List<CameraZone>(); //Every camera zone in the scene

    public Camera zoneCamera; //The fixed camera that should appear
    public bool miaInside { get; set; } //True while Mia is in this zone

    Collider area; //The box that marks out the zone

    void Awake() { area = GetComponent<Collider>(); }
    void OnEnable() { all.Add(this); }
    void OnDisable() { all.Remove(this); }

    //True when the position is inside this zone's box
    public bool Contains(Vector3 position)
    {
        if (area == null) return false; //No box on this object, so it is not a real zone
        return area.ClosestPoint(position) == position;
    }
}