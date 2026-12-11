using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.LightTransport;

public class CollapseTest : MonoBehaviour
{

    //Script to generate Mesh After the wave function is done
    public WaveFunctionCollapse waveFunctionCollapse;
    //Creates a 2D array of grid cells containg, coordinates, bool if its been collapsed or not, and a list of all possible tiles it can currently be
    public GridCell[,] grid;
    //2D array that copies reserves space for future path generation to avoid contradictions and not interfere with the WFC outcome
    public RoadCellOccupations[,] tempGrid;
    //The current variation of possible tiles
    public TileType Terrain_Varient_A_Full;
    public TileType Terrain_Varient_B_Full;
    public TileType Tile_Terrain_VarientA_Tri_VarientB_Single;
    public TileType Tile_Terrain_VarientB_Tri_VarientA_Single;
    public TileType Tile_Terrain_VarientA_Double_VarientB_Double;
    public TileType Tile_Terrain_VarientB_Curve_VarientA_Curve;

    public TileType RoadTerrain;
    public TileType CornerRoad;
    public TileType TowerMesh;
    public TileType CraterTerrain;


    public TileType RoadRoad;
    public TileType CornerRoadRoad;
    public TileType TowerRoad;
    public TileType CraterRoad;

    public TileType OldTile_Terrain_VarientA_Tri_VarientB_Single;
    public TileType OldTile_Terrain_VarientB_Tri_VarientA_Single;
    public TileType OldTile_Terrain_VarientA_Double_VarientB_Double;
    public TileType OldTile_Terrain_VarientB_Curve_VarientA_Curve;


    public TileType OldRoadRoad;
    public TileType OldCornerRoadRoad;
    public TileType OldTowerRoad;
    public TileType OldCraterRoad;

    //keeps info of initial tiles that have the same ID value for each side
    public TileType OldRoadTerrain;
    public TileType OldCornerRoad;
    public TileType OldCraterTerrain;
    public TileType OldTowerMesh;

    //this list gets filled with all the possible tiles a cell can be as well as their rotated varients where relevent 
    public List<TileType> allPossibleTiles = new List<TileType>();
    public List<TileType> roadPossibilities = new List<TileType>();
    public List<TileType> navmeshRoad = new List<TileType>();

    //determines the size of the grid, it will be a square of whatever value is selected
    public int gridSize;
    public int gridWidth;
    public int gridHeight;  

    //Tile ID's of prefabs
    int ROAD_EDGE = 2;
    int TERRAIN_EDGE_A = 1;
    int TERRAIN_EDGE_B = 3;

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

    Direction craterEntranceDirection;
    Direction craterOneEntranceDirection;
    Direction craterTwoEntranceDirection;
    Direction craterThreeEntranceDirection;
    int currentCrater = 1;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //creates a tile template for Tiles that have the same IDs for every side
        //gives its initial rotation, what parent group it belongs to, the unique tile name, and then assigns the Tile Id's to every side to use in future
        Terrain_Varient_A_Full = PopulateTile(rotationNorth, TileParentGroup.Terrain, TileUnique.Tile_Terrain_VarientA_Full, TERRAIN_EDGE_A, TERRAIN_EDGE_A, TERRAIN_EDGE_A, TERRAIN_EDGE_A);
        Terrain_Varient_B_Full = PopulateTile(rotationNorth, TileParentGroup.Terrain, TileUnique.Tile_Terrain_VarientB_Full, TERRAIN_EDGE_B, TERRAIN_EDGE_B, TERRAIN_EDGE_B, TERRAIN_EDGE_B);
        TowerMesh = PopulateTile(rotationNorth,TileParentGroup.Tower, TileUnique.tower, ROAD_EDGE, TERRAIN_EDGE_A, ROAD_EDGE, ROAD_EDGE);
        OldTowerMesh = TowerMesh;

        TowerRoad = PopulateTile(rotationNorth, TileParentGroup.Tower, TileUnique.tower, ROAD_EDGE, TERRAIN_EDGE_A, ROAD_EDGE, ROAD_EDGE);
        OldTowerRoad = TowerRoad;

        for (int i = 0; i < 4; i++)
        {

            switch (i)
            {
                //creates a tile template for Tiles that have different ID's when rotated
                //gives its initial rotation, what parent group it belongs to, the unique tile name, and then assigns the Tile Id's to every side
                case 0:
                    RoadTerrain = PopulateTile(rotationNorth, TileParentGroup.Road, TileUnique.roadStraight, TERRAIN_EDGE_A, ROAD_EDGE, TERRAIN_EDGE_A, ROAD_EDGE);
                    OldRoadTerrain = RoadTerrain;

                    Tile_Terrain_VarientA_Double_VarientB_Double = PopulateTile(rotationNorth, TileParentGroup.Terrain, TileUnique.Tile_Terrain_VarientA_Double_VarientB_Double, TERRAIN_EDGE_A, TERRAIN_EDGE_B, TERRAIN_EDGE_A, TERRAIN_EDGE_B);
                    OldTile_Terrain_VarientA_Double_VarientB_Double = Tile_Terrain_VarientA_Double_VarientB_Double;
                    Tile_Terrain_VarientA_Tri_VarientB_Single = PopulateTile(rotationNorth, TileParentGroup.Terrain, TileUnique.Tile_Terrain_VarientA_Tri_VarientB_Single, TERRAIN_EDGE_A, TERRAIN_EDGE_B, TERRAIN_EDGE_A, TERRAIN_EDGE_A);
                    OldTile_Terrain_VarientA_Tri_VarientB_Single = Tile_Terrain_VarientA_Tri_VarientB_Single;
                    Tile_Terrain_VarientB_Tri_VarientA_Single = PopulateTile(rotationNorth, TileParentGroup.Terrain, TileUnique.Tile_Terrain_VarientB_Tri_VarientA_Single, TERRAIN_EDGE_B, TERRAIN_EDGE_A, TERRAIN_EDGE_B, TERRAIN_EDGE_B);
                    OldTile_Terrain_VarientB_Tri_VarientA_Single = Tile_Terrain_VarientB_Tri_VarientA_Single;
                    Tile_Terrain_VarientB_Curve_VarientA_Curve = PopulateTile(rotationNorth, TileParentGroup.Terrain, TileUnique.Tile_Terrain_VarientB_Curve_VarientA_Curve, TERRAIN_EDGE_A, TERRAIN_EDGE_A, TERRAIN_EDGE_B, TERRAIN_EDGE_B);
                    OldTile_Terrain_VarientB_Curve_VarientA_Curve = Tile_Terrain_VarientB_Curve_VarientA_Curve;

                    CornerRoad = PopulateTile(rotationNorth, TileParentGroup.Road, TileUnique.roadCorner, TERRAIN_EDGE_A, ROAD_EDGE, ROAD_EDGE, TERRAIN_EDGE_A);
                    OldCornerRoad = CornerRoad;
                    CornerRoadRoad = PopulateTile(rotationNorth, TileParentGroup.Road, TileUnique.roadCorner, TERRAIN_EDGE_A, ROAD_EDGE, ROAD_EDGE, TERRAIN_EDGE_A);
                    OldCornerRoadRoad = CornerRoadRoad;

                    TowerMesh = PopulateTile(rotationNorth, TileParentGroup.Tower, TileUnique.tower, ROAD_EDGE, TERRAIN_EDGE_A, ROAD_EDGE, ROAD_EDGE);
                    OldTowerMesh = TowerMesh;
                    TowerRoad = PopulateTile(rotationNorth, TileParentGroup.Tower, TileUnique.tower, ROAD_EDGE, TERRAIN_EDGE_A, ROAD_EDGE, ROAD_EDGE);
                    OldTowerRoad = TowerRoad;

                    CraterTerrain = PopulateTile(rotationNorth, TileParentGroup.Road, TileUnique.crater, TERRAIN_EDGE_A, ROAD_EDGE, TERRAIN_EDGE_A, TERRAIN_EDGE_A);
                    OldCraterTerrain = CraterTerrain;
                    CraterRoad = PopulateTile(rotationNorth, TileParentGroup.Road, TileUnique.crater, TERRAIN_EDGE_A, ROAD_EDGE, TERRAIN_EDGE_A, TERRAIN_EDGE_A);
                    OldCraterRoad = CraterRoad;
                    break;
                case 1:
                    OldTile_Terrain_VarientA_Tri_VarientB_Single = ReCalculateRotation(OldTile_Terrain_VarientA_Tri_VarientB_Single, rotationEast);
                    OldTile_Terrain_VarientB_Tri_VarientA_Single = ReCalculateRotation(OldTile_Terrain_VarientB_Tri_VarientA_Single, rotationEast);
                    OldTile_Terrain_VarientA_Double_VarientB_Double = ReCalculateRotation(OldTile_Terrain_VarientA_Double_VarientB_Double, rotationEast);
                    OldTile_Terrain_VarientB_Curve_VarientA_Curve = ReCalculateRotation(OldTile_Terrain_VarientB_Curve_VarientA_Curve, rotationEast);

                    RoadTerrain = ReCalculateRotation(OldRoadTerrain, rotationEast);
                    CornerRoad = ReCalculateRotation(OldCornerRoad, rotationEast);
                    TowerMesh = ReCalculateRotation(OldTowerMesh, rotationEast);
                    CraterTerrain = ReCalculateRotation(OldCraterTerrain, rotationEast);

                    RoadRoad = ReCalculateRotation(OldRoadRoad, rotationEast);
                    CornerRoadRoad = ReCalculateRotation(OldCornerRoadRoad, rotationEast);
                    TowerRoad = ReCalculateRotation(OldTowerRoad, rotationEast);
                    CraterRoad = ReCalculateRotation(OldCraterRoad, rotationEast);
                    break;
                case 2:
                    OldTile_Terrain_VarientA_Tri_VarientB_Single = ReCalculateRotation(OldTile_Terrain_VarientA_Tri_VarientB_Single, rotationWest);
                    OldTile_Terrain_VarientB_Tri_VarientA_Single = ReCalculateRotation(OldTile_Terrain_VarientB_Tri_VarientA_Single, rotationWest);
                    OldTile_Terrain_VarientB_Curve_VarientA_Curve = ReCalculateRotation(OldTile_Terrain_VarientB_Curve_VarientA_Curve, rotationWest);



                    CornerRoad = ReCalculateRotation(OldCornerRoad, rotationWest);
                    TowerMesh = ReCalculateRotation(OldTowerMesh, rotationWest);
                    CraterTerrain = ReCalculateRotation(OldCraterTerrain, rotationWest);

                    CornerRoadRoad = ReCalculateRotation(OldCornerRoadRoad, rotationWest);
                    TowerRoad = ReCalculateRotation(OldTowerRoad, rotationWest);
                    CraterRoad = ReCalculateRotation(OldCraterRoad, rotationWest);
                    break;
                case 3:
                    Tile_Terrain_VarientA_Tri_VarientB_Single = ReCalculateRotation(OldTile_Terrain_VarientA_Tri_VarientB_Single, rotationSouth);
                    Tile_Terrain_VarientB_Tri_VarientA_Single = ReCalculateRotation(OldTile_Terrain_VarientB_Tri_VarientA_Single, rotationSouth);
                    Tile_Terrain_VarientB_Curve_VarientA_Curve = ReCalculateRotation(OldTile_Terrain_VarientB_Curve_VarientA_Curve, rotationSouth);



                    CornerRoad = ReCalculateRotation(OldCornerRoad, rotationSouth);
                    TowerMesh = ReCalculateRotation(OldTowerMesh, rotationSouth);
                    CraterTerrain = ReCalculateRotation(OldCraterTerrain, rotationSouth);

                    CornerRoadRoad = ReCalculateRotation(OldCornerRoadRoad, rotationSouth);
                    TowerRoad = ReCalculateRotation(OldTowerRoad, rotationSouth);
                    CraterRoad = ReCalculateRotation(OldCraterRoad, rotationSouth);
                    break;
                default:

                    break;
            }
            if (i < 2)
            {
                //tiles that share 2 ID's where the same ID is opposite each other doesnt have to be added twice as they can be rotated
                //for the opposite axis
                //allPossibleTiles.Add(verticalRoad);
                roadPossibilities.Add(RoadTerrain);
                allPossibleTiles.Add(OldTile_Terrain_VarientA_Double_VarientB_Double);
                navmeshRoad.Add(RoadRoad);
            }
            roadPossibilities.Add(CornerRoad);
            //allPossibleTiles.Add(Tile_Terrain_VarientB_Curve_VarientA_Curve);
            navmeshRoad.Add(CornerRoadRoad);
        }
        //adds the tile to the list of possible tiles
        allPossibleTiles.Add(Terrain_Varient_A_Full);
        allPossibleTiles.Add(Terrain_Varient_B_Full);
        allPossibleTiles.Add(Tile_Terrain_VarientA_Tri_VarientB_Single);
        allPossibleTiles.Add(Tile_Terrain_VarientB_Tri_VarientA_Single);


        //instantiates a new GridCell class, squared from gridsize
        grid = new GridCell[gridWidth, gridHeight];
        tempGrid = new RoadCellOccupations[gridWidth, gridHeight];

        //Instantiates every cell with a gridcell and provides value for its location in the cell and all possible varients it can be
        // each cell has its own list of possible tiles
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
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

        GenerateRoadPath(craterOnePath, craterOneGridCoordinates, craterOneTowerConnection, CraterID.CraterOne);
        GenerateRoadPath(craterTwoPath, craterTwoGridCoordinates, craterTwoTowerConnection, CraterID.CraterTwo);
        GenerateRoadPath(craterThreePath, craterThreeGridCoordinates, craterThreeTowerConnection, CraterID.CraterThree);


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
                        Debug.LogError($"Contradiction at ({gridCell.gridX}, {gridCell.gridY})");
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
                if (gridCell.gridY < gridHeight - 1)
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
                        Debug.LogError($"Contradiction at ({gridCell.gridX}, {gridCell.gridY})");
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
                        Debug.LogError($"Contradiction at ({gridCell.gridX}, {gridCell.gridY})");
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
                if (gridCell.gridX < gridWidth - 1)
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
                        Debug.LogError($"Contradiction at ({gridCell.gridX}, {gridCell.gridY})");
                        contradictionFound = true;

                        if (grid[gridCell.gridX + 1, gridCell.gridY].possibleTiles.Count == 0)
                        {
                            Debug.Log("East tile has 0 possibilities");
                            Debug.LogError($"Contradiction at ({gridCell.gridX}, {gridCell.gridY})");
                            Debug.Log($"Current cell: ({gridCell.gridX}, {gridCell.gridY})");

                            Debug.Log($"East neighbour: ({gridCell.gridX + 1}, {gridCell.gridY})");

                            Debug.Log("Current cell possible tiles:");

                            foreach (TileType tile in gridCell.possibleTiles)
                            {
                                Debug.Log($"{tile.tileUnique} Rotation: {tile.rotation} | N:{tile.north} E:{tile.east} S:{tile.south} W:{tile.west}");
                            }
                            contradictionFound = true;
                            break;
                        }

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
            waveFunctionCollapse.GenerateRoadMeshes();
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
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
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
        int gridThrirdWidth = gridWidth / 3;
        int gridThrirdHeight = gridHeight / 3;
        int buffer = 2;

        if (row == 2 && column == 2)
        {
            int TowerRotationVal = UnityEngine.Random.Range(1, 5);

            POECoordinates[0] = UnityEngine.Random.Range(gridThrirdWidth + buffer, gridWidth - gridThrirdWidth - buffer);
            POECoordinates[1] = UnityEngine.Random.Range(gridThrirdHeight + buffer, gridHeight - gridThrirdHeight - buffer);

            switch (TowerRotationVal)
            {
                case 1: //0
                    TowerMesh = ReCalculateRotation(OldTowerMesh, rotationNorth);
                    towerDirection = Direction.north;
                    break;
                case 2: // 90
                    TowerMesh = ReCalculateRotation(OldTowerMesh, rotationEast);
                    towerDirection = Direction.east;
                    break;
                case 3: // 180
                    TowerMesh = ReCalculateRotation(OldTowerMesh, rotationSouth);
                    towerDirection = Direction.south;
                    break;
                case 4: // 270
                    TowerMesh = ReCalculateRotation(OldTowerMesh, rotationWest);
                    towerDirection = Direction.west;
                    break;
                default:
                    break;
            }
            grid[POECoordinates[0], POECoordinates[1]].possibleTiles.Clear();
            grid[POECoordinates[0], POECoordinates[1]].possibleTiles.Add(TowerMesh);
            grid[POECoordinates[0], POECoordinates[1]].collapsed = true;
            collapseQueue.Enqueue(grid[POECoordinates[0], POECoordinates[1]]);

            towerPlaced = true;
            towerRotation = TowerRotationVal;
            Debug.Log("Tower Rotation Value: " + towerRotation);
        }
        else
        {
            int tempGridMargin = 3;
            switch (row)
            {
                case 1:
                    POECoordinates[0] = UnityEngine.Random.Range(1 , gridThrirdHeight - buffer);
                    break;
                case 2:
                    POECoordinates[0] = UnityEngine.Random.Range(gridThrirdHeight + 1 , gridHeight - gridThrirdHeight - buffer);
                    break;
                case 3:
                    POECoordinates[0] = UnityEngine.Random.Range(gridHeight - gridThrirdHeight + 1 , gridHeight - buffer);
                    break;
                default:
                    break;
            }
            switch (column)
            {
                case 1:
                    POECoordinates[1] = UnityEngine.Random.Range(1 , gridThrirdWidth - buffer);
                    break;
                case 2:
                    POECoordinates[1] = UnityEngine.Random.Range(gridThrirdWidth + 1 , gridWidth - gridThrirdWidth - buffer);
                    break;
                case 3:
                    POECoordinates[1] = UnityEngine.Random.Range(gridWidth - gridThrirdWidth + 1 , gridWidth - buffer);
                    break;
                default:
                    break;
            }

            grid[POECoordinates[0], POECoordinates[1]].possibleTiles.Clear();
            TileType craterTile = RandomCraterRotation(out craterEntranceDirection);

            switch (currentCrater)
            {
                case 1: //Crater One
                    craterOneEntranceDirection = craterEntranceDirection;
                    Debug.Log(craterOneEntranceDirection);
                    currentCrater++;
                    break;
                case 2: // Crater Two
                    craterTwoEntranceDirection = craterEntranceDirection;
                    Debug.Log(craterTwoEntranceDirection);
                    currentCrater++;
                    break;
                case 3: // Crater Three
                    craterThreeEntranceDirection = craterEntranceDirection;
                    Debug.Log(craterThreeEntranceDirection);
                    break;
                default:
                    craterOneEntranceDirection = craterEntranceDirection;
                    break;
            }




            grid[POECoordinates[0], POECoordinates[1]].possibleTiles.Add(craterTile);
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
                craterOneGridCoordinates = FindPOILocation(3, 1);

                //crater Two
                craterTwoGridCoordinates = FindPOILocation(3, 3);

                //crater Three
                craterThreeGridCoordinates = FindPOILocation(1, 2);
                Debug.Log("Executing 0 degree POI placement");
                break;
            case 2: // 90
                //crater One
                craterOneGridCoordinates = FindPOILocation(3, 3);

                //crater Two
                craterTwoGridCoordinates = FindPOILocation(1, 3);

                //Crater Three
                craterThreeGridCoordinates = FindPOILocation(2, 1);
                Debug.Log("Executing 90 degree POI placement");
                break;
            case 3: // 180
                //crater One
                craterOneGridCoordinates = FindPOILocation(1, 2);

                //crater Two
                craterTwoGridCoordinates = FindPOILocation(1, 1);

                //Crater Three
                craterThreeGridCoordinates = FindPOILocation(3, 2);
                Debug.Log("Executing 180 degree POI placement");
                break;
            case 4: //270
                //crater One
                craterOneGridCoordinates = FindPOILocation(1, 1);

                //crater Two
                craterTwoGridCoordinates = FindPOILocation(3, 1);

                //Crater Three
                craterThreeGridCoordinates = FindPOILocation(2, 3);
                Debug.Log("Executing 270 degree POI placement");
                break;
            default:
                break;
        }

        craterOneTowerConnection = CalculateEndPointLocation(towerGridCoordinates.x,towerGridCoordinates.y, towerDirection, CraterID.CraterOne);
        craterTwoTowerConnection = CalculateEndPointLocation(towerGridCoordinates.x,towerGridCoordinates.y, towerDirection, CraterID.CraterTwo);
        craterThreeTowerConnection = CalculateEndPointLocation(towerGridCoordinates.x,towerGridCoordinates.y, towerDirection, CraterID.CraterThree);

    }

    public TileType RandomCraterRotation(out Direction entranceDirection)
    {
        int CraterRotationVal = UnityEngine.Random.Range(1, 5);
        switch (CraterRotationVal)
        {
            case 1: //0
                CraterTerrain = ReCalculateRotation(OldCraterTerrain, rotationNorth);
                entranceDirection = Direction.east;
                break;
            case 2: // 90
                CraterTerrain = ReCalculateRotation(OldCraterTerrain, rotationEast);
                entranceDirection = Direction.south;
                break;
            case 3: // 180
                CraterTerrain = ReCalculateRotation(OldCraterTerrain, rotationSouth);
                entranceDirection = Direction.west;
                break;
            case 4: // 270
                CraterTerrain = ReCalculateRotation(OldCraterTerrain, rotationWest);
                entranceDirection = Direction.north;
                break;
            default:
                CraterTerrain      = ReCalculateRotation(OldCraterTerrain, rotationEast);
                entranceDirection = Direction.west;
                break;
        }

        return CraterTerrain;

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
                        towerConnectionLocation = new Vector2Int(x , y - 1);
                        break;
                    case CraterID.CraterTwo:
                        towerConnectionLocation = new Vector2Int(x, y + 1);
                        break;
                    case CraterID.CraterThree:
                        towerConnectionLocation = new Vector2Int(x - 1, y);
                        break;
                    default:
                        break;
                }
                break;
            case Direction.east: // 90
                switch (craterId)
                {
                    case CraterID.CraterOne:
                        towerConnectionLocation = new Vector2Int(x + 1, y);
                        break;
                    case CraterID.CraterTwo:
                        towerConnectionLocation = new Vector2Int(x - 1, y);
                        break;
                    case CraterID.CraterThree:
                        towerConnectionLocation = new Vector2Int(x , y - 1);
                        break;
                    default:
                        break;
                }
                break;
            case Direction.south: // 180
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
            case Direction.west: //270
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
                craterOnePath.towerHookupDirection = Direction.north;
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

    }

    public void PopulateTempGrid()
    {
        tempGrid[craterOneGridCoordinates.x, craterOneGridCoordinates.y] = RoadCellOccupations.POI;
        tempGrid[craterTwoGridCoordinates.x, craterTwoGridCoordinates.y] = RoadCellOccupations.POI;
        tempGrid[craterThreeGridCoordinates.x, craterThreeGridCoordinates.y] = RoadCellOccupations.POI;
        tempGrid[towerGridCoordinates.x, towerGridCoordinates.y] = RoadCellOccupations.POI;
    }

    //Calculates the H cost by not allowind diagonal movement, instead having to always count along 1 axis at a time
    public int CalculateHCost(Vector2Int currentNodePos, Vector2Int endNodePos)
    {
        int distanceDifference;
        distanceDifference = Mathf.Abs(currentNodePos.x - endNodePos.x);
        distanceDifference += Mathf.Abs(currentNodePos.y - endNodePos.y);
        return distanceDifference;
    }

    public int CalculateGCost(Vector2Int currentNodePos, Vector2Int startNodePos)
    {
        int distanceDifference;
        distanceDifference = Mathf.Abs(currentNodePos.x - startNodePos.x);
        distanceDifference += Mathf.Abs(currentNodePos.y - startNodePos.y);
        return distanceDifference;
    }

    public void GenerateRoadPath(RoadPath roadPath, Vector2Int startPoint, Vector2Int endPoint, CraterID craterID)
    {
        Direction craterDirection = Direction.east;
        switch (craterID)
        {
            case CraterID.CraterOne:
                craterDirection = craterOneEntranceDirection;
                break;
            case CraterID.CraterTwo:
                craterDirection = craterTwoEntranceDirection;
                break;
            case CraterID.CraterThree:
                craterDirection = craterThreeEntranceDirection;
                break;
            default:
                break;
        }
        Debug.Log($"{craterID} crater position: {startPoint}");
        Debug.Log($"{craterID} stored direction: {craterDirection}");

        //Find Starting Coordinate
        Vector2Int addedTile = new Vector2Int();
        switch (craterDirection)
        {
            case Direction.east:
                if (startPoint.x + 1 < gridWidth)
                {
                    addedTile.x = startPoint.x + 1;
                    addedTile.y = startPoint.y;
                    roadPath.roadGridCoordinates.Add(addedTile);
                }
                break;
            case Direction.west:
                if (startPoint.x - 1 > -1)
                {
                    addedTile.x = startPoint.x - 1;
                    addedTile.y = startPoint.y;
                    roadPath.roadGridCoordinates.Add(addedTile);
                }
                break;
            case Direction.north:
                if (startPoint.y - 1 > -1)
                {
                    addedTile.x = startPoint.x;
                    addedTile.y = startPoint.y - 1;
                    roadPath.roadGridCoordinates.Add(addedTile);
                }
                break;
            case Direction.south:
                if (startPoint.y + 1 < gridHeight)
                {
                    addedTile.x = startPoint.x;
                    addedTile.y = startPoint.y + 1;
                    roadPath.roadGridCoordinates.Add(addedTile);
                }
                break;
            default:
                break;
        }

        Debug.Log($"{craterID} first road position: {addedTile}");
        //open list is for nodes not evaluated yet
        List<PathfindingNode> openList = new List<PathfindingNode>();
        //closed list is for nodes evaluated
        List<PathfindingNode> closedList = new List<PathfindingNode>();
        //initialise the first node, which is the first viable road piece outside the starting point
        PathfindingNode firstNode = new PathfindingNode();
        firstNode.currentGridPos = addedTile;
        firstNode.parentNode = null;
        firstNode.gCost = 0;
        firstNode.hCost = CalculateHCost(firstNode.currentGridPos, endPoint);
        firstNode.fCost = firstNode.gCost + firstNode.hCost;
        openList.Add(firstNode);
        PathfindingNode currentNode = new PathfindingNode();

        bool pathFound = false;
        bool POIAdded = false;

        while (openList.Count != 0)
        {
            currentNode = openList[0];
            bool neighbourFound = false;
            bool neighbourInOpenList = false;

            for (int i = 1; i < openList.Count; i++)
            {
                if (currentNode.fCost > openList[i].fCost)
                {
                    currentNode = openList[i];
                }
            }
            openList.Remove(currentNode);
            closedList.Add(currentNode);
            if(currentNode.currentGridPos == endPoint)
            {
                pathFound = true;

                if (!POIAdded)
                {
                    PathfindingNode chosenPOITile = openList[UnityEngine.Random.Range(0, openList.Count())];
                    tempGrid[chosenPOITile.currentGridPos.x, chosenPOITile.currentGridPos.y] = RoadCellOccupations.POI;
                }
                POIAdded = true;

                break;
            }
            List<Vector2Int> neighbourTiles = ListAllNeighbours(currentNode.currentGridPos);
            for (int i = 0; i < neighbourTiles.Count; i++)
            {
                int distanceFromTower = Mathf.Abs(neighbourTiles[i].x - towerGridCoordinates.x) + Mathf.Abs(neighbourTiles[i].y - towerGridCoordinates.y);

                if (distanceFromTower == 1 && neighbourTiles[i] != endPoint)
                {
                    continue;
                }
                for (int j = 0; j < closedList.Count; j++)
                {
                    if (neighbourTiles[i] == closedList[j].currentGridPos)
                    {
                        neighbourFound = true;
                        break;
                    }
                }
                for (int j = 0; j < openList.Count; j++)
                {
                    if (neighbourTiles[i] == openList[j].currentGridPos)
                    {
                        neighbourFound = true;
                        neighbourInOpenList = true;
                        int newGCost = currentNode.gCost + 1;

                        if (newGCost < openList[j].gCost)
                        {
                            openList[j].parentNode = currentNode;
                            openList[j].gCost = newGCost;
                            openList[j].fCost = newGCost + openList[j].hCost;
                        }

                        break;
                    }
                }
                if(!neighbourFound)
                {
                    PathfindingNode addNeighbour = new PathfindingNode();
                    addNeighbour.currentGridPos = neighbourTiles[i];
                    addNeighbour.parentNode = currentNode;
                    addNeighbour.gCost = currentNode.gCost + 1;
                    addNeighbour.hCost = CalculateHCost(addNeighbour.currentGridPos, endPoint);
                    addNeighbour.fCost = addNeighbour.gCost + addNeighbour.hCost;
                    openList.Add(addNeighbour);
                }
                neighbourFound = false;

            }
        }
        if (pathFound)
        {
            List<Vector2Int> reconstructedPath = new List<Vector2Int>();
            PathfindingNode tempNode = currentNode;
            //reconstructedPath.Add(tempNode.currentGridPos);
            while (tempNode.parentNode != null)
            {
                reconstructedPath.Add(tempNode.currentGridPos);
                tempNode = tempNode.parentNode;
            }
            reconstructedPath.Add(tempNode.currentGridPos);
            reconstructedPath.Reverse();
            ;
            roadPath.roadGridCoordinates.Clear();
            roadPath.roadGridCoordinates.AddRange(reconstructedPath);
            Debug.Log($"CraterOne complete path: {string.Join(" -> ", reconstructedPath)}");

            for (int i = 0; i < reconstructedPath.Count; i++)
            {
                Vector2Int roadPosition = reconstructedPath[i];

                grid[roadPosition.x, roadPosition.y].possibleTiles.Clear();
                ;
                ReturnRoadPiece(reconstructedPath, i, startPoint,endPoint);
                grid[roadPosition.x, roadPosition.y].possibleTiles.Add(ReturnRoadPiece(reconstructedPath, i, startPoint, endPoint));
                grid[roadPosition.x, roadPosition.y].collapsed = true;
                collapseQueue.Enqueue(grid[roadPosition.x, roadPosition.y]);
                tempGrid[roadPosition.x, roadPosition.y] = RoadCellOccupations.Road;
            }
        }
        else
        {
            Debug.LogWarning("A* could not find a path to the destination.");
        }
        Debug.Log($"{roadPath.roadGridCoordinates.Count} cells in {craterID} path");
    }

    public List<Vector2Int> ListAllNeighbours(Vector2Int nodePosition)
    {
        List<Vector2Int> returnValues = new List<Vector2Int>();
        Vector2Int validNeighbour = new Vector2Int();
        if (nodePosition.x + 1 < gridWidth)
        {
            if (tempGrid[nodePosition.x + 1, nodePosition.y] == RoadCellOccupations.Empty)
            {
                validNeighbour.x = nodePosition.x + 1;
                validNeighbour.y = nodePosition.y;
                returnValues.Add(validNeighbour);
            }
        }
        if (nodePosition.x - 1 > -1)
        {
            if (tempGrid[nodePosition.x - 1, nodePosition.y] == RoadCellOccupations.Empty)
            {
                validNeighbour.x = nodePosition.x - 1;
                validNeighbour.y = nodePosition.y;
                returnValues.Add(validNeighbour);
            }
        }
        if (nodePosition.y + 1 < gridHeight)
        {
            if (tempGrid[nodePosition.x, nodePosition.y + 1] == RoadCellOccupations.Empty)
            {
                validNeighbour.x = nodePosition.x;
                validNeighbour.y = nodePosition.y + 1;
                returnValues.Add(validNeighbour);
            }
        }
        if (nodePosition.y - 1 > -1)
        {
            if (tempGrid[nodePosition.x, nodePosition.y - 1] == RoadCellOccupations.Empty)
            {
                validNeighbour.x = nodePosition.x;
                validNeighbour.y = nodePosition.y - 1;
                returnValues.Add(validNeighbour);
            }
        }
        return returnValues;
    }

    public TileType ReturnRoadPiece(List<Vector2Int> roadPath, int currentIndex, Vector2Int startPoint, Vector2Int endPoint)
    {
        Vector2Int previousNodePos;
        Vector2Int nextNodePos;

        Direction incomingDirection = Direction.north;
        Direction outgoingDirection = Direction.south;



        if (currentIndex > 0)
        {
            previousNodePos = roadPath[currentIndex - 1];
        }
        else
        {
            previousNodePos = startPoint;
        }
        if (currentIndex < roadPath.Count() - 1)
        {
            nextNodePos = roadPath[currentIndex + 1];
        }
        else
        {
            nextNodePos = towerGridCoordinates;
        }

        if(previousNodePos.x < roadPath[currentIndex].x)
        {
            incomingDirection = Direction.west;
        }else if(previousNodePos.x > roadPath[currentIndex].x)
        {
            incomingDirection = Direction.east;
        }
        else if (previousNodePos.y < roadPath[currentIndex].y)
        {
            incomingDirection = Direction.north;
        }
        else if (previousNodePos.y > roadPath[currentIndex].y)
        {
            incomingDirection = Direction.south;
        }


        if (nextNodePos.x < roadPath[currentIndex].x)
        {
            outgoingDirection = Direction.west;
        }
        else if (nextNodePos.x > roadPath[currentIndex].x)
        {
            outgoingDirection = Direction.east;
        }
        else if (nextNodePos.y < roadPath[currentIndex].y)
        {
            outgoingDirection = Direction.north;
        }
        else if (nextNodePos.y > roadPath[currentIndex].y)
        {
            outgoingDirection = Direction.south;
        }

        List<TileType> wfcRoadPiece = new List<TileType>(roadPossibilities);

        Direction currentDirection = incomingDirection;


        for (int i =0; i < 2; i++)
        {
            switch (currentDirection)
            {
                case Direction.east:
                    for (int j = 0; j < wfcRoadPiece.Count; j++)
                    {
                        if (wfcRoadPiece[j].east != ROAD_EDGE)
                        {
                            wfcRoadPiece.Remove(wfcRoadPiece[j]);
                            j--;
                        }
                    }
                    break;
                case Direction.west:
                    for (int j = 0; j < wfcRoadPiece.Count; j++)
                    {
                        if (wfcRoadPiece[j].west != ROAD_EDGE)
                        {
                            wfcRoadPiece.Remove(wfcRoadPiece[j]);
                            j--;
                        }
                    }
                    break;
                case Direction.north:
                    for (int j = 0; j < wfcRoadPiece.Count; j++)
                    {
                        if (wfcRoadPiece[j].north != ROAD_EDGE)
                        {
                            wfcRoadPiece.Remove(wfcRoadPiece[j]);
                            j--;
                        }
                    }
                    break;
                case Direction.south:
                    for (int j = 0; j < wfcRoadPiece.Count; j++)
                    {
                        if (wfcRoadPiece[j].south != ROAD_EDGE)
                        {
                            wfcRoadPiece.Remove(wfcRoadPiece[j]);
                            j--;
                        }
                    }
                    break;
                default:
                    break;
            }
            currentDirection = outgoingDirection;
        }

        Debug.Log($"Incoming: {incomingDirection}");
        Debug.Log($"Outgoing: {outgoingDirection}");
        Debug.Log($"Remaining pieces: {wfcRoadPiece.Count}");
        return (wfcRoadPiece[0]);
    }
}