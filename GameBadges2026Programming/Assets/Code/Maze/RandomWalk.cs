using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//////////// -*-Drunkard Walk Algorithm-*- \\\\\\\\\\\\\\\\
/*
- This is an algorithm that creates a grid with cells (m_cells) that have a boolean value. Empty value can be thought as solid for or "wall"
- We define walkers to this grid (m_walkers) that start moving on the grid.
- In each iteration, walkers move one step in one of four cardinal directions changing the boolean value of the new cell. New values can be thought as "floors"
- Walkers stop movement after they have run through the desired amount of iterations (m_iterations)
- You can use the generated shape as a basis for your game level
*/


namespace MazeGame.Maze
{
    public class RandomWalk : MonoBehaviour
    {
        private List<bool> m_cells = new List<bool>(); // Array that is populated with walls at start
        public List<int> m_walkers = new List<int>();  // Array containing the walkers turning wall cells to floors
        public int m_gridSize = 50;                    // Grid size defining the size of the level
        public int m_seed = 2;                         // Seed for randomization
        private int[] m_directions = null;             // Variable for movement direction
        public int m_iterations = 100;                 // How many iterations drunkard goes through. Increase the amount for more floors 
        public float iterationSpeed = 0.1f;            // How long it takes to move to the next iteration
        public float cellSize = 1.0f;                  // float for displaying cells in debugging
        
        private void Start()
        {

            // Defines variable array for cardinal directions
            m_directions = new int[4];
            m_directions[0] = -1;
            m_directions[1] = -m_gridSize;
            m_directions[2] = 1;
            m_directions[3] = m_gridSize;

            // Goes through all the cells at start and defines them as a wall
            for(int i=0; i<m_gridSize * m_gridSize; i++)
            {
                m_cells.Add(true); // True = a wall
            }

            StartCoroutine(WaitBeginning());
        }

        // Wait for specified time before running the simulation
        private IEnumerator WaitBeginning()
        {
            yield return new WaitForSeconds(2f);
            StartCoroutine(Iterate());
            yield return null;
        }

        // Move walkers to new random cell in four cardinal directions
        private IEnumerator Iterate()
        {
            Random.InitState(m_seed);

            // Loops through the iterations
            for (int j=0; j<m_iterations;j++)
            { 
                // Loops through the walkers 
                for (int i = 0; i<m_walkers.Count; i++)
                {
                    m_cells[m_walkers[i]] = false;                      // false is a floor
                    int value = Random.Range(0, 4);                     // Defines variable for movement direction
                    int newInd = m_walkers[i] + m_directions[value];    // Adds the movement direction to our walker position
                    
                    // Checks if the new cell is within our defined grid and assigns "newInd" value to the walkers
                    if(IsInside(newInd))
                    {
                        m_walkers[i] = newInd;                          // "Moves" the walker to new cell if it is within the grid
                    }
                }
                yield return new WaitForSeconds(iterationSpeed);         // You can omit this, but it lets you see iterations live in editor and/or game
            }           
            yield return null;
        }

        // Boolean to check if we are within the grid area 
        private bool IsInside(int value)
        {
            if(value < 0)
            {
                return false;
            }

            if(value > m_gridSize*m_gridSize)
            {
                return false;
            }
            return true;
        }


        // Debug function where we can visualize how our drunkard walk works before the graphical assets are set
        private void OnDrawGizmos()
        {
            for(int i=0; i<m_cells.Count; ++i)
            {
                float x = (i % this.m_gridSize);
                float y = (i / this.m_gridSize);
                Vector3 p = new Vector3(x, 0f, y);
                
                if (m_cells[i])
                {
                    Gizmos.color = Color.black; // wall color
                }
                else
                {
                    Gizmos.color= Color.white; // floor color
                }

                for (int j = 0; j < m_walkers.Count; ++j)
                {
                    if(i == m_walkers[j])
                    {
                        Gizmos.color = Color.grey; // walker color
                    }
                }
                Gizmos.DrawCube(p, new Vector3(cellSize, 0.01f, cellSize));
            }
        }
    }
}

