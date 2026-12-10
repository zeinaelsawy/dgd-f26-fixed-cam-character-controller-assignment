using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

//Builds the greybox map around the start room you already made. Run it from the menu: Tools > Build Map
//It measures your Walls and Floors objects and never changes them
public static class MapBuilder
{
    //Sizes, in metres
    const float unit = 0.16f; //One sketch unit is this many metres (make this smaller for a smaller map)
    const float wallThickness = 0.4f;
    const float doorWidth = 3.0f;
    const string rootName = "Map (generated)";

    //Edges of the layout sketch
    const float left = 302, top = 18, right = 1148, bottom = 490;
    const float hallTop = 67; //Bottom edge of the top hallway, where your start room begins

    //Colours
    static readonly Color floorColor = new Color(0.35f, 0.35f, 0.35f);
    static readonly Color wallColor = new Color(0.8f, 0.75f, 0.6f);
    static readonly Color doorColor = new Color(0.45f, 0.3f, 0.2f); //Doors that open
    static readonly Color lockedColor = new Color(0.3f, 0.3f, 0.32f); //Doors that stay shut
    static readonly Color roofColor = new Color(0.25f, 0.25f, 0.28f);
    static readonly Color puzzleColor = new Color(0.2f, 0.7f, 0.3f); //Green
    static readonly Color combatColor = new Color(0.85f, 0.2f, 0.2f); //Red
    static readonly Color stairsColor = new Color(0.15f, 0.15f, 0.15f);
    static readonly Color noColor = Color.clear; //Room keeps the normal floor

    class Room
    {
        public string name; //What the room is called in the Hierarchy
        public float x1, y1, x2, y2; //Left, top, right and bottom edges on the sketch
        public string walls; //Which sides get a wall: N (top), E (right), S (bottom), W (left)
        public Color floor = noColor; //Colour of the floor panel (noColor = none)
        public bool hasCamera = true; //A real room gets a fixed camera and its own floor that shows it
        public bool playable; //Doors of a playable room open for Mia, all other doors stay locked
        public List<char> doorSides = new List<char>();
        public List<float> doorSpots = new List<float>();

        public Room(string name, float x1, float y1, float x2, float y2, string walls)
        {
            this.name = name; this.x1 = x1; this.y1 = y1; this.x2 = x2; this.y2 = y2; this.walls = walls;
        }

        public Room Door(char side, float spot) { doorSides.Add(side); doorSpots.Add(spot); return this; } //A door on a side, at a spot along it
        public Room Floor(Color color) { floor = color; return this; }
        public Room NoCamera() { hasCamera = false; return this; }
        public Room Playable() { playable = true; return this; }
    }

    //Measured from your scene when the map is built
    static Bounds startRoom; //The space your Walls and Floors take up
    static float floorHeight, wallHeight;
    static readonly Dictionary<Color, Material> materials = new Dictionary<Color, Material>();

    //Every room, on the sketch. startLeft and startBottom are the edges of your start room
    static List<Room> Layout(float startLeft, float startBottom)
    {
        float exitSpot = (startLeft + right) / 2, puzzleSpot = (startBottom + bottom) / 2;

        return new List<Room>
        {
            new Room("Outside Walls",     left,  top, right, bottom, "NSW").NoCamera(),
            new Room("Outside Wall East", left,  top, right, hallTop, "E").NoCamera(),
            new Room("Start Room Exit",   startLeft, hallTop, right, startBottom, "N").Door('N', exitSpot).NoCamera().Playable(),

            new Room("Room North West",   302,  18,  442, 188, "ES").Door('E', 45),
            new Room("Puzzle Room 1",     302, 188,  442, 350, "ES").Door('E', 215).Door('S', 405).Floor(puzzleColor).Playable(),
            new Room("Room South West 1", 302, 410,  362, 490, "NE").Door('N', 332),
            new Room("Room South West 2", 362, 410,  442, 490, "NE").Door('N', 402),
            new Room("Room North 1",      492,  67,  617, 172, "NESW").Door('N', 592).Door('S', 517),
            new Room("Room North 2",      617,  67,  742, 172, "NES").Door('N', 717).Door('S', 642),
            new Room("Room Middle 1",     492, 240,  617, 348, "NESW").Door('N', 592).Door('S', 517),
            new Room("Room Middle 2",     617, 240,  742, 348, "NES").Door('N', 717).Door('S', 642),
            new Room("Room South",        492, 410,  617, 490, "NEW").Door('N', 517),
            new Room("Stairs (placeholder)", 617, 425, 742, 490, "").Floor(stairsColor).NoCamera(),
            new Room("Objective Room (Combat)", 802, 67, 927, 175, "NESW").Door('S', 835).Floor(combatColor),
            new Room("Room Middle East",  802, 240,  927, 348, "NESW").Door('N', 902).Door('S', 822),
            new Room("Puzzle Room 2",     startLeft, startBottom, right, bottom, "EW").Door('W', puzzleSpot).Floor(puzzleColor).Playable(),
        };
    }

    [MenuItem("Tools/Build Map")]
    static void BuildMap()
    {
        GameObject walls = GameObject.Find("Walls"), floors = GameObject.Find("Floors");

        if (walls == null || floors == null)
        {
            EditorUtility.DisplayDialog("Build Map", "The scene needs objects named Walls and Floors, so the map knows where your start room is.", "OK");
            return;
        }

        GameObject old = GameObject.Find(rootName);

        if (old != null)
        {
            bool replace = EditorUtility.DisplayDialog("Build Map", "A generated map already exists. Replacing it deletes everything inside it, including anything you changed or added in its rooms.", "Replace", "Cancel");
            if (!replace) return;
            Undo.DestroyObjectImmediate(old);
        }

        //Measures your start room without changing it
        Bounds wallBounds = Measure(walls), floorBounds = Measure(floors);
        startRoom = wallBounds;
        startRoom.Encapsulate(floorBounds);
        floorHeight = floorBounds.max.y;
        wallHeight = Mathf.Clamp(wallBounds.max.y - floorHeight, 3, 8);

        float startLeft = right - startRoom.size.x / unit, startBottom = hallTop + startRoom.size.z / unit;
        List<Room> rooms = Layout(startLeft, startBottom);

        materials.Clear();
        GameObject root = new GameObject(rootName);
        Undo.RegisterCreatedObjectUndo(root, "Build Map");

        //Floor and roof in three pieces, so nothing lies on top of your start room
        Slab(root.transform, "West", left, top, startLeft, bottom);
        Slab(root.transform, "North East", startLeft, top, right, hallTop);
        Slab(root.transform, "South East", startLeft, startBottom, right, bottom);

        //A strip of floor under the start room's exit, in case your floor stops at the wall you hide
        Vector3 stripMiddle = Point((startLeft + right) / 2, hallTop) + new Vector3(0, -0.11f, -1.5f);
        GameObject strip = Block("Floor Start Room Exit", root.transform, stripMiddle, new Vector3(startRoom.size.x, 0.2f, 3), floorColor, true);
        strip.GetComponent<BoxCollider>().center = new Vector3(0, 0.05f, 0); //Its solid top is level with the other floors, so desks do not catch on it

        MiaController mia = Object.FindFirstObjectByType<MiaController>();

        foreach (Room room in rooms)
        {
            BuildRoom(room, root.transform, mia);
        }

        Selection.activeGameObject = root;
        Debug.Log("Map built around your start room. To open the way out, hide this wall of yours: " + NorthWall(walls));
        if (startBottom > bottom - 60) Debug.LogWarning("Your start room is long, so Puzzle Room 2 came out small. Lower 'unit' in MapBuilder or tell Claude.");
    }

    static void BuildRoom(Room room, Transform root, MiaController mia)
    {
        Transform parent = new GameObject(room.name).transform;
        parent.SetParent(root);
        parent.position = Centre(room);

        float width = (room.x2 - room.x1) * unit, depth = (room.y2 - room.y1) * unit;

        //The room's own floor: a thin panel lying on the main floor. CameraManager reads it to know which room Mia is in
        Vector3 floorSize = new Vector3(width - wallThickness, 0.02f, depth - wallThickness);
        Color floorPaint = room.floor != noColor ? room.floor : floorColor;
        GameObject roomFloor = null;
        if (room.hasCamera)
        {
            roomFloor = Block("Room Floor", parent, Vector3.zero, floorSize, floorPaint, true);
            roomFloor.GetComponent<Collider>().isTrigger = true; //Not solid, so desks slide over its edge without catching
        }
        else if (room.floor != noColor) Block("Floor Colour", parent, new Vector3(0, 0.01f, 0), floorSize, room.floor, false);

        foreach (char side in room.walls)
        {
            bool alongX = side == 'N' || side == 'S'; //Top and bottom walls run left to right
            float from = alongX ? room.x1 : room.y1, to = alongX ? room.x2 : room.y2;
            float line = side == 'N' ? room.y1 : side == 'S' ? room.y2 : side == 'W' ? room.x1 : room.x2;

            //Collects where the doors are along this wall, in order
            List<float> gaps = new List<float>();
            for (int i = 0; i < room.doorSides.Count; i++)
            {
                if (room.doorSides[i] == side) gaps.Add(room.doorSpots[i]);
            }
            gaps.Sort();

            //Builds a piece of wall between each pair of doors, and a sliding door in each gap
            float halfDoor = doorWidth / unit / 2, halfThick = wallThickness / unit / 2;
            float pieceStart = from - halfThick;
            int piece = 1;

            for (int i = 0; i <= gaps.Count; i++)
            {
                float pieceEnd = i < gaps.Count ? gaps[i] - halfDoor : to + halfThick;
                float length = (pieceEnd - pieceStart) * unit;

                if (length > 0.01f)
                {
                    Along(side, "Wall " + side + " " + piece++, parent, room, (pieceStart + pieceEnd) / 2, line, length, wallThickness, wallColor);
                }

                if (i < gaps.Count)
                {
                    GameObject door = Along(side, "Door " + side + " " + (i + 1), parent, room, gaps[i], line, doorWidth, wallThickness * 0.6f, room.playable ? doorColor : lockedColor);
                    SlidingDoor sliding = door.AddComponent<SlidingDoor>();
                    if (mia != null) sliding.mia = mia.transform;
                    sliding.locked = !room.playable;
                    pieceStart = gaps[i] + halfDoor;
                }
            }
        }

        if (room.hasCamera)
        {
            //The camera sits high above the bottom wall of the room and looks down at the middle of the floor
            GameObject cameraObject = new GameObject("Camera");
            cameraObject.transform.SetParent(parent);
            cameraObject.transform.localPosition = new Vector3(0, Mathf.Max(width, depth) * 0.9f, -depth / 2 - 1);
            cameraObject.transform.LookAt(parent.position);
            Camera roomCamera = cameraObject.AddComponent<Camera>();
            cameraObject.SetActive(false); //CameraManager switches it on when Mia walks in
            roomFloor.AddComponent<CameraFloor>().floorCamera = roomCamera; //Standing on this floor shows this camera
        }
    }

    //Makes a wall or door block that runs along one side of a room
    static GameObject Along(char side, string name, Transform parent, Room room, float spot, float line, float length, float thickness, Color color)
    {
        bool alongX = side == 'N' || side == 'S';
        Vector3 sketchPoint = alongX ? Point(spot, line) : Point(line, spot);
        Vector3 size = alongX ? new Vector3(length, wallHeight, thickness) : new Vector3(thickness, wallHeight, length);
        return Block(name, parent, sketchPoint - Centre(room) + Vector3.up * wallHeight / 2, size, color, true);
    }

    //One piece of floor with a roof over it. The roof only shows from underneath, so the room cameras see through it
    static void Slab(Transform root, string name, float x1, float y1, float x2, float y2)
    {
        Vector3 middle = (Point(x1, y1) + Point(x2, y2)) / 2;
        float width = (x2 - x1) * unit, depth = (y2 - y1) * unit;
        if (width <= 0 || depth <= 0) return;

        GameObject floor = Block("Floor " + name, root, middle + Vector3.down * 0.1f, new Vector3(width, 0.2f, depth), floorColor, true);
        floor.AddComponent<CameraFloor>().firstPerson = true; //Everything that is not a room is hallway

        GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Plane);
        roof.name = "Roof " + name;
        roof.transform.SetParent(root);
        roof.transform.position = middle + Vector3.up * wallHeight;
        roof.transform.rotation = Quaternion.Euler(180, 0, 0); //Faces down
        roof.transform.localScale = new Vector3(width / 10, 1, depth / 10); //A plane is 10 metres wide
        Renderer renderer = roof.GetComponent<Renderer>();
        renderer.sharedMaterial = MaterialFor(roofColor);
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; //Keeps the rooms lit
    }

    //Turns a spot on the sketch into a position in the scene (sketch right = X, sketch down = -Z)
    //The top right corner of your start room sits where the top hallway meets the right wall
    static Vector3 Point(float x, float y)
    {
        return new Vector3(startRoom.max.x + (x - right) * unit, floorHeight, startRoom.max.z - (y - hallTop) * unit);
    }

    static Vector3 Centre(Room room)
    {
        return Point((room.x1 + room.x2) / 2, (room.y1 + room.y2) / 2);
    }

    static GameObject Block(string name, Transform parent, Vector3 position, Vector3 size, Color color, bool solid)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = name;
        block.transform.SetParent(parent);
        if (parent.parent == null) block.transform.position = position; //Pieces of the whole map use scene positions
        else block.transform.localPosition = position; //Pieces of a room are placed from the room's middle
        block.transform.localScale = size;
        block.GetComponent<Renderer>().sharedMaterial = MaterialFor(color);
        if (!solid) Object.DestroyImmediate(block.GetComponent<Collider>()); //Floor colours are only for show
        return block;
    }

    //The space taken up by everything visible inside an object
    static Bounds Measure(GameObject parent)
    {
        Renderer[] renderers = parent.GetComponentsInChildren<Renderer>();
        Bounds bounds = renderers.Length > 0 ? renderers[0].bounds : new Bounds(parent.transform.position, Vector3.zero);
        foreach (Renderer renderer in renderers) bounds.Encapsulate(renderer.bounds);
        return bounds;
    }

    //Finds the name of the wall along the far (north) end of your start room
    static string NorthWall(GameObject walls)
    {
        string names = "";

        foreach (Renderer renderer in walls.GetComponentsInChildren<Renderer>())
        {
            Bounds b = renderer.bounds;
            bool atNorthEnd = b.max.z > startRoom.max.z - 0.1f, runsAcross = b.size.x > b.size.z * 2;
            if (atNorthEnd && runsAcross) names += (names == "" ? "" : ", ") + renderer.name;
        }

        return names == "" ? "(could not tell which one, it is the wall at the far end from the desks)" : names;
    }

    static Material MaterialFor(Color color)
    {
        if (!materials.ContainsKey(color))
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            materials[color] = material;
        }

        return materials[color];
    }
}
