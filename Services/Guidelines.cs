using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text;
using WordGame;

namespace WordGame.Services
{
public class Guidelines
{
    public void GameRules()
    {
        Console.WriteLine("-------------------------Game Rules-----------------------------");
        Console.WriteLine("1. The system secretly chooses one 5-letter word.");
        Console.WriteLine("2. The player gets a maximum of 6 attempts.");
        Console.WriteLine("3. The user should enter one guess per attempt.");
        Console.WriteLine("4. If the word is guessed correctly, the game ends immediately.");
    } 

    public void FeedbackRules()
    {
        Console.WriteLine("-------------------Feedback Rules---------------------");
        Console.WriteLine("1. G = Correct letter in correct position");
        Console.WriteLine("2. Y = Correct letter in wrong position");
        Console.WriteLine("3. X = Letter not present in the word");
    }

    public void ResultCriteria()
    {
        Console.WriteLine("-----------------Results Criteria-----------");
        Console.WriteLine("Found in Attempt 1 : Genius!");
        Console.WriteLine("Found in Attempt 2 : Excellent!");
        Console.WriteLine("Found in Attempt 3 : Great job!");
        Console.WriteLine("Found in Attempt 4 : Good Work!");
        Console.WriteLine("Found in Attempt 5 : Nice Try!");
        Console.WriteLine("Found in Attempt 6 : That was close!");
    }
}
}