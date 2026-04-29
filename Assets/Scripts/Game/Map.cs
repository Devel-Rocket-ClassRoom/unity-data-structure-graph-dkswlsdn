using UnityEngine;
using System.Linq;

public enum TileTypes
{
    Empty = -1,
    Grass = 15,
    Tree,
    Hills,
    Mountain,
    Town,
    Castle,
    Monster
}

public class Map
{
    public int rows = 0;
    public int cols = 0;

    public Tile[] tiles;
    public Tile[] CoastTiles => tiles.Where(t => t.autoTileId >= 0 && t.autoTileId < (int)TileTypes.Grass).ToArray();
    public Tile[] LandTiles => tiles.Where(t => t.autoTileId == (int)TileTypes.Grass).ToArray();
    public Tile[] TownTiles => tiles.Where(t => t.autoTileId == (int)TileTypes.Town).ToArray();
    public Tile CastleTile => tiles.Where(t => t.autoTileId == (int)TileTypes.Castle).First();


    public Tile startTile;
    public Tile castleTile;


    public void Init(int rows, int cols)
    {
        this.rows = rows;
        this.cols = cols;

        tiles = new Tile[rows * cols];

        for (int i = 0; i < tiles.Length; i++)
        {
            tiles[i] = new Tile();
            tiles[i].Id = i;
        }

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                int idx = r * cols + c;
                var adjacent = tiles[idx].adjacents;

                if (r > 0)
                {
                    adjacent[(int)Sides.Top] = tiles[idx - cols];
                }
                if (c > 0)
                {
                    adjacent[(int)Sides.Left] = tiles[idx - 1];
                }
                if (r < rows - 1)
                {
                    adjacent[(int)Sides.Bottom] = tiles[idx + cols];
                }
                if (c < cols - 1)
                {
                    adjacent[(int)Sides.Right] = tiles[idx + 1];
                }
            }
        }

        for (int i = 0; i < tiles.Length; i++)
        {
            tiles[i].UpdateAutoTileId();
            tiles[i].UpdateFowTileId();
        }
    }

    public void ShuffleTiles(Tile[] tiles)
    {
        for (int i = tiles.Length - 1; i > 0; i--)
        {
            int rand = Random.Range(0, i + 1);
            (tiles[rand], tiles[i]) = (tiles[i], tiles[rand]);
        }
    }

    public void DecorateTiles(Tile[] tiles, float percent, TileTypes tileType)
    {
        ShuffleTiles(tiles);

        int total = Mathf.FloorToInt(tiles.Length * percent);
        for (int i = 0; i < total; i++)
        {
            if (tileType == TileTypes.Empty)// || tileType == TileTypes.Mountain)
            {
                tiles[i].ClearAdjacents();
            }

            tiles[i].autoTileId = (int)tileType;
        }
    }

    public bool CreateIsland(
        float erodePercent,
        int erodeIterations,
        float lakePercent,
        float treePercent,
        float hillPercent,
        float mountainPercent,
        float townPercent,
        float monsterPercent) // Castle 1개만
    {
        for (int i = 0; i < erodeIterations; i++)
        {
            DecorateTiles(CoastTiles, erodePercent, TileTypes.Empty);
        }

        DecorateTiles(LandTiles, lakePercent, TileTypes.Empty);
        DecorateTiles(LandTiles, treePercent, TileTypes.Tree);
        DecorateTiles(LandTiles, hillPercent, TileTypes.Hills);
        DecorateTiles(LandTiles, mountainPercent, TileTypes.Mountain);
        DecorateTiles(LandTiles, townPercent, TileTypes.Town);
        DecorateTiles(LandTiles, monsterPercent, TileTypes.Monster);

        if (TownTiles.Length < 2)
        {
            for (int i = TownTiles.Length; i < 2; i++)
            {
                LandTiles[Random.Range(0, LandTiles.Length)].autoTileId = (int)TileTypes.Town;
            }
        }

        var town = TownTiles;
        ShuffleTiles(town);
        castleTile = town[0];
        town[0].autoTileId = (int)TileTypes.Castle;
        startTile = town[1];

        return true;
    }

    public void ResetPath()
    {
        for (int i = 0; i < tiles.Length; i++)
        {
            tiles[i].previous = null;
            tiles[i].pathVisited = false;
        }
    }
}
