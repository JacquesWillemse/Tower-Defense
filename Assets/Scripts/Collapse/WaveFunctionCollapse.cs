using System;
using System.Collections.Generic;
using UnityEngine;
using Unity.AI.Navigation;
using UnityEngine.AI;

public class WaveFunctionCollapse : MonoBehaviour
{
    //RoadTerrain
    public GameObject CraterTerrain;
    public GameObject RoadStraightTerrain;
    public GameObject TowerTerrain;
    public GameObject CornerRoadTerrain;

    //Terrain
    public GameObject Tile_Terrain_VarientA_Full;
    public GameObject Tile_Terrain_VarientB_Full;
    public GameObject Tile_Terrain_VarientA_Tri_VarientB_Single;
    public GameObject Tile_Terrain_VarientB_Tri_VarientA_Single;
    public GameObject Tile_Terrain_VarientA_Double_VarientB_Double;
    public GameObject Tile_Terrain_VarientB_Curve_VarientA_Curve;
    public GameObject Tile_Road_Terrain_VarientA;

    //Road Surface
    public GameObject CraterRoad;
    public GameObject RoadRoad;
    public GameObject TowerRoad;
    public GameObject CornerRoadRoad;

    GameObject tileGenerated;

    TileUnique tileUnique;

    public CollapseTest collapseTest;

    public NavMeshSurface navMeshSurface;

    public void GenerateMesh()
    {
        for (int i = 0; i < collapseTest.gridWidth; i++)
        {
            tileGenerated = null;
            for (int j = 0; j < collapseTest.gridHeight; j++)
            {
                tileGenerated = null;
                Vector3 location = new Vector3(-j * 2f, 0f, -i * 2f);
                TileType selectedTile = collapseTest.grid[i, j].possibleTiles[0];
                tileUnique = selectedTile.tileUnique;


                switch (tileUnique)
                {
                    case TileUnique.Tile_Terrain_VarientA_Full:
                        tileGenerated = Tile_Terrain_VarientA_Full;
                        break;
                    case TileUnique.Tile_Terrain_VarientB_Full:
                        tileGenerated = Tile_Terrain_VarientB_Full;
                        break;
                    case TileUnique.Tile_Terrain_VarientA_Tri_VarientB_Single:
                        tileGenerated = Tile_Terrain_VarientA_Tri_VarientB_Single;
                        break;
                    case TileUnique.Tile_Terrain_VarientB_Tri_VarientA_Single:
                        tileGenerated = Tile_Terrain_VarientB_Tri_VarientA_Single;
                        break;
                    case TileUnique.Tile_Terrain_VarientA_Double_VarientB_Double:
                        tileGenerated = Tile_Terrain_VarientA_Double_VarientB_Double;
                        break;
                    case TileUnique.Tile_Terrain_VarientB_Curve_VarientA_Curve:
                        tileGenerated = Tile_Terrain_VarientB_Curve_VarientA_Curve;
                        break;
                    case TileUnique.crater:
                        tileGenerated = CraterTerrain;
                        break;
                    case TileUnique.roadStraight:
                        tileGenerated = RoadStraightTerrain;
                        break;
                    case TileUnique.roadCorner:
                        tileGenerated = CornerRoadTerrain;
                        break;
                    case TileUnique.tower:
                        tileGenerated = TowerTerrain;
                        break;
                    default:

                        break;
                }

                if (tileGenerated != null)
                {
                    Quaternion tileRotation = Rotation(selectedTile.rotation);
                    Instantiate(tileGenerated, transform.TransformPoint(location), transform.rotation * tileRotation);
                }
            }
        }
    }

    public void GenerateRoadMeshes()
    {
        for (int i = 0; i < collapseTest.gridWidth; i++)
        {
            tileGenerated = null;
            for (int j = 0; j < collapseTest.gridHeight; j++)
            {
                tileGenerated = null;
                Vector3 location = new Vector3(-j * 2f, 0f, -i * 2f);
                TileType selectedTile = collapseTest.grid[i, j].possibleTiles[0];
                tileUnique = selectedTile.tileUnique;


                switch (tileUnique)
                {
                    case TileUnique.crater:
                        tileGenerated = CraterRoad;
                        break;
                    case TileUnique.roadStraight:
                        tileGenerated = RoadRoad;
                        break;
                    case TileUnique.roadCorner:
                        tileGenerated = CornerRoadRoad;
                        break;
                    case TileUnique.tower:
                        tileGenerated = TowerRoad;
                        break;
                    default:

                        break;
                }

                if (tileGenerated != null && tileGenerated != RoadStraightTerrain)
                {
                    Quaternion tileRotation = Rotation(selectedTile.rotation);
                    Instantiate(tileGenerated, transform.TransformPoint(location), transform.rotation * tileRotation);
                }
            }
        }
        navMeshSurface.BuildNavMesh();
    }

    public Quaternion Rotation(int rotationValue)
    {
        Quaternion prefabRotation = Quaternion.Euler(-90f, 180f, 90f);
        Quaternion gridRotation = Quaternion.Euler(0f, 90f + rotationValue, 0f);

        return gridRotation * prefabRotation;
    }
}
