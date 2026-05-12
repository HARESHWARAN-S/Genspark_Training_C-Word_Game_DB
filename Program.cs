using System;
using System.Collections.Generic;
using System.Linq;
using WordGame.Models;
using WordGame.Services;
using WordGame.Utilities;
using WordGame.Exceptions;
using Npgsql;

namespace WordGame
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Guidelines guide = new Guidelines();
            int Choice;
            string connectionString =
            "Host=localhost;Port=5432;Database=DbConnectivity;Username=postgres;Password=hareshwaran";
            NpgsqlConnection connection = new NpgsqlConnection(connectionString);
            do
            {
                Console.WriteLine("\nWelcome to 'FIND THE WORD'");
                Console.WriteLine("1. Show game rules");
                Console.WriteLine("2. Feedback Rules");
                Console.WriteLine("3. Performance comments");
                Console.WriteLine("4. Play a game");
                Console.WriteLine("5. Leader board");
                Console.WriteLine("6. Login");
                Console.WriteLine("7. Exit");
                Console.Write("Enter your choice: ");

                Choice = int.Parse(Console.ReadLine());

                switch (Choice)
                {
                    case 1:
                        guide.GameRules();
                        break;

                    case 2:
                        guide.FeedbackRules();
                        break;

                    case 3:
                        guide.ResultCriteria();
                        break;

                    case 4:
                        {
                        User uplayer = new User();
                        Console.WriteLine("Please enter your name: ");
                        uplayer.Name=Console.ReadLine() ?? "";
                        Console.WriteLine("Please enter your email: ");
                        uplayer.Email=Console.ReadLine() ?? "";
                        Console.WriteLine("Please enter your phone no: ");
                        uplayer.Phone=Console.ReadLine() ?? "";
                        Console.WriteLine("Please enter your pasword: ");
                        uplayer.Password=Console.ReadLine() ??"";
                        string selectQuery_play = $"Select * from Player where PlayerName='{uplayer.Name}' and  Email='{uplayer.Email}' and  Phone='{uplayer.Phone}' and Passwd='{uplayer.Password}'";
                        NpgsqlCommand command_play = new NpgsqlCommand(selectQuery_play, connection);
                        int correctuser=1;
                        try
                        {
                            connection.Open();
                            NpgsqlDataReader reader_play = command_play.ExecuteReader();
                            if(!reader_play.HasRows)
                            {
                                Console.WriteLine("Wrong Player Credentials");
                                correctuser=0;
                            }
                            reader_play.Close();
                        }
                        catch(Exception e)
                        {
                            Console.WriteLine(e.Message);
                        }
                        finally
                        {
                            connection?.Close();
                        }
                        if(correctuser==0)
                        {
                            break;
                        }
                        GameService game = new GameService();
                        int attempt=0;
                        string word="";
                        while (true)
                        {
                            try
                            {
                                Console.Write("Enter guess: ");
                                string input = (Console.ReadLine() ?? "").ToUpper();

                                var result = game.ProcessGuess(input);

                               
                                for (int i = 0; i < result.Guess.Length; i++)
                                {
                                    if (result.Feedback[i] == 'G')
                                        Console.ForegroundColor = ConsoleColor.Green;
                                    else if (result.Feedback[i] == 'Y')
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                    else
                                        Console.ForegroundColor = ConsoleColor.DarkGray;

                                    Console.Write(result.Guess[i] + " ");
                                }

                                Console.ResetColor();
                                Console.WriteLine();

                                if (result.IsCorrect)
                                {
                                    word=game.GetSecret();
                                    attempt = game.AttemptsUsed();
                                    string[] comments = {
                                        "Genius!", "Excellent!", "Great job!",
                                        "Good work!", "Nice try!", "That was close!"
                                    };

                                    Console.WriteLine(comments[attempt - 1]);
                                    break;
                                }

                                if (game.IsGameOver())
                                {
                                    Console.WriteLine($"Game Over! Word was {game.GetSecret()}");
                                    break;
                                }
                            }
                            catch (InvalidGuessException ex)
                            {
                                Console.WriteLine("Error: " + ex.Message);
                            }
                        }
                        if(attempt!=0)
                        {
                        string insertQuery=$"insert into LeaderBoard values ('{uplayer.Name}','{attempt}','{word}','{uplayer.Email}','{uplayer.Phone}')";
                        NpgsqlCommand command = new NpgsqlCommand(insertQuery,connection);
                        try
                        {
                            connection.Open();
                            int result = command.ExecuteNonQuery();
                        }
                        catch(Exception e)
                        {
                            Console.WriteLine(e.Message);
                        }
                        finally
                        {
                            connection?.Close();
                        }
                        }              
                        break;
                        }
                    case 5:
                        {
                        string selectQuery = $"Select * from LeaderBoard order by Attempts;";
                        NpgsqlCommand command1 = new NpgsqlCommand(selectQuery, connection);
                        try
                        {
                            connection.Open();
                            NpgsqlDataReader reader = command1.ExecuteReader();
                            if(!reader.HasRows)
                            {
                                Console.WriteLine("No player completed successfully");
                            }
                            while(reader.Read())
                            {
                                User player=new User();
                                player.Name=reader[0].ToString();
                                int attempts = Convert.ToInt32(reader[1]);
                                string word1=reader[2].ToString();
                                player.Email=reader[3].ToString();
                                player.Phone=reader[4].ToString();
                                Console.WriteLine($"PlayerName: {player.Name}\nAttempts: {attempts}\nWord: {word1}\nPlayerEmail: {player.Email}\nPlayerPhone: {player.Phone}\n");
                            }
                            reader.Close();
                        }
                        catch(Exception e)
                        {
                            Console.WriteLine(e.Message);
                        }
                        finally
                        {
                            connection?.Close();
                        }
                        break;
                        }
                    case 6:
                        User u = new User();
                        Console.WriteLine("Please enter your name: ");
                        u.Name=Console.ReadLine() ?? "";
                        Console.WriteLine("Please enter your email: ");
                        u.Email=Console.ReadLine() ?? "";
                        Console.WriteLine("Please enter your phone no: ");
                        u.Phone=Console.ReadLine() ?? "";
                        Console.WriteLine("Please enter your password: ");
                        u.Password=Console.ReadLine() ??"";
                        string insertQuery_login=$"insert into Player (PlayerName,Email,Phone,Passwd) values ('{u.Name}','{u.Email}','{u.Phone}','{u.Password}')";
                        NpgsqlCommand command_login = new NpgsqlCommand(insertQuery_login,connection);
                        try
                        {
                            connection.Open();
                            int result = command_login.ExecuteNonQuery();
                        }
                        catch(Exception e)
                        {
                            Console.WriteLine(e.Message);
                        }
                        finally
                        {
                            connection?.Close();
                        }
                        break;
                    case 7:
                        Console.WriteLine("Thank you for playing");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

            } while (Choice != 7); 
        }
    }
}