using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordGame.Models;
using WordGame.Utilities;

namespace WordGame.Services
{
    public class GameService
{
    private GameState state;
    private WordProvider provider;
    private FeedbackGenerator feedbackGen;
    private GuessValidator validator;

    public GameService()
    {
        provider = new WordProvider();
        feedbackGen = new FeedbackGenerator();
        validator = new GuessValidator();

        state = new GameState
        {
            SecretWord = provider.GetRandomWord(),
            AttemptsLeft = 6,
            PreviousGuesses = new List<string>() 
        };
    }

    public GuessResult ProcessGuess(string input)
    {
        validator.Validate(input, state.PreviousGuesses);

        var feedback = feedbackGen.Feedback(state.SecretWord, input);

        state.PreviousGuesses.Add(input);
        state.AttemptsLeft--;

        return new GuessResult
        {
            Guess = input,
            Feedback = feedback,
            IsCorrect = input.Equals(state.SecretWord, StringComparison.OrdinalIgnoreCase) 
        };
    }

    public bool IsGameOver() => state.AttemptsLeft == 0;

    public int AttemptsUsed() => 6 - state.AttemptsLeft;

    public string GetSecret() => state.SecretWord;
}
}
/*
namespace WordGame.Services
{
public class GameService
{
    private GameState state;
    private WordProvider provider;
    private FeedbackGenerator feedbackGen;
    private GuessValidator validator;

    public GameService()
    {
        provider = new WordProvider();
        feedbackGen = new FeedbackGenerator();
        validator = new GuessValidator();
        state = new GameState
        {
            SecretWord = provider.GetRandomWord(),
            AttemptsLeft = 6
        };
    }

    public GuessResult ProcessGuess(string input)
    {
        validator.Validate(input, state.PreviousGuesses);
        var feedback = feedbackGen.Feedback(state.SecretWord, input);

        state.AttemptsLeft--;
        state.PreviousGuesses.Add(input);

        return new GuessResult
        {
            Guess = input,
            Feedback = feedback,
            IsCorrect = input == state.SecretWord
        };
    }

    public bool IsGameOver() => state.AttemptsLeft ==0;

    public int AttemptsUsed() => 6 - state.AttemptsLeft;

    public string GetSecret() => state.SecretWord;
}
}*/