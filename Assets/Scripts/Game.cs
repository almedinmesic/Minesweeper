using UnityEngine;

public class Game : MonoBehaviour
{
    public int row = 16;
    public int col = 16;
    public int numOfMInes = 32;

    private Board board;
    private Cell[,] state;
    private bool gameOver;

    private void OnValidate() {
    numOfMInes = Mathf.Clamp(numOfMInes, 0, col*row);
    }
    private void Awake()
    {
        board = GetComponentInChildren<Board>();
    }

    private void Start()
    {
        NewGame();
    }

    private void NewGame()
    {
        state = new Cell[row, col];
        gameOver = false;
        GenerateCell();
        GenerateMines();
        GenerateNumbers();
        Camera.main.transform.position = new Vector3(row/2f, col/2f, -10f);
        board.Draw(state);


    }

    private void GenerateCell()
    {
        for(int x = 0; x < row; x++)
        {
            for(int y = 0;  y < col; y++)
            {
                Cell cell = new Cell();
                cell.pos = new Vector3Int(x, y, 0);
                cell.type = Cell.Type.Emtpy;
                state[x,y] = cell;
            }
        }
    }

    private void GenerateMines()
    {
        for(int i = 0; i < numOfMInes; i++)
        {
            int x = Random.Range(0, row);
            int y = Random.Range(0, col);
            
            while(state[x,y].type == Cell.Type.Mine)
            {
                x++;
                if(x >= col)
                {
                    x = 0;
                    y++;
                    if(y >= row)
                    {
                        y = 0;
                    }
                }
            }
            state[x,y].type = Cell.Type.Mine; 
            //state[x,y].revealed = true;
            
        }
    }

    private void GenerateNumbers()
    {
        for(int x = 0; x < row; x++)
        {
            for(int y = 0;  y < col; y++)
            {
                Cell cell = state[x,y];
                if(cell.type == Cell.Type.Mine)
                {
                    continue;
                }
                cell.number = CountMines(x, y);
                if(cell.number > 0)
                {
                    cell.type = Cell.Type.Number;
                }
                //cell.revealed = true;
                state[x, y] = cell;

            }
        }
    }

    private int CountMines(int cellX, int cellY)
    {
        int count = 0;
        for(int adjacentX = -1; adjacentX <= 1; adjacentX++)
        {
            for(int adjacentY =-1; adjacentY <=1; adjacentY++)
            {
                if(adjacentX == 0 && adjacentY == 0)
                {
                    continue;
                }
                int x = cellX + adjacentX;
                int y = cellY + adjacentY;
                if(x < 0 || x >= col || y < 0 || y >= row)
                {
                    continue;
                }
                if(state[x,y].type == Cell.Type.Mine)
                {
                    count++;
                }
            }
        }
        return count;
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.R))
        {
            NewGame();
        }
        else if(!gameOver)
        {
            if(Input.GetMouseButtonDown(1))
            {
                Flag();
            }
            else if(Input.GetMouseButtonDown(0))
            {
                Reveal();
            }
        }
    }

    private void Flag()
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int cellPosition = board.tilemap.WorldToCell(worldPos);
        Cell cell = GetCell(cellPosition.x, cellPosition.y);
        if(cell.type == Cell.Type.Invalid || cell.revealed)
        {
            return;
        }
        cell.flagged = !cell.flagged;
        state[cellPosition.x, cellPosition.y] = cell;
        board.Draw(state);
    }

    private void Reveal()
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int cellPosition = board.tilemap.WorldToCell(worldPos);
        Cell cell = GetCell(cellPosition.x, cellPosition.y);
        if(cell.type == Cell.Type.Invalid || cell.revealed || cell.flagged)
        {
            return;
        }
        switch(cell.type)
        {
            case Cell.Type.Emtpy:
                Flood(cell);
                CheckWinCondition();
                break;
            case Cell.Type.Mine:
                Explode(cell);
                break;
            default:
                cell.revealed = true;
                state[cellPosition.x, cellPosition.y] = cell;
                CheckWinCondition();
                break;
        }
        
        board.Draw(state);

    }

    private void Explode(Cell cell)
    {
        Debug.Log("Game Over");
        gameOver = true;

        cell.revealed = true;
        cell.exploded = true;
        state[cell.pos.x, cell.pos.y] = cell;
        for(int x = 0; x < row; x++)
        {
            for(int y = 0;  y < col; y++)
            {
                cell = state[x,y];
                if(cell.type == Cell.Type.Mine)
                {
                    cell.revealed = true;
                    state[x,y] = cell;
                }

            }
        }
    }

    private void Flood(Cell cell)
    {
        if(cell.revealed)
            return;
        if(cell.type == Cell.Type.Invalid || cell.type == Cell.Type.Mine)
            return;
        cell.revealed = true;
        state[cell.pos.x,cell.pos.y] = cell;
        if(cell.type == Cell.Type.Emtpy)
        {
            Flood(GetCell(cell.pos.x-1, cell.pos.y));
            Flood(GetCell(cell.pos.x+1, cell.pos.y));
            Flood(GetCell(cell.pos.x, cell.pos.y-1));
            Flood(GetCell(cell.pos.x-1, cell.pos.y+1));
            
        }
    }

    private Cell GetCell(int x, int y)
    {
        if(IsValid(x,y))
        {
            return state[x,y];
        }
        else
        {
            return new Cell();
        }
    }

    private bool IsValid(int x, int y)
    {
        if(x < 0 || x >= col || y < 0 || y >= row)
        {
            return false;
        }
        return true;
    }
    private void CheckWinCondition()
    {
        Cell cell;
        for(int x = 0; x < col; x++)
        {
            for(int y = 0; y < row; y++)
            {
                cell = state[x,y];
                if(cell.type != Cell.Type.Mine && !cell.revealed )
                {
                    return;
                }
            }
        }
        Debug.Log("winner");
        gameOver = true;

         for(int x = 0; x < row; x++)
        {
            for(int y = 0;  y < col; y++)
            {
                cell = state[x,y];
                if(cell.type == Cell.Type.Mine)
                {
                    cell.flagged = true;
                    state[x,y] = cell;
                }

            }
        }
    }
}
