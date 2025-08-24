# HexAIPlayground

HexAIPlayground is a desktop application where students can develop AI players for the **Hex board game**.  
The playground runs selected AI console applications against each other, or against a human player.

## Features
- AI vs AI matches
- Human vs AI matches
- Example AI projects in **C++** and **C#**
- Simple communication via standard input/output

---

![Hex board example](Screenshot.png)

---

## Example AI Skeletons

Below are the provided AI skeletons in **C++** and **C#**.  
Students should implement their own strategy inside the `HexAI` method.

### C++ AI Skeleton
```
#include <iostream>
#include <string>

using namespace std;

/// <summary>
/// The size of the board.
/// </summary>
const int BoardSize = 9;

/// <summary>
/// A board for testing purposes.
/// This board is automatically used if the app is not started through HexAIPlayground.
/// 0 - empty cell; 1 - own cell; -1 - opponent's cell
/// </summary>
int DebugBoard[BoardSize * BoardSize] =
{
   1, -1, -1,  1,  0,  0,  0,  0,  0,       // A1 B1 C1 D1 E1 F1 G1 H1 I1
   0,  0,  0,  0,  0,  0,  0,  0,  0,       // A2 B2 C2 D2 E2 F2 G2 H2 I2
   0,  0,  0,  0,  0,  0,  0,  0,  0,       // A3 B3 C3 D3 E3 F3 G3 H3 I3
   0,  0,  0,  0,  0,  0,  0,  0,  0,       // A4 B4 C4 D4 E4 F4 G4 H4 I4
   0,  0,  0,  0,  0,  0,  0,  0,  0,       // A5 B5 C5 D5 E5 F5 G5 H5 I5
   0,  0,  0,  0,  0,  0,  0,  0,  0,       // A6 B6 C6 D6 E6 F6 G6 H6 I6
   0,  0,  0,  0,  0,  0,  0,  0,  0,       // A7 B7 C7 D7 E7 F7 G7 H7 I7
   0,  0,  0,  0,  0,  0,  0,  0,  0,       // A8 B8 C8 D8 E8 F8 G8 H8 I8
   0,  0,  0,  0,  0,  0,  0,  0,  0        // A9 B9 C9 D9 E9 F9 G9 H9 I9
};

/// <summary>
/// To be modified...
/// </summary>
/// <param name="boardSize">The size of the board.</param>
/// <param name="board">The current state of the board from the player's perspective.</param>
void HexAI(int boardSize, int* board)
{
    for (int i = 0; i < boardSize; i++)
    {
        for (int j = 0; j < boardSize; j++)
        {
            if (board[i * BoardSize + j] == 0)
            {
                cout << "[" << i << "," << j << "]" << endl; // e.g. "[0,4]"
                return;
            }
        }
    }
}

/// <summary>
/// Do not modify this part.
/// </summary>
int main(int argc, char **argv)
{
    if (argc == 2)
    {
        string message;
        cin >> message;
        if (message.length() < 160)
        {
           cout << "Error: Invalid message!" << endl;
           return 0;
        }
        else
        {
            size_t pos = 0;
            int board[BoardSize * BoardSize];
            for (int i = 0; i < BoardSize * BoardSize; i++)
            {
                switch (message[pos + 1])
                {
                    case '0' :
                        board[i] = 0;
                        break;
                    case '-' :
                        if (message[pos + 2] == '1')
                        {
                            board[i] = -1;
                        }
                        else
                        {
                            cout << "Error: Invalid message!" << endl;
                            return 0;
                        }
                        break;
                    case '1' :
                        board[i] = 1;
                        break;
                    default:
                        cout << "Error: Invalid message!" << endl;
                        return 0;
                }

                pos = message.find(",", pos + 1);
                if ( i < BoardSize * BoardSize - 1 &&
                    (pos == string::npos || pos + 2 > message.length()))
                {
                    cout << "Error: Invalid message!" << endl;
                    return 0;
                }
            }

            HexAI(BoardSize, board);
        }
    }
    else
    {
        HexAI(BoardSize, DebugBoard);
    }

    return 0;
}
```

### C# AI Skeleton
```
using System;
using System.Web.Script.Serialization;

namespace HexAI
{
    class Program
    {
        /// <summary>
        /// The size of the board.
        /// </summary>
        const int BoardSize = 9;

        /// <summary>
        /// A board for testing purposes.
        /// This board is automatically used if the app is not started through HexAIPlayground.
        /// 0 - empty cell; 1 - own cell; -1 - opponent's cell
        /// </summary>
        static readonly int[] DebugBoard = new int[BoardSize * BoardSize]
        {
           1, -1, -1,  1,  0,  0,  0,  0,  0,       // A1 B1 C1 D1 E1 F1 G1 H1 I1
           0,  0,  0,  0,  0,  0,  0,  0,  0,       // A2 B2 C2 D2 E2 F2 G2 H2 I2
           0,  0,  0,  0,  0,  0,  0,  0,  0,       // A3 B3 C3 D3 E3 F3 G3 H3 I3
           0,  0,  0,  0,  0,  0,  0,  0,  0,       // A4 B4 C4 D4 E4 F4 G4 H4 I4
           0,  0,  0,  0,  0,  0,  0,  0,  0,       // A5 B5 C5 D5 E5 F5 G5 H5 I5
           0,  0,  0,  0,  0,  0,  0,  0,  0,       // A6 B6 C6 D6 E6 F6 G6 H6 I6
           0,  0,  0,  0,  0,  0,  0,  0,  0,       // A7 B7 C7 D7 E7 F7 G7 H7 I7
           0,  0,  0,  0,  0,  0,  0,  0,  0,       // A8 B8 C8 D8 E8 F8 G8 H8 I8
           0,  0,  0,  0,  0,  0,  0,  0,  0        // A9 B9 C9 D9 E9 F9 G9 H9 I9
        };

        /// <summary>
        /// Do not modify this part.
        /// </summary>
        static void Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "HexAI")
            {
                var message = Console.ReadLine();
                if (String.IsNullOrWhiteSpace(message))
                {
                    Console.WriteLine("Error: Empty message!");
                    return;
                }

                int[] board = null;
                try
                {
                    board = new JavaScriptSerializer().Deserialize<int[]>(message);
                }
                catch
                {
                    Console.WriteLine("Error: Invalid message!");
                    return;
                }

                HexAI(BoardSize, board);
            }
            else
            {
                HexAI(BoardSize, DebugBoard);
            }
        }

        /// <summary>
        /// To be modified...
        /// </summary>
        /// <param name="boardSize">The size of the board.</param>
        /// <param name="board">The current state of the board from the player's perspective.</param>
        static void HexAI(int boardSize, int[] board)
        {
            for (int i = 0; i < boardSize; i++)
            {
                for (int j = 0; j < boardSize; j++)
                {
                    if (board[i * BoardSize + j] == 0)
                    {
                        Console.WriteLine("[" + i + "," + j + "]"); // e.g. "[0,4]"
                        return;
                    }
                }
            }
        }
    }
}
```