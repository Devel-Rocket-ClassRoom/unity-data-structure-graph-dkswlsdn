using UnityEngine;

public enum Sides
{
    None = -1,
    Top,
    Left,
    Right,
    Bottom,
}

public class Tile
{
    public int Id;
    public Tile[] adjacents = new Tile[4];
    public int autoTileId;
    public int fowTileId;

    public Tile previous;
    public bool pathVisited;

    public bool isVisited = false;

    public bool CanMove => autoTileId != (int)TileTypes.Empty && autoTileId != (int)TileTypes.Mountain;
    public int Weight
    {
        get
        {
            switch ((TileTypes)autoTileId)
            {
                case TileTypes.Empty:
                case TileTypes.Mountain:
                    return int.MaxValue;
                case TileTypes.Tree:
                    return 2;
                case TileTypes.Hills:
                    return 4;
                case TileTypes.Town:
                    return 1;
                case TileTypes.Castle:
                    return 1;
                case TileTypes.Monster:
                    return 1;
                default:
                    return 1;
            }
        }
    }

    public void UpdateAutoTileId()
    {
        autoTileId = 0;

        for (int i = 0; i < adjacents.Length; i++)
        {
            if (adjacents[i] == null || !adjacents[i].CanMove) continue;

            autoTileId |= 1 << i;
        }
    }

    public void UpdateFowTileId()
    {
        fowTileId = 0b1111;

        for (int i = 0; i < adjacents.Length; i++)
        {
            if (adjacents[i] != null && adjacents[i].isVisited)
            {
                fowTileId &= ~(1 << i);
            }
        }
    }

    public void RemoveAdjacents(Tile tile)
    {
        if (tile == null) return;

        for (int i = 0; i < adjacents.Length; i++)
        {
            if (adjacents[i] != null && adjacents[i].Id == tile.Id)
            {
                var temp = adjacents[i];
                adjacents[i] = null;
                temp.RemoveAdjacents(this);
                UpdateAutoTileId();
                break;
            }
        }
    }

    public void ClearAdjacents()
    {
        for (int i = 0;i < adjacents.Length;i++)
        {
            if (adjacents[i] != null)
            {
                adjacents[i].RemoveAdjacents(this);
                adjacents[i] = null;
            }
        }

        UpdateAutoTileId();
    }

    public void Visit()
    {
        isVisited = true;

        for (int i = 0; i < adjacents.Length; i++)
        {
            if (adjacents[i] != null && !adjacents[i].isVisited)
            {
                adjacents[i].UpdateFowTileId();
            }
        }

        UpdateFowTileId();
    }
}
