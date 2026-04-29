using System;
using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;

public class Stage : MonoBehaviour
{
    public GameObject playerPrefab;
    private PlayerMovement player;
    public GameObject tilePrefabs;
    private GameObject[] tileObjs;

    public int mapWidth = 20;
    public int mapHeight = 20;
    public int sight = 3;

    [Range(0f, 0.9f)]
    public float erodePercent = 0.5f;
    public int erodeIterations = 2;
    [Range(0f, 0.9f)]
    public float lakePercent = 0.5f;
    [Range(0f, 0.9f)]
    public float treePercent = 0.5f;
    [Range(0f, 0.9f)]
    public float hillPercent = 0.5f;
    [Range(0f, 0.9f)]
    public float mountainPercent = 0.5f;
    [Range(0f, 0.9f)]
    public float townPercent = 0.5f;
    [Range(0f, 0.9f)]
    public float monsterPercent = 0.5f;

    public Vector2 tileSize = new Vector2(16, 16);
    public Sprite[] islandSprites;
    public Sprite[] fowSprites;

    private Map map;
    public Map Map => map;

    private Camera cam;

    private bool isCommanded = false;


    private void Awake()
    {
        cam = Camera.main;
    }

    int prevTileId = 0;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            int tryCount = 0;
            while (!ResetStage() && tryCount < 10) tryCount++;

        }
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            isCommanded = true;
        }

        if (tileObjs != null)
        {
            int currentTileId = ScreenPosToTileId(Input.mousePosition);

            if (currentTileId >= 0 && currentTileId < tileObjs.Length)
            {
                if (isCommanded)
                {
                    isCommanded = false;
                    if (AStar(player.currentTileId, currentTileId, out List<int> path))
                        player.ClickToMove(path);
                }

                if (currentTileId != prevTileId)
                {
                    tileObjs[currentTileId].transform.GetComponent<SpriteRenderer>().color = Color.green;

                    if (prevTileId >= 0 && prevTileId < tileObjs.Length)
                    {
                        tileObjs[prevTileId].transform.GetComponent<SpriteRenderer>().color = Color.white;
                    }
                }
            }

            prevTileId = currentTileId;
        }
    }


    private bool ResetStage()
    {
        map = new Map();
        map.Init(mapHeight, mapWidth);
        map.CreateIsland(
            erodePercent,
            erodeIterations,
            lakePercent,
            treePercent,
            hillPercent,
            mountainPercent,
            townPercent,
            monsterPercent);
        CreateGrid();
        CreatePlayer();

        if (!AStar(player.currentTileId, Map.CastleTile.Id, out _))
        {
            Debug.Log("경로 없음");
            return false;
        }

        return true;
    }

    private void CreatePlayer()
    {
        if (player != null)
        {
            Destroy(player.gameObject);
        }

        player = Instantiate(playerPrefab).GetComponent<PlayerMovement>();
        player.MoveTo(map.startTile.Id);
    }

    private void CreateGrid()
    {
        if (tileObjs != null)
        {
            foreach (var tile in tileObjs)
            {
                Destroy(tile.gameObject);
            }
        }

        tileObjs = new GameObject[mapWidth * mapHeight];
        var position = Vector3.zero;

        for (int i = 0; i < mapHeight; i++)
        {
            for (int j = 0; j < mapWidth; j++)
            {
                int tileId = i * mapWidth + j;

                var newGo = Instantiate(tilePrefabs, transform);
                newGo.transform.position = GetTilePos(tileId);

                tileObjs[tileId] = newGo;
                DecorateTile(tileId);
            }
        }
    }

    public void DecorateTile(int tileId)
    {
        var tile = map.tiles[tileId];
        var tileGo = tileObjs[tileId];
        var ren = tileGo.GetComponent<SpriteRenderer>();


        if (tile.isVisited)
        {
            if (tile.autoTileId != (int)TileTypes.Empty)
            {
                ren.sprite = islandSprites[tile.autoTileId];
            }
            else
            {
                ren.sprite = null;
            }
        }
        else
        {
            ren.sprite = fowSprites[tile.fowTileId];
        }
    }


    public int ScreenPosToTileId(Vector3 screenPos)
    {
        screenPos.z = Mathf.Abs(transform.position.z - cam.transform.position.z);
        return WorldPosToTileId(cam.ScreenToWorldPoint(screenPos));
    }

    public int WorldPosToTileId(Vector3 worldPos)
    {
        Vector3 startPos = new Vector3(transform.position.x - (mapWidth + 1) * 0.5f * tileSize.x, transform.position.y + (mapHeight + 1) * 0.5f * tileSize.y, 0);

        var diffX = worldPos.x - startPos.x;
        var diffY = startPos.y - worldPos.y;

        if (diffX < 0 || diffX > mapWidth * tileSize.x || diffY < 0 || diffY > mapHeight * tileSize.y)
            return -1;

        int tileX = (int)(diffX / tileSize.x);
        int tileY = (int)(diffY / tileSize.y);

        return tileY * mapWidth + tileX;
    }

    public Vector3 GetTilePos(int y, int x)
    {
        return GetTilePos(y * mapWidth + x);
    }

    public Vector3 GetTilePos(int tileId)
    {
        Vector3 startPos = new Vector3(transform.position.x - mapWidth * tileSize.x * 0.5f, transform.position.y + mapHeight * tileSize.y * 0.5f, 0);
        Vector3 addPos = new Vector3(tileSize.x * (tileId % mapWidth), -tileSize.y * (tileId / mapHeight), 0);
        return startPos + addPos;
    }

    public void UpdateFow(int tileId)
    {
        List<Tile> edgyTiles = new List<Tile>();

        for (int y = -(sight + 1); y <= (sight + 1); y++)
        {
            if (tileId + y * mapWidth < 0 || tileId + y * mapWidth >= mapHeight * mapWidth) continue;

            for (int x = -(sight + 1); x <= (sight + 1); x++)
            {
                if (tileId % mapWidth + x < 0 || tileId % mapWidth + x >= mapWidth) continue;
                else if (x == -(sight + 1) || x == (sight + 1) || y == -(sight + 1) || y == (sight + 1))
                {
                    edgyTiles.Add(Map.tiles[tileId + x + y * mapWidth]);
                    continue;
                }

                var tile = Map.tiles[tileId + x + y * mapWidth];
                if (tile != null && !tile.isVisited)
                {
                    tile.Visit();
                }

                DecorateTile(tile.Id);
            }
        }

        for (int i = 0; i < edgyTiles.Count; i++)
        {
            DecorateTile(edgyTiles[i].Id);
        }
    }

    public bool AStar(int startNode, int endNode, out List<int> path)
    {
        bool result = AStar(Map.tiles[startNode], Map.tiles[endNode], out List<int> p);
        path = p;
        return result;
    }

    public bool AStar(Tile startNode, Tile endNode, out List<int> path)
    {
        path = new List<int>();
        Map.ResetPath();

        var visited = new HashSet<int>();
        var queue = new PriorityQueue<Tile, int>();
        int[] distance = new int[Map.tiles.Length];

        for (int i = 0; i < distance.Length; i++)
        {
            distance[i] = int.MaxValue;
        }

        distance[startNode.Id] = 0;

        queue.Enqueue(startNode, 0);

        while (queue.Count > 0)
        {
            var currentNode = queue.Dequeue();
            if (currentNode.value.Equals(endNode)) { break; }
            if (visited.Contains(currentNode.value.Id)) continue;
            visited.Add(currentNode.value.Id);

            foreach (var adjacent in currentNode.value.adjacents)
            {
                if (adjacent == null || !adjacent.CanMove) continue;

                int newDist = distance[currentNode.value.Id] + adjacent.Weight;

                if (newDist < distance[adjacent.Id])
                {
                    distance[adjacent.Id] = newDist;

                    if (!visited.Contains(adjacent.Id))
                        queue.Enqueue(adjacent, newDist + Heuristic(adjacent, endNode));

                    adjacent.previous = currentNode.value;

                    if (adjacent.previous.previous == adjacent)
                    {
                        Debug.Log($"순환참조 : {adjacent.Id}, {adjacent.previous.Id}");
                    }
                }
            }
        }

        if (endNode.previous == null) { return false; }

        for (Tile node = endNode; node.previous != null; node = node.previous)
        {
            if (node.previous.previous == node)
            {
                throw new Exception("순환참조 발생");
            }
            path.Add(node.Id);
        }
        path.Add(startNode.Id);
        path.Reverse();
        return true;
    }

    private int Heuristic(Tile a, Tile b)
    {
        int ax = a.Id % mapWidth;
        int ay = a.Id / mapWidth;

        int bx = b.Id % mapWidth;
        int by = b.Id / mapWidth;

        return Mathf.Abs(ax - bx) + Mathf.Abs(ay - by);
    }
}
