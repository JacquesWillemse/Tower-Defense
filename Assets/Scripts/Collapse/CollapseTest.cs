using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class CollapseTest : MonoBehaviour
{

    //Script to generate Mesh After the wave function is done
    public WaveFunctionCollapse waveFunctionCollapse;
    //Creates a 2D array of grid cells containg, coordinates, bool if its been collapsed or not, and a list of all possible tiles it can currently be
    public GridCell[,] grid;
    //2D array that copies reserves space for future path generation to avoid contradictions and not interfere with the WFC outcome
    public RoadCellOccupations[,] tempGrid;
    //The current variation of possible tiles
    public TileType terrainTile;
    public TileType verticalRoad;
    public TileType CornerRoad;
    public TileType IntersectionRoad;
    public TileType Tower;
    public TileType Crater;

    //keeps info of initial tiles that have the same ID value for each side
    public TileType OldVerticalRoad;
    public TileType OldCornerRoad;
    public TileType OldCrater;
    public TileType OldTower;

    //this list gets filled with all the possible tiles a cell can be as well as their rotated varients where relevent 
    public List<TileType> allPossibleTiles = new List<TileType>();

    //determines the size of the grid, it will be a square of whatever value is selected
    public int gridSize;

    //Tile ID's of prefabs
    int ROAD_EDGE = 2;
    int TERRAIN_EDGE = 1;

    //rotation values of tiles to change the tile IDs to match the change the rotation made
    int rotationNorth = 0;
    int rotationSouth = 180;
    int rotationEast = 90;
    int rotationWest = 270;

    //collapse posibilities variables
    int lowestNumPos; //Keeps track of the current lowest possibilities of tiles a grid cell can potentially be
    int lowestPosX;   //x Coordinate of lowest possibility tile
    int lowestPosY;   //y Coordinate of lowest possibility tile

    bool contradictionFound = false;
    bool generationComplete = false;

    bool towerPlaced = false;
    int towerRotation;
    Direction towerDirection;

    public Queue<GridCell> collapseQueue = new Queue<GridCell>();

    Vector2Int towerGridCoordinates;
    Vector2Int craterOneGridCoordinates;
    Vector2Int craterTwoGridCoordinates;
    Vector2Int craterThreeGridCoordinates;

    Vector2Int craterOneTowerConnection;
    Vector2Int craterTwoTowerConnection;
    Vector2Int craterThreeTowerConnection;

    RoadPath craterOnePath;
    RoadPath craterTwoPath;
    RoadPath craterThreePath;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //creates a tile template for Tiles that have the same IDs for every side
        //gives its initial rotation, what parent group it belongs to, the unique tile name, and then assigns the Tile Id's to every side to use in future
        terrainTile = PopulateTile(rotationNorth, TileParentGroup.Terrain, TileUnique.terrain, TERRAIN_EDGE, TERRAIN_EDGE, TERRAIN_EDGE, TERRAIN_EDGE);
        IntersectionRoad = PopulateTile(rotationNorth, TileParentGroup.Road, TileUnique.roadIntersection, ROAD_EDGE, TERRAIN_EDGE, ROAD_EDGE, ROAD_EDGE);
        Tower = PopulateTile(rotationNorth,TileParentGroup.Tower, TileUnique.tower, ROAD_EDGE, TERRAIN_EDGE, ROAD_EDGE, ROAD_EDGE);
        OldTower = Tower;

        for (int i = 0; i < 4; i++)
        {

            switch (i)
            {
                //creates a tile template for Tiles that have different ID's when rotated
                //gives its initial rotation, what parent group it belongs to, the unique tile name, and then assigns the Tile Id's to every side
                case 0:
                    verticalRoad = PopulateTile(rotationNorth, TileParentGroup.Road, TileUnique.roadStraight, TERRAIN_EDGE, ROAD_EDGE, TERRAIN_EDGE, ROAD_EDGE);
                    OldVerticalRoad = verticalRoad;

                    CornerRoad = PopulateTile(rotationNorth, TileParentGroup.Road, TileUnique.roadCorner, TERRAIN_EDGE, ROAD_EDGE, ROAD_EDGE, TERRAIN_EDGE);
                    OldCornerRoad = CornerRoad;

                    Tower = PopulateTile(rotationNorth, TileParentGroup.Tower, TileUnique.tower, ROAD_EDGE, TERRAIN_EDGE, ROAD_EDGE, ROAD_EDGE);
                    OldTower = Tower;

                    Crater = PopulateTile(rotationNorth, TileParentGroup.Road, TileUnique.crater, TERRAIN_EDGE, ROAD_EDGE, TERRAIN_EDGE, TERRAIN_EDGE);
                    OldCrater = Crater;
                    break;
                case 1:
                    verticalRoad = ReCalculateRotation(OldVerticalRoad, rotationEast);
                    CornerRoad = ReCalculateRotation(OldCornerRoad, rotationEast);
                    Tower = ReCalculateRotation(OldTower, rotationEast);
                    Crater = ReCalculateRotation(OldCrater, rotationEast);
                    break;
                case 2:
                    CornerRoad = ReCalculateRotation(OldCornerRoad, rotationWest);
                    Tower = ReCalculateRotation(OldTower, rotationWest);
                    Crater = ReCalculateRotation(OldCrater, rotationWest);
                    break;
                case 3:
                    CornerRoad = ReCalculateRotation(OldCornerRoad, rotationSouth);
                    Tower = ReCalculateRotation(OldTower, rotationSouth);
                    Crater = ReCalculateRotation(OldCrater, rotationSouth);
                    break;
                default:

                    break;
            }
            if (i < 2)
            {
                //tiles that share 2 ID's where the same ID is opposite each other doesnt have to be added twice as they can be rotated
                //for the opposite axis
                allPossibleTiles.Add(verticalRoad);
            }
            allPossibleTiles.Add(CornerRoad);
            //allPossibleTiles.Add(Crater);
            //allPossibleTiles.Add(Tower);
        }
        //adds the tile to the list of possible tiles
        allPossibleTiles.Add(terrainTile);
        allPossibleTiles.Add(IntersectionRoad);

        //instantiates a new GridCell class, squared from gridsize
        grid = new GridCell[gridSize, gridSize];
        tempGrid = new RoadCellOccupations[gridSize,gridSize];

        //Instantiates every cell with a gridcell and provides value for its location in the cell and all possible varients it can be
        // each cell has its own list of possible tiles
        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                grid[x, y] = new GridCell();
                grid[x, y].gridY = y;
                grid[x, y].gridX = x;
                grid[x, y].possibleTiles = new List<TileType>(allPossibleTiles);
                tempGrid[x,y] = RoadCellOccupations.Empty;
            }
        }


        PlacePOIs();

        InitialiseRoadPaths();
        PopulateTempGrid();
        GenerateRoadPath(craterOnePath);
        GenerateRoadPath(craterTwoPath);
        GenerateRoadPath(craterThreePath);

        AssignRoadTiles(craterOnePath);
        AssignRoadTiles(craterTwoPath);
        AssignRoadTiles(craterThreePath);

        //Debug.Log("Crater One first: " + craterOnePath.roadGridCoordinates[0]);
        //Debug.Log("Crater One last: " + craterOnePath.roadGridCoordinates.Last());
        //foreach (Vector2Int roadPosition in craterOnePath.roadGridCoordinates)
        //{
        //    List<Direction> neighbours = ListAllRoadNeighbour(roadPosition, craterOnePath);

        //    Debug.Log("Crater One | Position: " + roadPosition +
        //              " | Connections: " + string.Join(", ", neighbours));
        //}


        //List<Direction> test = new List<Direction>();
        //test.Add(Direction.south);
        //test.Add(Direction.west);
        //TileType tileType = FindViableRoadTilesInList(test);
        //Debug.Log(" Directions: " + tileType.north + "  " + tileType.east
        //     + "  " + tileType.south + "  " + tileType.west);


        while (!generationComplete && !contradictionFound)
        {
            while (collapseQueue.Count > 0)
            {
                GridCell gridCell = collapseQueue.Dequeue();
                //North Tile check
                if (gridCell.gridY > 0)
                {
                    bool removedTile = false;
                    bool compatible = false;
                    for (int a = grid[gridCell.gridX, gridCell.gridY - 1].possibleTiles.Count - 1; a >= 0; a--)
                    {
                        compatible = false;
                        //Check every possible tile in the current cell
                        for (int b = 0; b < gridCell.possibleTiles.Count; b++)
                        {
                            //If one matches the northern tile candidate, set compatible = true
                            if (CheckCompatibility(grid[gridCell.gridX, gridCell.gridY].possibleTiles[b], grid[gridCell.gridX, gridCell.gridY - 1].possibleTiles[a], Direction.north))
                            {
                                compatible = true;
                            }
                        }
                        //remove the northen tile if there are no possible matches
                        if (!compatible)
                        {
                            grid[gridCell.gridX, gridCell.gridY - 1].possibleTiles.Remove(grid[gridCell.gridX, gridCell.gridY - 1].possibleTiles[a]);
                            removedTile = true;
                        }
                    }
                    if (grid[gridCell.gridX, gridCell.gridY - 1].possibleTiles.Count == 0)
                    {
                        Debug.Log("North tile has 0 possibilities");
                        contradictionFound = true;
                        break;
                    }
                    //Adds the northern tile to the queue to be checked if north is a valid tile
                    if (removedTile)
                    {
                        collapseQueue.Enqueue(grid[gridCell.gridX, gridCell.gridY - 1]);
                    }
                }

                //South Tile Check
                if (gridCell.gridY < gridSize - 1)
                {
                    bool removedTile = false;
                    bool compatible = false;
                    for (int a = grid[gridCell.gridX, gridCell.gridY + 1].possibleTiles.Count - 1; a >= 0; a--)
                    {
                        compatible = false;
                        //Check every possible tile in the current cell
                        for (int b = 0; b < gridCell.possibleTiles.Count; b++)
                        {
                            //If one matches the southern tile candidate, set compatible = true
                            if (CheckCompatibility(grid[gridCell.gridX, gridCell.gridY].possibleTiles[b], grid[gridCell.gridX, gridCell.gridY + 1].possibleTiles[a], Direction.south))
                            {
                                compatible = true;
                            }
                        }

                        if (!compatible)
                        {
                            grid[gridCell.gridX, gridCell.gridY + 1].possibleTiles.Remove(grid[gridCell.gridX, gridCell.gridY + 1].possibleTiles[a]);
                            removedTile = true;
                        }
                    }
                    if (grid[gridCell.gridX, gridCell.gridY + 1].possibleTiles.Count == 0)
                    {
                        Debug.Log("South tile has 0 possibilities");
                        contradictionFound = true;
                        break;
                    }
                    //Adds the southers tile to the queue to be checked if south is a valid tile
                    if (removedTile)
                    {
                        collapseQueue.Enqueue(grid[gridCell.gridX, gridCell.gridY + 1]);
                    }
                }

                //west tile check
                if (gridCell.gridX > 0)
                {
                    bool removedTile = false;
                    bool compatible = false;
                    for (int a = grid[gridCell.gridX - 1, gridCell.gridY].possibleTiles.Count - 1; a >= 0; a--)
                    {
                        compatible = false;
                        //Check every possible tile in the current cell
                        for (int b = 0; b < gridCell.possibleTiles.Count; b++)
                        {
                            if (CheckCompatibility(grid[gridCell.gridX, gridCell.gridY].possibleTiles[b], grid[gridCell.gridX - 1, gridCell.gridY].possibleTiles[a], Direction.west))
                            {
                                compatible = true;
                            }
                        }
                        if (!compatible)
                        {
                            grid[gridCell.gridX - 1, gridCell.gridY].possibleTiles.Remove(grid[gridCell.gridX - 1, gridCell.gridY].possibleTiles[a]);
                            removedTile = true;
                        }
                    }
                    if (grid[gridCell.gridX - 1, gridCell.gridY].possibleTiles.Count == 0)
                    {
                        Debug.Log("West tile has 0 possibilities");
                        contradictionFound = true;
                        break;
                    }
                    //Adds the western tile to the queue to be checked if west is a valid tile
                    if (removedTile)
                    {
                        collapseQueue.Enqueue(grid[gridCell.gridX - 1, gridCell.gridY]);
                    }
                }

                //east tile check
                if (gridCell.gridX < gridSize - 1)
                {
                    bool removedTile = false;
                    bool compatible = false;
                    for (int a = grid[gridCell.gridX + 1, gridCell.gridY].possibleTiles.Count - 1; a >= 0; a--)
                    {
                        compatible = false;
                        for (int b = 0; b < gridCell.possibleTiles.Count; b++)
                        {
                            if (CheckCompatibility(grid[gridCell.gridX, gridCell.gridY].possibleTiles[b], grid[gridCell.gridX + 1, gridCell.gridY].possibleTiles[a], Direction.east))
                            {
                                compatible = true;
                            }
                        }
                        if (!compatible)
                        {
                            grid[gridCell.gridX + 1, gridCell.gridY].possibleTiles.Remove(grid[gridCell.gridX + 1, gridCell.gridY].possibleTiles[a]);
                            removedTile = true;
                        }
                    }
                    if (grid[gridCell.gridX + 1, gridCell.gridY].possibleTiles.Count == 0)
                    {
                        Debug.Log("East tile has 0 possibilities");
                        contradictionFound = true;
                        break;
                    }
                    //Adds the eastern tile to the queue to be checked if east is a valid tile
                    if (removedTile)
                    {
                        collapseQueue.Enqueue(grid[gridCell.gridX + 1, gridCell.gridY]);
                    }
                }
            }
            //Searches through each of the grid entries possibilities to find the list with the least amount of entries,
            //saves a new lowest number, as well as the coordinates for the tile in the array
            if (!FindLowestCollapseValue())
            {
                generationComplete = true;
                break;
            }
            else
            {
                if (grid[lowestPosX, lowestPosY].possibleTiles.Count == 0)
                {
                    contradictionFound = true;
                    break;
                }
                if (!contradictionFound)
                {
                    int randomTileCollapse = UnityEngine.Random.Range(0, grid[lowestPosX, lowestPosY].possibleTiles.Count);
                    TileType chosenTile = grid[lowestPosX, lowestPosY].possibleTiles[randomTileCollapse];
                    grid[lowestPosX, lowestPosY].possibleTiles.Clear();
                    grid[lowestPosX, lowestPosY].possibleTiles.Add(chosenTile);
                    grid[lowestPosX, lowestPosY].collapsed = true;
                    collapseQueue.Enqueue(grid[lowestPosX, lowestPosY]);
                }
            }

        }
        if (generationComplete && !contradictionFound)
        {
            // pass on the gridcell of all collapsed tiles to be generated 
            waveFunctionCollapse.collapseTest = this;
            waveFunctionCollapse.GenerateMesh();
        }

    }

    // Update is called once per frame
    void Update()
    {

    }

    //Hardcoded values to populate a type of tile, this will have to be hand fed for each created tile mesh to ensure it lines up
    public TileType PopulateTile(int rotation, TileParentGroup tileParentGroupTerrain, TileUnique uniqueTileTerrain, int north, int east, int south, int west)
    {
        TileType tile = new TileType();
        tile.rotation = rotation;
        tile.tileUnique = uniqueTileTerrain;
        tile.tileGroup = tileParentGroupTerrain;
        tile.north = north;
        tile.east = east;
        tile.south = south;
        tile.west = west;

        return (tile);
    }

    //Rotates the Tile IDs to match the new rotated possition of the tile
    public TileType ReCalculateRotation(TileType tileType, int RotationValue)
    {
        int oldNorth = tileType.north;
        int oldEast = tileType.east;
        int oldSouth = tileType.south;
        int oldWest = tileType.west;

        int newNorth = oldNorth;
        int newEast = oldEast;
        int newSouth = oldSouth;
        int newWest = oldWest;

        int rotation = RotationValue;

        TileType newRotations = new TileType();

        switch (rotation)
        {
            case 0:
                newNorth = oldNorth;
                newEast = oldEast;
                newSouth = oldSouth;
                newWest = oldWest;
                break;
            case 90:
                newNorth = oldWest;
                newEast = oldNorth;
                newSouth = oldEast;
                newWest = oldSouth;
                break;
            case 180:
                newNorth = oldSouth;
                newEast = oldWest;
                newSouth = oldNorth;
                newWest = oldEast;
                break;
            case 270:
                newNorth = oldEast;
                newEast = oldSouth;
                newSouth = oldWest;
                newWest = oldNorth;
                break;

            default:

                break;
        }
        newRotations.north = newNorth;
        newRotations.east = newEast;
        newRotations.south = newSouth;
        newRotations.west = newWest;
        newRotations.tileGroup = tileType.tileGroup;
        newRotations.tileUnique = tileType.tileUnique;
        newRotations.rotation = rotation;

        return (newRotations);
    }

    //checks if a tile shares the same id of a neigbouring tile based on which directed the 2nd tile is from the 1st
    public bool CheckCompatibility(TileType tileOne, TileType tileTwo, Direction direction)
    {
        switch (direction)
        {
            case Direction.north:
                return tileOne.north == tileTwo.south;
            case Direction.south:
                return tileOne.south == tileTwo.north;
            case Direction.east:
                return tileOne.east == tileTwo.west;
            case Direction.west:
                return tileOne.west == tileTwo.east;
            default:
                return false;
        }
    }

    public bool FindLowestCollapseValue()
    {
        lowestNumPos = int.MaxValue;
        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                if (!grid[x, y].collapsed && grid[x, y].possibleTiles.Count < lowestNumPos)
                {
                    lowestNumPos = grid[x, y].possibleTiles.Count;
                    lowestPosX = x;
                    lowestPosY = y;
                }
            }
        }
        if (lowestNumPos == int.MaxValue)
        {
            return false;
        }
        else
        {
            return true;
        }
    }



    public Vector2Int FindPOILocation(int row, int column)
    {
        //x,y coordinates for POI 
        int[] POECoordinates = new int[2];

        //gets the size of a 3rd of the grid
        int gridThrird = gridSize / 3;

        if (row == 2 && column == 2)
        {
            int TowerRotationVal = UnityEngine.Random.Range(1, 5);

            POECoordinates[0] = UnityEngine.Random.Range(gridThrird, gridSize - gridThrird);
            POECoordinates[1] = UnityEngine.Random.Range(gridThrird, gridSize - gridThrird);


            switch (TowerRotationVal)
            {
                case 1: //0
                    Tower = ReCalculateRotation(OldTower, rotationNorth);
                    towerDirection = Direction.north;
                    break;
                case 2: // 90
                    Tower = ReCalculateRotation(OldTower, rotationEast);
                    towerDirection = Direction.east;
                    break;
                case 3: // 180
                    Tower = ReCalculateRotation(OldTower, rotationSouth);
                    towerDirection = Direction.south;
                    break;
                case 4: // 270
                    Tower = ReCalculateRotation(OldTower, rotationWest);
                    towerDirection = Direction.west;
                    break;
                default:
                    break;
            }
            grid[POECoordinates[0], POECoordinates[1]].possibleTiles.Clear();
            grid[POECoordinates[0], POECoordinates[1]].possibleTiles.Add(Tower);
            grid[POECoordinates[0], POECoordinates[1]].collapsed = true;
            collapseQueue.Enqueue(grid[POECoordinates[0], POECoordinates[1]]);

            towerPlaced = true;
            towerRotation = TowerRotationVal;
        }
        else
        {
            switch (row)
            {
                case 1:
                    POECoordinates[0] = UnityEngine.Random.Range(1, gridThrird);
                    break;
                case 2:
                    POECoordinates[0] = UnityEngine.Random.Range(gridThrird + 1, gridSize - gridThrird);
                    break;
                case 3:
                    POECoordinates[0] = UnityEngine.Random.Range(gridSize - gridThrird + 1, gridSize);
                    break;
                default:
                    break;
            }
            switch (column)
            {
                case 1:
                    POECoordinates[1] = UnityEngine.Random.Range(1, gridThrird);
                    break;
                case 2:
                    POECoordinates[1] = UnityEngine.Random.Range(gridThrird + 1, gridSize - gridThrird);
                    break;
                case 3:
                    POECoordinates[1] = UnityEngine.Random.Range(gridSize - gridThrird + 1, gridSize);
                    break;
                default:
                    break;
            }
            grid[POECoordinates[0], POECoordinates[1]].possibleTiles.Clear();
            grid[POECoordinates[0], POECoordinates[1]].possibleTiles.Add(Crater);
            grid[POECoordinates[0], POECoordinates[1]].collapsed = true;
            collapseQueue.Enqueue(grid[POECoordinates[0], POECoordinates[1]]);
        }
        return new Vector2Int(POECoordinates[0], POECoordinates[1]);
    }

    public void PlacePOIs()
    {
        int regionX = 2; // column
        int regionY = 2; // row

        if (!towerPlaced)
        {
            towerGridCoordinates = FindPOILocation(regionY, regionX);
        }
        switch (towerRotation)
        {
            case 1: //0
                //crater One
                craterOneGridCoordinates = FindPOILocation(3, 3);

                //crater Two
                craterTwoGridCoordinates = FindPOILocation(1, 3);

                //crater Three
                craterThreeGridCoordinates = FindPOILocation(2, 1);
                break;
            case 2: // 90
                //crater One
                craterOneGridCoordinates = FindPOILocation(3, 3);

                //crater Two
                craterTwoGridCoordinates = FindPOILocation(3, 1);

                //Crater Three
                craterThreeGridCoordinates = FindPOILocation(1, 2);
                break;
            case 3: // 180
                //crater One
                craterOneGridCoordinates = FindPOILocation(3, 1);

                //crater Two
                craterTwoGridCoordinates = FindPOILocation(1, 3);

                //Crater Three
                craterThreeGridCoordinates = FindPOILocation(2, 1);
                break;
            case 4: //270
                //crater One
                craterOneGridCoordinates = FindPOILocation(1, 1);

                //crater Two
                craterTwoGridCoordinates = FindPOILocation(1, 3);

                //Crater Three
                craterThreeGridCoordinates = FindPOILocation(3, 2);
                break;
            default:
                break;
        }
        craterOneTowerConnection = CalculateEndPointLocation(towerGridCoordinates.x,towerGridCoordinates.y,towerDirection,CraterID.CraterOne);
        craterTwoTowerConnection = CalculateEndPointLocation(towerGridCoordinates.x,towerGridCoordinates.y,towerDirection,CraterID.CraterTwo);
        craterThreeTowerConnection = CalculateEndPointLocation(towerGridCoordinates.x,towerGridCoordinates.y,towerDirection,CraterID.CraterThree);
        //Debug.Log("Tower: {towerGridCoordinates}");
        //Debug.Log("Crater One: {craterOneGridCoordinates}");
        //Debug.Log("Crater One Connection: {craterOneTowerConnection}");
        //Debug.Log("Crater Two: {craterTwoGridCoordinates}");
        //Debug.Log("Crater Two Connection: {craterTwoTowerConnection}");
        //Debug.Log("Crater Three: {craterThreeGridCoordinates}");
        //Debug.Log("Crater Three Connection: {craterThreeTowerConnection}");
    }

    public Vector2Int CalculateEndPointLocation(int x, int y, Direction towerDirection, CraterID craterId)
    {
        Vector2Int towerConnectionLocation = new Vector2Int(0, 0);
        switch (towerDirection)
        {
            case Direction.north: //0
                switch (craterId)
                {
                    case CraterID.CraterOne:
                        towerConnectionLocation = new Vector2Int(x - 1, y);
                        break;
                    case CraterID.CraterTwo:
                        towerConnectionLocation = new Vector2Int(x + 1, y);
                        break;
                    case CraterID.CraterThree:
                        towerConnectionLocation = new Vector2Int(x, y + 1);
                        break;
                    default:
                        break;
                }
                break;
            case Direction.east: // 90
                switch (craterId)
                {
                    case CraterID.CraterOne:
                        towerConnectionLocation = new Vector2Int(x, y + 1);
                        break;
                    case CraterID.CraterTwo:
                        towerConnectionLocation = new Vector2Int(x, y - 1);
                        break;
                    case CraterID.CraterThree:
                        towerConnectionLocation = new Vector2Int(x - 1, y);
                        break;
                    default:
                        break;
                }
                break;
            case Direction.south: // 180
                switch (craterId)
                {
                    case CraterID.CraterOne:
                        towerConnectionLocation = new Vector2Int(x + 1, y);
                        break;
                    case CraterID.CraterTwo:
                        towerConnectionLocation = new Vector2Int(x - 1, y);
                        break;
                    case CraterID.CraterThree:
                        towerConnectionLocation = new Vector2Int(x, y - 1);
                        break;
                    default:
                        break;
                }
                break;
            case Direction.west: //270
                switch (craterId)
                {
                    case CraterID.CraterOne:
                        towerConnectionLocation = new Vector2Int(x, y + 1);
                        break;
                    case CraterID.CraterTwo:
                        towerConnectionLocation = new Vector2Int(x, y - 1);
                        break;
                    case CraterID.CraterThree:
                        towerConnectionLocation = new Vector2Int(x + 1, y);
                        break;
                    default:
                        break;
                }
                break;
            default:
                break;
        }
        return towerConnectionLocation;
        //Debug.Log(craterId + " connection location is " + towerConnectionLocation + "if the tower location is " + x + " " + y);
    }

    public void InitialiseRoadPaths()
    {
        craterOnePath = new RoadPath();
        craterTwoPath = new RoadPath();
        craterThreePath = new RoadPath();

        craterOnePath.craterID = CraterID.CraterOne;
        craterTwoPath.craterID = CraterID.CraterTwo;
        craterThreePath.craterID = CraterID.CraterThree;

        craterOnePath.parentCraterLocation = craterOneGridCoordinates;
        craterTwoPath.parentCraterLocation= craterTwoGridCoordinates;
        craterThreePath.parentCraterLocation= craterThreeGridCoordinates;

        craterOnePath.towerConnectionLocation = craterOneTowerConnection;
        craterTwoPath.towerConnectionLocation = craterTwoTowerConnection;
        craterThreePath.towerConnectionLocation = craterThreeTowerConnection;
        switch (towerDirection)
        {
            case Direction.north:
                craterOnePath.towerHookupDirection = Direction.west;
                craterTwoPath.towerHookupDirection = Direction.east;
                craterThreePath.towerHookupDirection = Direction.south;
                break;
            case Direction.east:
                craterOnePath.towerHookupDirection = Direction.south;
                craterTwoPath.towerHookupDirection = Direction.north;
                craterThreePath.towerHookupDirection = Direction.west;
                break;
            case Direction.south:
                craterOnePath.towerHookupDirection = Direction.east;
                craterTwoPath.towerHookupDirection = Direction.west;
                craterThreePath.towerHookupDirection = Direction.north;
                break;
            case Direction.west:
                craterOnePath.towerHookupDirection = Direction.south;
                craterTwoPath.towerHookupDirection = Direction.north;
                craterThreePath.towerHookupDirection = Direction.east;
                break;
            default:
                break;
        }
        craterOnePath.roadGridCoordinates = new List<Vector2Int>();
        craterTwoPath.roadGridCoordinates = new List<Vector2Int>();
        craterThreePath.roadGridCoordinates = new List<Vector2Int>();

        //Debug.Log("Crater ID: " + craterOnePath.craterID);
        //Debug.Log("Crater location: " + craterOnePath.parentCraterLocation);
        //Debug.Log("Tower Connection location: " + craterOnePath.towerConnectionLocation);
        //Debug.Log("Tower Hookup direction: " + craterOnePath.towerHookupDirection);
        //Debug.Log("Amount road pieces : " + craterOnePath.roadGridCoordinates.Count);
        //Debug.Log("tower location : " + towerGridCoordinates);

        //Debug.Log("Crater ID: " + craterTwoPath.craterID);
        //Debug.Log("Crater location: " + craterTwoPath.parentCraterLocation);
        //Debug.Log("Tower Connection location: " + craterTwoPath.towerConnectionLocation);
        //Debug.Log("Tower Hookup direction: " + craterTwoPath.towerHookupDirection);
        //Debug.Log("Amount road pieces : " + craterTwoPath.roadGridCoordinates.Count);

        //Debug.Log("Crater ID: " + craterThreePath.craterID);
        //Debug.Log("Crater location: " + craterThreePath.parentCraterLocation);
        //Debug.Log("Tower Connection location: " + craterThreePath.towerConnectionLocation);
        //Debug.Log("Tower Hookup direction: " + craterThreePath.towerHookupDirection);
        //Debug.Log("Amount road pieces : " + craterThreePath.roadGridCoordinates.Count);
    }

    public void PopulateTempGrid()
    {
        tempGrid[craterOneGridCoordinates.x, craterOneGridCoordinates.y] = RoadCellOccupations.POI;
        tempGrid[craterTwoGridCoordinates.x, craterTwoGridCoordinates.y] = RoadCellOccupations.POI;
        tempGrid[craterThreeGridCoordinates.x, craterThreeGridCoordinates.y] = RoadCellOccupations.POI;
        tempGrid[towerGridCoordinates.x, towerGridCoordinates.y] = RoadCellOccupations.POI;
        tempGrid[craterOnePath.towerConnectionLocation.x, craterOnePath.towerConnectionLocation.y] = RoadCellOccupations.Reserved;
        tempGrid[craterTwoPath.towerConnectionLocation.x, craterTwoPath.towerConnectionLocation.y] = RoadCellOccupations.Reserved;
        tempGrid[craterThreePath.towerConnectionLocation.x, craterThreePath.towerConnectionLocation.y] = RoadCellOccupations.Reserved;
    }

    public bool CanTraverse(Vector2Int coordiante, RoadPath roadPath)
    {
        if((coordiante.x < tempGrid.GetLength(0) && coordiante.y < tempGrid.GetLength(1)) && (coordiante.x > -1 && coordiante.y > -1))
        {

            RoadCellOccupations occupation = tempGrid[coordiante.x, coordiante.y];

            if (occupation == RoadCellOccupations.Empty)
            {
                return true;
            }

            if (occupation == RoadCellOccupations.Reserved &&
                coordiante == roadPath.towerConnectionLocation)
            {
                return true;
            }

            return false;
        }
        else
        {
            return false;
        }
    }

    public List<Vector2Int> RoadExtendOptions(Vector2Int lastAddedPath, RoadPath roadPath)
    {
        List<Vector2Int> validPathOptions = new List<Vector2Int>();
        Vector2Int candidateTile = new Vector2Int();
        if (lastAddedPath.x + 1 < tempGrid.GetLength(0))
        {
            candidateTile.x = lastAddedPath.x + 1;
            candidateTile.y = lastAddedPath.y;
            if(CanTraverse(candidateTile, roadPath))
            {
                validPathOptions.Add(candidateTile);
            }
        }
        if (lastAddedPath.x - 1 > -1)
        {
            candidateTile.x = lastAddedPath.x - 1;
            candidateTile.y = lastAddedPath.y;
            if (CanTraverse(candidateTile, roadPath))
            {
                validPathOptions.Add(candidateTile);
            }
        }

        if (lastAddedPath.y + 1 < tempGrid.GetLength(1))
        {
            candidateTile.x = lastAddedPath.x;
            candidateTile.y = lastAddedPath.y + 1;
            if (CanTraverse(candidateTile, roadPath))
            {
                validPathOptions.Add(candidateTile);
            }
        }
        if (lastAddedPath.y - 1 > -1)
        {
            candidateTile.x = lastAddedPath.x;
            candidateTile.y = lastAddedPath.y - 1;
            if (CanTraverse(candidateTile, roadPath))
            {
                validPathOptions.Add(candidateTile);
            }
        }
        return validPathOptions;
    }

    //Calculates the H cost by not allowind diagonal movement, instead having to always count along 1 axis at a time
    public int CalculateHCost(Vector2Int currentNodePos, Vector2Int endNodePos)
    {
        int distanceDifference;
        distanceDifference = Mathf.Abs(currentNodePos.x - endNodePos.x);
        distanceDifference += Mathf.Abs(currentNodePos.y - endNodePos.y);
        return distanceDifference;
    }


    public void GenerateRoadPath(RoadPath roadpath)
    {
        List<PathfindingNode> openList;
        List<PathfindingNode> closedList;
        roadpath.roadGridCoordinates.Clear();

        openList = new List<PathfindingNode>();
        closedList = new List<PathfindingNode>();

        bool viablePathFound = false;

        PathfindingNode pathfindingNode = new PathfindingNode();
        pathfindingNode.currentGridPos = roadpath.parentCraterLocation;
        pathfindingNode.parentNode = null;
        pathfindingNode.gCost = 0;
        pathfindingNode.hCost = CalculateHCost(pathfindingNode.currentGridPos, roadpath.towerConnectionLocation);
        pathfindingNode.fCost = pathfindingNode.gCost + pathfindingNode.hCost;
        openList.Add(pathfindingNode);

        while (openList.Count != 0)
        {
            PathfindingNode currentNode = openList[0];
            for (int i = 1; i < openList.Count; i++)
            {
                if (currentNode.fCost > openList[i].fCost)
                {
                    currentNode = openList[i];
                }
            }
            closedList.Add(currentNode);
            openList.Remove(currentNode);
            if (currentNode.currentGridPos == roadpath.towerConnectionLocation)
            {
                ReconstructRoad(currentNode,roadpath);
                Debug.Log("Last road coordinate: " + roadpath.roadGridCoordinates[roadpath.roadGridCoordinates.Count - 1]);
                Debug.Log("Tower connection: " + roadpath.towerConnectionLocation);
                viablePathFound = true;
                break;
            }
            List<Vector2Int> possibleRoadExtensions = RoadExtendOptions(currentNode.currentGridPos, roadpath);
            foreach (Vector2Int possibleLocation in possibleRoadExtensions)
            {
                bool alreadyVisited = false;
                foreach (PathfindingNode closedNode in closedList)
                {

                    if (closedNode.currentGridPos == possibleLocation)
                    {
                        alreadyVisited = true;
                        break;
                    }
                }
                if (alreadyVisited)
                {
                    continue;
                }
                PathfindingNode candidateNode = new PathfindingNode();
                candidateNode.currentGridPos = possibleLocation;
                candidateNode.parentNode = currentNode;
                candidateNode.gCost = currentNode.gCost + 1;
                candidateNode.hCost =  CalculateHCost(candidateNode.currentGridPos, roadpath.towerConnectionLocation);
                candidateNode.fCost = candidateNode.hCost + candidateNode.gCost;
                bool alreadyInOpenList = false;
                foreach(PathfindingNode node in openList)
                {
                    if(node.currentGridPos == possibleLocation)
                    {
                        alreadyInOpenList = true;
                        if (candidateNode.gCost < node.gCost)
                        {
                            node.gCost = candidateNode.gCost;
                            node.fCost = candidateNode.gCost + candidateNode.hCost;
                            node.parentNode = currentNode;
                        }
                        break;
                    }
                }
                if (!alreadyInOpenList)
                {
                    openList.Add(candidateNode);
                }
            }
        }
        if (viablePathFound)
        {
            foreach(Vector2Int road in roadpath.roadGridCoordinates)
            {
                tempGrid[road.x, road.y] = RoadCellOccupations.Road;
            }
        }
        Debug.Log("Path ID: " + roadpath.craterID);
        Debug.Log("Crater: " + roadpath.parentCraterLocation);
        Debug.Log("Viable path: " + viablePathFound);

        if (viablePathFound)
        {
            Debug.Log("First road tile: " + roadpath.roadGridCoordinates[0]);
            Debug.Log("Last road tile: " + roadpath.roadGridCoordinates[roadpath.roadGridCoordinates.Count - 1]);
            Debug.Log("Tower connection: " + roadpath.towerConnectionLocation);
        }
        else
        {
            Debug.LogWarning("No viable path found for: " + roadpath.craterID);
        }
    }

    void ReconstructRoad(PathfindingNode destinationNode, RoadPath roadpath)
    {
        PathfindingNode node = destinationNode;
        while (node.parentNode != null)
        {
            roadpath.roadGridCoordinates.Add(node.currentGridPos);
            node = node.parentNode;
        }
        roadpath.roadGridCoordinates.Reverse();
    }

    public bool CheckRoadNeighbour(Vector2Int neighbourPosition, RoadPath roadPath)
    {
        return (roadPath.roadGridCoordinates.Contains(neighbourPosition));
    }

    public List<Direction> ListAllRoadNeighbour(Vector2Int currentPosition,RoadPath roadpath)
    {
        List<Direction> listOfRoadNeighbours = new List<Direction>();
        Vector2Int passThroughVal = new Vector2Int();

        if(currentPosition.y - 1 > -1)
        {
            passThroughVal.x = currentPosition.x;
            passThroughVal.y =  currentPosition.y - 1;
            if (CheckRoadNeighbour(passThroughVal,roadpath))
            {
                listOfRoadNeighbours.Add(Direction.north);
            }
        }
        if (currentPosition.x + 1 < gridSize)
        {
            passThroughVal.x = currentPosition.x + 1;
            passThroughVal.y = currentPosition.y;
            if (CheckRoadNeighbour(passThroughVal, roadpath))
            {
                listOfRoadNeighbours.Add(Direction.east);
            }
        }
        if (currentPosition.y + 1 < gridSize)
        {
            passThroughVal.x = currentPosition.x;
            passThroughVal.y = currentPosition.y + 1;
            if (CheckRoadNeighbour(passThroughVal, roadpath))
            {
                listOfRoadNeighbours.Add(Direction.south);
            }
        }
        if (currentPosition.x - 1 > -1)
        {
            passThroughVal.x = currentPosition.x -1;
            passThroughVal.y = currentPosition.y;
            if (CheckRoadNeighbour(passThroughVal, roadpath))
            {
                listOfRoadNeighbours.Add(Direction.west);
            }
        }
        if (roadpath.roadGridCoordinates != null && currentPosition == roadpath.roadGridCoordinates[0])
        {
            listOfRoadNeighbours.Add(TileToTileDirection(currentPosition, roadpath.parentCraterLocation));
        }
        
        if (roadpath.roadGridCoordinates != null && currentPosition == roadpath.roadGridCoordinates.Last())
        {
            listOfRoadNeighbours.Add(TileToTileDirection(currentPosition, towerGridCoordinates));
        }
        return listOfRoadNeighbours;
    }

    public Direction TileToTileDirection(Vector2Int curentTile, Vector2Int neighbourTile)
    {
        Direction tileDirection;
        if(curentTile.x != neighbourTile.x)
        {
            if(curentTile.x < neighbourTile.x)
            {
                tileDirection = Direction.east;
            }
            else
            {
                tileDirection = Direction.west;
            }
        }
        else
        {
            if (curentTile.y < neighbourTile.y)
            {
                tileDirection = Direction.south;
            }
            else
            {
                tileDirection = Direction.north;
            }
        }
        return tileDirection;
    }

    public TileType FindViableRoadTilesInList(List<Direction> directions)
    {
        TileType possibleRoad;
        int requiredNorth = TERRAIN_EDGE;
        int requiredEast = TERRAIN_EDGE;
        int requiredSouth = TERRAIN_EDGE;
        int requiredWest = TERRAIN_EDGE;

        if (directions == null || directions.Count != 2)
        {
            return null;
        }
        for (int i = 0; i < directions.Count; i++)
        {
            switch (directions[i])
            {
                case Direction.north:
                    requiredNorth = ROAD_EDGE;
                    break;
                case Direction.south:
                    requiredSouth = ROAD_EDGE;
                    break;
                case Direction.east:
                    requiredEast = ROAD_EDGE;
                    break;
                case Direction.west:
                    requiredWest = ROAD_EDGE;
                    break;
                default:
                    break;
            }
        }
        for (int j = 0; j < allPossibleTiles.Count; j++)
        {
            possibleRoad = allPossibleTiles[j];
            if (possibleRoad.north == requiredNorth && possibleRoad.south == requiredSouth
                && possibleRoad.east == requiredEast && possibleRoad.west == requiredWest)
            {
                return possibleRoad;
            }
        }
        return null;
    }

    public void AssignRoadTiles(RoadPath roadPath)
    {
        int x;
        int y;
        TileType assignedRoad;
        for (int i = 0; i < roadPath.roadGridCoordinates.Count; i++)
        {
            assignedRoad = FindViableRoadTilesInList(ListAllRoadNeighbour(roadPath.roadGridCoordinates[i],roadPath));
            x = roadPath.roadGridCoordinates[i].x;
            y = roadPath.roadGridCoordinates[i].y;
            grid[x, y].possibleTiles.Clear();
            grid[x, y].possibleTiles.Add(assignedRoad);
            grid[x, y].collapsed = true;
            collapseQueue.Enqueue(grid[x, y]);
        }
    }
}