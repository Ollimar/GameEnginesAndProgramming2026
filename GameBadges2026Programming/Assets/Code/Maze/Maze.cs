using NUnit.Compatibility;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Unity.Mathematics;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class ExitCell : Cell
{

    public override GameObject CreateInstance(int mazeWidth)
    {
        m_instancedGo = GameObject.Instantiate<GameObject>(m_cellData.m_exitPieces[0]);
        base.CreateInstance(mazeWidth);
        return m_instancedGo;
    }
}

public class RoomCell : Cell
{
    public override GameObject CreateInstance(int mazeWidth)
    {
        m_instancedGo = GameObject.Instantiate<GameObject>(m_cellData.m_roomPieces[0]);
        base.CreateInstance(mazeWidth);
        return m_instancedGo;
    }
}

public class WallCell : Cell
{
    public override GameObject CreateInstance(int mazeWidth)
    {
        m_instancedGo = GameObject.Instantiate<GameObject>(m_cellData.m_wallPieces[0]);
        base.CreateInstance(mazeWidth);
        return m_instancedGo;
    }
}

public class Cell
{
    public CellData m_cellData = null;
    public Vector2 m_size = Vector2.one;
    public GameObject m_instancedGo = null;
    public int m_xindex = 0;
    public int m_yindex = 0;
    public bool m_key = false;

    public Cell()
    {

    }

    public RoomCell ToRoomCell()
    {
        RoomCell cell = new RoomCell();
        cell.m_xindex = this.m_xindex;
        cell.m_yindex = this.m_yindex;
        cell.m_cellData = this.m_cellData;
        cell.m_size = this.m_size;
        cell.m_key = this.m_key;
        return cell;
    }

    public ExitCell ToExitCell()
    {
        ExitCell cell = new ExitCell();
        cell.m_xindex = this.m_xindex;
        cell.m_yindex = this.m_yindex;
        cell.m_cellData = this.m_cellData;
        cell.m_size = this.m_size;
        cell.m_key = this.m_key;
        return cell;
    }

    private void CongigureInstance(GameObject instance, bool isKey=false)
    {
        MeshFilter mf = instance.GetComponentInChildren<MeshFilter>();
        Mesh msh = mf.sharedMesh;
        if (!isKey)
        {
            this.m_size = new Vector2(msh.bounds.size.x, msh.bounds.size.y);
        }
        instance.transform.position = new Vector3(m_xindex * m_size.x, 0f, m_yindex * m_size.y);
    }

    virtual public GameObject CreateInstance(int mazeWidth)
    {
        CongigureInstance(m_instancedGo);
        if(this.m_key)
        {
            GameObject go = GameObject.Instantiate<GameObject>(m_cellData.m_Key);
            CongigureInstance(go, isKey:true);
        }
        return m_instancedGo;
    }

}

public class Maze : MonoBehaviour
{

    private int m_seed = 0;
    public CellData m_cellData = null;
    private Cell[] m_maze = null;
    private Vector2 m_size = Vector2.zero;
    public int m_iterations = 1000;
    private int[] m_indices;
    private int m_indicesCount = 0;
    private Vector2[] m_directions =
    {
        new Vector2(-1,0),
        new Vector2(0,-1),
        new Vector2(1,0),
        new Vector2(0,1),
    };

    public void GenerateMaze(int w, int h, int s)
    {
        this.m_seed = s;
        Stopwatch sw = new Stopwatch();
        sw.Start();
        InitMaze(w, h);
        IterateMaze();
        CreateExit();
        CreateKey();
        CreateInstances();      
        sw.Stop();
        UnityEngine.Debug.Log(string.Format("Maze generated in {0}ms", sw.ElapsedMilliseconds));
    }

    private void CreateExit()
    {
        int c = 0;
        while(true)
        {
            UnityEngine.Random.InitState(m_seed);
            if(c>100)
            {
                int r = UnityEngine.Random.Range(0,m_maze.Length);
                if (m_maze[r].GetType() != typeof(WallCell))
                {
                    m_maze[r] = m_maze[r].ToExitCell();
                    break;
                }
                break;
            }
            c++;
        }
    }

    private void CreateKey()
    {
        int c = 0;
        UnityEngine.Random.InitState(m_seed);
        while(true)
        {
            int r = UnityEngine.Random.Range(0, m_maze.Length);
            if (m_maze[r].GetType() != typeof(WallCell))
            {
                if (m_maze[r].GetType() != typeof(ExitCell))
                {
                    m_maze[r].m_key = true;
                    break;
                }

            }
            if(c>100)
            {
                break;
            }
            c++;
        }
    }

    private void CreateInstances()
    {
        foreach(Cell cell in m_maze)
        {
            cell.CreateInstance(Mathf.FloorToInt(this.m_size.x));
            cell.m_instancedGo.transform.parent = this.transform;
        }
    }

    private bool IsInQueue(Queue<int> lst, int index)
    {
        if(lst.Contains(index))
        {
            return true;
        }
        return false;
    }

    private bool IsRoomAlreadyFound(int index)
    {
        for(int i=0; i<m_indicesCount; ++i)
        {
            if (m_indices[i] == index)
            {
                return true;
            }
        }
        return false;
    }

    private bool FindRoom(int index)
    {
        Queue<int> openList = new Queue<int>();
        Queue<int> closedList = new Queue<int>();
        openList.Enqueue(index);
        int c = 0;
        if(index >-1 && index < Mathf.FloorToInt(this.m_size.x * this.m_size.y))
        {
            if (m_maze[index].GetType() == typeof(WallCell))
            {
                return false;
            }
            while(openList.Count != 0)
            {
                int ind = openList.Dequeue();
                if (!IsInQueue(closedList,ind))
                {
                    if(IsRoomAlreadyFound(ind))
                    {
                        return false;
                    }
                    closedList.Enqueue(ind);
                    this.m_indices[this.m_indicesCount] = ind;
                    this.m_indicesCount++;
                }
                int x = Mathf.FloorToInt(ind % this.m_size.x);
                int y = Mathf.FloorToInt(ind % this.m_size.y);
                Vector2 xy = new Vector2(x, y);
                for(int i=0; i< m_directions.Length; ++i)
                {
                    Vector2 txy = xy + m_directions[i];
                    int newInd = Mathf.FloorToInt(txy.y * this.m_size.x + txy.x);
                    if(newInd > -1 && newInd < Mathf.FloorToInt(this.m_size.x *this.m_size.y))
                    {
                        if (m_maze[newInd].GetType() != typeof(WallCell))
                        {
                            if(!IsInQueue(closedList, newInd))
                            {
                                if(!IsInQueue(openList,newInd))
                                {
                                    openList.Enqueue(newInd);
                                }
                            }
                        }
                    }
                }

                if (c>100000)
                {
                    UnityEngine.Debug.Log("FAILSAFE ACTIVATED");
                    return false;
                }
                c++;
            }
        }
        if(closedList.Count > 0)
        {
            return true;
        }
        return false;
    }

    private void FindRooms(int index)
    {
        m_indicesCount = 0;
        Cell c = this.m_maze[index];
        if(c.GetType() != typeof(WallCell))
        {
            return;
        }

        int w = (int)this.m_size.x;
        int indLeft = index - 1;
        int indRight = index + 1;
        int indUp = index - w;
        int indDown = index + w;
        bool lst1 = FindRoom(indLeft);
        bool lst2 = FindRoom(indRight);
        bool lst3 = FindRoom(indUp);
        bool lst4 = FindRoom(indDown);
        int count = (lst1 ? 1 : 0) + (lst2 ? 1 : 0) + (lst3 ? 1 : 0) + (lst4 ? 1 : 0);
        if(count == 2)
        {
            this.m_maze[index] = c.ToRoomCell();
        }
    }

    private void IterateMaze()
    {
        UnityEngine.Random.InitState(m_seed);
        for(int i=0; i<m_iterations; ++i)
        {
            int index = UnityEngine.Random.Range(0, m_maze.Length);
            FindRooms(index);
        }
    }

    private void InitMaze(int w, int h)
    {
        int c = w * h;
        m_indices = new int[c];

        this.m_size = new Vector2(w, h);
        m_maze = new Cell[c];
        int i = 0;
        for(int y=0; y<h; y++)
        {
            for(int x=0; x<w; x++)
            {
                Cell cell = null;
                int yoe = y % 2;
                int xoe = x % 2;    
                if(yoe == 1 && xoe == 1)
                {
                    cell = new RoomCell();
                }
                else
                {
                    cell = new WallCell();
                }

                cell.m_xindex = x;
                cell.m_yindex = y;
                cell.m_cellData = m_cellData;
                m_maze[i] = cell;
                i++;
            }
        }
    }
}
